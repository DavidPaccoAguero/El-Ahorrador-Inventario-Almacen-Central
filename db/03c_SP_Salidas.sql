SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF TYPE_ID(N'dbo.TipoDetalleSalida') IS NULL
CREATE TYPE dbo.TipoDetalleSalida AS TABLE (
    IdExistencia      INT           NOT NULL,
    CantidadEntregada DECIMAL(18,3) NOT NULL
);
GO

IF TYPE_ID(N'dbo.TipoAsignacionSalidaGrupo') IS NULL
CREATE TYPE dbo.TipoAsignacionSalidaGrupo AS TABLE (
    IdExistencia     INT           NOT NULL,
    IdGrupo          INT           NOT NULL,
    CantidadAsignada DECIMAL(18,3) NOT NULL
);
GO

CREATE OR ALTER PROCEDURE dbo.usp_Salida_SiguienteConfirmacion
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(MAX(NumeroConfirmacion), 0) + 1 AS SiguienteNumero
    FROM dbo.Salidas
    WHERE IdUsuarioRegistro = @IdUsuario;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Salida_LeerGruposElegibles
    @IdExistencia INT,
    @FechaCorte   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @FechaCorte = CONVERT(DATE,GETDATE());

    SELECT
        g.IdGrupo,
        g.IdExistencia,
        p.ControlVencimiento,
        um.DecimalesPermitidos,
        g.FechaRecepcion,
        g.Lote,
        g.OrigenLote,
        g.Vencimiento,
        g.EstadoVerificacionVencimiento,
        g.CantidadRegistrada,
        CAST(CASE
            WHEN EXISTS (
                SELECT 1 FROM dbo.OperacionesRevisables op
                WHERE op.IdGrupoAfectado = g.IdGrupo AND op.Estado = 'PENDIENTE'
            ) THEN 1 ELSE 0
        END AS BIT) AS TieneRevisionPendiente
    FROM dbo.GruposExistencia g
    INNER JOIN dbo.Existencias e     ON e.IdExistencia    = g.IdExistencia
    INNER JOIN dbo.Productos p       ON p.IdProducto      = e.IdProducto
    INNER JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida = e.IdUnidadMedida
    JOIN dbo.fn_GruposDespacho(@FechaCorte) despacho ON despacho.IdGrupo=g.IdGrupo
    WHERE g.IdExistencia = @IdExistencia AND despacho.HabilitadoParaSalida=1
    ORDER BY
        CASE WHEN p.ControlVencimiento = 1 AND g.Vencimiento IS NOT NULL THEN 0 ELSE 1 END,
        g.Vencimiento ASC,
        g.FechaRecepcion ASC,
        g.IdGrupo ASC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Salida_ConfirmarAtomica
    @IdUsuarioRegistro    INT,
    @NumeroConfirmacion   INT,
    @IdLocalDestino       INT,
    @ResponsableRecepcion NVARCHAR(120),
    @Conductor            NVARCHAR(120),
    @Placa                NVARCHAR(15),
    @FechaCorte           DATE,
    @Detalles             dbo.TipoDetalleSalida READONLY,
    @Asignaciones         dbo.TipoAsignacionSalidaGrupo READONLY,
    @IdSalidaGenerado     INT OUTPUT,
    @YaRegistrada         BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @FechaCorte = CONVERT(DATE,GETDATE());
    SET @IdSalidaGenerado = NULL;
    SET @YaRegistrada = 0;

    DECLARE @Ahora           DATETIME  = GETDATE();
    DECLARE @RespLimpio      NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@ResponsableRecepcion, N'')));
    DECLARE @ConductorLimpio NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@Conductor, N'')));
    DECLARE @PlacaLimpia     NVARCHAR(15)  = UPPER(LTRIM(RTRIM(ISNULL(@Placa, N''))));

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuarioRegistro AND Estado = 1)
            THROW 50026, N'La cuenta de usuario no se encuentra activa.', 1;

        SELECT @IdSalidaGenerado = IdSalida
        FROM dbo.Salidas WITH (UPDLOCK, HOLDLOCK)
        WHERE IdUsuarioRegistro = @IdUsuarioRegistro
          AND NumeroConfirmacion = @NumeroConfirmacion;

        IF @IdSalidaGenerado IS NOT NULL
        BEGIN
            SET @YaRegistrada = 1;
            COMMIT TRANSACTION;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Locales WHERE IdLocal = @IdLocalDestino AND Estado = 1)
            THROW 50027, N'Seleccione un local de destino activo.', 1;

        IF @RespLimpio = N'' OR @ConductorLimpio = N'' OR @PlacaLimpia = N''
            THROW 50028, N'Complete el responsable de recepción, conductor y placa del vehículo.', 1;

        IF NOT EXISTS (SELECT 1 FROM @Detalles) OR NOT EXISTS (SELECT 1 FROM @Asignaciones)
            THROW 50029, N'Debe incluir al menos un producto con su propuesta de grupos asignados.', 1;

        IF EXISTS (SELECT 1 FROM @Detalles WHERE CantidadEntregada <= 0)
           OR EXISTS (SELECT IdExistencia FROM @Detalles GROUP BY IdExistencia HAVING COUNT(*) > 1)
            THROW 50030, N'Los detalles de salida deben tener cantidades positivas y combinaciones únicas.', 1;

        IF EXISTS (SELECT 1 FROM @Asignaciones WHERE CantidadAsignada <= 0)
           OR EXISTS (SELECT IdExistencia, IdGrupo FROM @Asignaciones GROUP BY IdExistencia, IdGrupo HAVING COUNT(*) > 1)
            THROW 50031, N'Las asignaciones por grupo deben ser positivas y sin duplicados.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN dbo.vw_ExistenciasActivas e ON e.IdExistencia = d.IdExistencia
            LEFT JOIN dbo.Productos p       ON p.IdProducto      = e.IdProducto
            LEFT JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida = e.IdUnidadMedida
            LEFT JOIN dbo.Ubicaciones ub    ON ub.IdUbicacion    = e.IdUbicacion
            WHERE e.IdExistencia IS NULL
               OR (um.DecimalesPermitidos = 0 AND d.CantidadEntregada <> FLOOR(d.CantidadEntregada))
        )
            THROW 50032, N'Existe una combinación inactiva o una cantidad con decimales no permitidos en la salida.', 1;

        IF EXISTS (
            SELECT 1 FROM @Asignaciones a
            WHERE NOT EXISTS (SELECT 1 FROM @Detalles d WHERE d.IdExistencia = a.IdExistencia)
        )
        OR EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN (
                SELECT IdExistencia, SUM(CantidadAsignada) AS TotalAsignado
                FROM @Asignaciones
                GROUP BY IdExistencia
            ) s ON s.IdExistencia = d.IdExistencia
            WHERE ISNULL(s.TotalAsignado, 0) <> d.CantidadEntregada
        )
            THROW 50033, N'La suma de cantidades asignadas por grupo no coincide con la cantidad entregada.', 1;

        DECLARE @GruposBloqueados TABLE (
            IdGrupo                       INT           NOT NULL PRIMARY KEY,
            IdExistencia                  INT           NOT NULL,
            ControlVencimiento            BIT           NOT NULL,
            FechaRecepcion                DATETIME  NOT NULL,
            Vencimiento                   DATE          NULL,
            EstadoVerificacionVencimiento VARCHAR(15)   NOT NULL,
            CantidadRegistrada            DECIMAL(18,3) NOT NULL,
            TieneRevisionPendiente        BIT           NOT NULL
        );

        INSERT INTO @GruposBloqueados (
            IdGrupo, IdExistencia, ControlVencimiento, FechaRecepcion,
            Vencimiento, EstadoVerificacionVencimiento, CantidadRegistrada, TieneRevisionPendiente
        )
        SELECT
            g.IdGrupo,
            g.IdExistencia,
            p.ControlVencimiento,
            g.FechaRecepcion,
            g.Vencimiento,
            g.EstadoVerificacionVencimiento,
            g.CantidadRegistrada,
            CASE WHEN EXISTS (
                SELECT 1
                FROM dbo.OperacionesRevisables op WITH (UPDLOCK, HOLDLOCK)
                WHERE op.IdGrupoAfectado = g.IdGrupo AND op.Estado = 'PENDIENTE'
            ) THEN 1 ELSE 0 END
        FROM dbo.GruposExistencia g WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.Existencias e ON e.IdExistencia = g.IdExistencia
        INNER JOIN dbo.Productos p   ON p.IdProducto   = e.IdProducto
        WHERE g.IdExistencia IN (SELECT IdExistencia FROM @Detalles)
          AND g.CantidadRegistrada > 0
        ORDER BY g.IdGrupo ASC;

        DECLARE @Esperado TABLE (
            IdExistencia     INT           NOT NULL,
            IdGrupo          INT           NOT NULL,
            CantidadEsperada DECIMAL(18,3) NOT NULL,
            PRIMARY KEY (IdExistencia, IdGrupo)
        );

        ;WITH Elegibles AS (
            SELECT
                gb.IdExistencia,
                gb.IdGrupo,
                gb.CantidadRegistrada,
                d.CantidadEntregada,
                ROW_NUMBER() OVER (
                    PARTITION BY gb.IdExistencia
                    ORDER BY
                        CASE WHEN gb.ControlVencimiento = 1 THEN gb.Vencimiento ELSE CAST('9999-12-31' AS DATE) END ASC,
                        gb.FechaRecepcion ASC,
                        gb.IdGrupo ASC
                ) AS OrdenPrioridad
            FROM @GruposBloqueados gb
            INNER JOIN @Detalles d ON d.IdExistencia = gb.IdExistencia
            WHERE gb.CantidadRegistrada > 0
              AND gb.EstadoVerificacionVencimiento <> 'PENDIENTE'
              AND (gb.ControlVencimiento=0 OR gb.EstadoVerificacionVencimiento='VERIFICADO')
              AND gb.TieneRevisionPendiente = 0
              AND (gb.Vencimiento IS NULL OR gb.Vencimiento >= @FechaCorte)
        ),
        Acumulados AS (
            SELECT
                IdExistencia,
                IdGrupo,
                CantidadRegistrada,
                CantidadEntregada,
                SUM(CantidadRegistrada) OVER (
                    PARTITION BY IdExistencia
                    ORDER BY OrdenPrioridad ASC
                    ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
                ) AS AcumuladoHastaAqui,
                ISNULL(SUM(CantidadRegistrada) OVER (
                    PARTITION BY IdExistencia
                    ORDER BY OrdenPrioridad ASC
                    ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
                ), CAST(0 AS DECIMAL(18,3))) AS AcumuladoPrevio
            FROM Elegibles
        )
        INSERT INTO @Esperado (IdExistencia, IdGrupo, CantidadEsperada)
        SELECT
            IdExistencia,
            IdGrupo,
            CASE
                WHEN AcumuladoHastaAqui <= CantidadEntregada THEN CantidadRegistrada
                ELSE CantidadEntregada - AcumuladoPrevio
            END
        FROM Acumulados
        WHERE AcumuladoPrevio < CantidadEntregada;

        IF EXISTS (
            SELECT 1
            FROM @Detalles d
            LEFT JOIN (
                SELECT IdExistencia, SUM(CantidadEsperada) AS TotalHabilitado
                FROM @Esperado
                GROUP BY IdExistencia
            ) esp ON esp.IdExistencia = d.IdExistencia
            WHERE ISNULL(esp.TotalHabilitado, 0) < d.CantidadEntregada
        )
            THROW 50034, N'La cantidad solicitada supera la disponibilidad habilitada actual. Recalcule la propuesta.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Asignaciones a
            FULL OUTER JOIN @Esperado esp
                ON esp.IdExistencia = a.IdExistencia AND esp.IdGrupo = a.IdGrupo
            WHERE a.IdGrupo IS NULL
               OR esp.IdGrupo IS NULL
               OR a.CantidadAsignada <> esp.CantidadEsperada
        )
            THROW 50035, N'La selección no respeta la prioridad FEFO/FIFO o las condiciones del inventario cambiaron. Genere una nueva propuesta.', 1;

        INSERT INTO dbo.Salidas (
            NumeroConfirmacion, FechaHora, IdLocalDestino,
            ResponsableRecepcion, Conductor, Placa, IdUsuarioRegistro
        )
        VALUES (
            @NumeroConfirmacion, @Ahora, @IdLocalDestino,
            @RespLimpio, @ConductorLimpio, @PlacaLimpia, @IdUsuarioRegistro
        );

        SET @IdSalidaGenerado = SCOPE_IDENTITY();

        DECLARE @MapaDetalle TABLE (
            IdDetalleSalida INT NOT NULL,
            IdExistencia    INT NOT NULL PRIMARY KEY
        );

        INSERT INTO dbo.DetallesSalida (IdSalida, IdExistencia, CantidadEntregada)
        OUTPUT INSERTED.IdDetalleSalida, INSERTED.IdExistencia
        INTO @MapaDetalle (IdDetalleSalida, IdExistencia)
        SELECT @IdSalidaGenerado, IdExistencia, CantidadEntregada
        FROM @Detalles;

        INSERT INTO dbo.DetallesSalidaGrupo (IdDetalleSalida, IdGrupo, CantidadAsignada)
        SELECT md.IdDetalleSalida, a.IdGrupo, a.CantidadAsignada
        FROM @Asignaciones a
        INNER JOIN @MapaDetalle md ON md.IdExistencia = a.IdExistencia;

        DECLARE @TotalAsignaciones INT = (SELECT COUNT(*) FROM @Asignaciones);

        UPDATE g
        SET g.CantidadRegistrada = g.CantidadRegistrada - a.CantidadAsignada
        FROM dbo.GruposExistencia g
        INNER JOIN @Asignaciones a ON a.IdGrupo = g.IdGrupo AND a.IdExistencia = g.IdExistencia
        WHERE g.CantidadRegistrada >= a.CantidadAsignada;

        IF @@ROWCOUNT <> @TotalAsignaciones
            THROW 50036, N'No se pudo descontar completamente los grupos asignados por cambio concurrente de saldo.', 1;

        DECLARE @NombreLocal    NVARCHAR(60)  = (SELECT Nombre FROM dbo.Locales WHERE IdLocal = @IdLocalDestino);
        DECLARE @TotalRenglones INT = (SELECT COUNT(*) FROM @Detalles);
        DECLARE @CodSalida      NVARCHAR(15)  = N'SA-' + RIGHT(N'00000' + CAST(@IdSalidaGenerado AS NVARCHAR(10)), IIF(LEN(@IdSalidaGenerado)>5,LEN(@IdSalidaGenerado),5));

        INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdSalida)
        VALUES (
            'SALIDA', @Ahora, @IdUsuarioRegistro,
            CONCAT(N'Salida ', @CodSalida, N' hacia ', @NombreLocal, N' (', @TotalRenglones, N' renglones).'),
            @IdSalidaGenerado
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
