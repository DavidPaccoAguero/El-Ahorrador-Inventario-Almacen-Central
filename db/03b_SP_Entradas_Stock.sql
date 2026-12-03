SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF TYPE_ID(N'dbo.TipoDetalleEntrada') IS NULL
CREATE TYPE dbo.TipoDetalleEntrada AS TABLE (
    Renglon               INT           NOT NULL,
    IdExistencia          INT           NOT NULL,
    CantidadEsperada      DECIMAL(18,3) NOT NULL,
    CantidadRecibida      DECIMAL(18,3) NOT NULL,
    CantidadAceptada      DECIMAL(18,3) NOT NULL,
    Lote                  NVARCHAR(60)  NULL,
    Vencimiento           DATE          NULL,
    VencimientoComprobado BIT           NOT NULL,
    ObservacionIncidencia NVARCHAR(300) NULL
);
GO

CREATE OR ALTER PROCEDURE dbo.usp_Entrada_SiguienteConfirmacion
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(MAX(NumeroConfirmacion), 0) + 1 AS SiguienteNumero
    FROM dbo.Entradas
    WHERE IdUsuarioRegistro = @IdUsuario;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Entrada_RegistrarAtomica
    @IdUsuarioRegistro  INT,
    @NumeroConfirmacion INT,
    @Tipo               VARCHAR(20),
    @NombreProveedor    NVARCHAR(120) = NULL,
    @IdLocalOrigen      INT           = NULL,
    @Conductor          NVARCHAR(120),
    @Placa              NVARCHAR(15),
    @Observaciones      NVARCHAR(300) = NULL,
    @FechaCorte         DATE,
    @Detalles           dbo.TipoDetalleEntrada READONLY,
    @IdEntradaGenerado  INT OUTPUT,
    @YaRegistrada       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @FechaCorte = CONVERT(DATE,GETDATE());
    SET @IdEntradaGenerado = NULL;
    SET @YaRegistrada = 0;

    DECLARE @Ahora            DATETIME  = GETDATE();
    DECLARE @ConductorLimpio  NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@Conductor, N'')));
    DECLARE @PlacaLimpia      NVARCHAR(15)  = UPPER(LTRIM(RTRIM(ISNULL(@Placa, N''))));
    DECLARE @ObsLimpia        NVARCHAR(300) = NULLIF(LTRIM(RTRIM(ISNULL(@Observaciones, N''))), N'');
    DECLARE @ProvLimpio       NVARCHAR(120) = NULLIF(LTRIM(RTRIM(ISNULL(@NombreProveedor, N''))), N'');
    DECLARE @IdProveedorFinal INT           = NULL;
    DECLARE @IdLocalFinal     INT           = NULL;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuarioRegistro AND Estado = 1)
            THROW 50011, N'La cuenta de usuario no se encuentra activa.', 1;

        SELECT @IdEntradaGenerado = IdEntrada
        FROM dbo.Entradas WITH (UPDLOCK, HOLDLOCK)
        WHERE IdUsuarioRegistro = @IdUsuarioRegistro
          AND NumeroConfirmacion = @NumeroConfirmacion;

        IF @IdEntradaGenerado IS NOT NULL
        BEGIN
            SET @YaRegistrada = 1;
            COMMIT TRANSACTION;
            RETURN;
        END

        IF @ConductorLimpio = N'' OR @PlacaLimpia = N''
            THROW 50012, N'Complete los datos obligatorios de conductor y placa del vehículo.', 1;

        IF @Tipo = 'COMPRA_PROVEEDOR'
        BEGIN
            IF @ProvLimpio IS NULL
                THROW 50013, N'Ingrese o seleccione el proveedor de origen para la compra.', 1;

            SELECT @IdProveedorFinal = IdProveedor
            FROM dbo.Proveedores WITH (UPDLOCK, HOLDLOCK)
            WHERE UPPER(Nombre) = UPPER(@ProvLimpio);

            IF @IdProveedorFinal IS NULL
            BEGIN
                INSERT INTO dbo.Proveedores (Nombre, Estado) VALUES (@ProvLimpio, 1);
                SET @IdProveedorFinal = SCOPE_IDENTITY();
            END
            ELSE IF EXISTS (SELECT 1 FROM dbo.Proveedores WHERE IdProveedor = @IdProveedorFinal AND Estado = 0)
            BEGIN
                THROW 50014, N'El proveedor seleccionado se encuentra inactivo.', 1;
            END
        END
        ELSE IF @Tipo = 'DEVOLUCION_LOCAL'
        BEGIN
            IF @IdLocalOrigen IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Locales WHERE IdLocal = @IdLocalOrigen AND Estado = 1)
                THROW 50015, N'Seleccione un local activo de origen para la devolución.', 1;

            SET @IdLocalFinal = @IdLocalOrigen;
        END
        ELSE
        BEGIN
            THROW 50016, N'Seleccione un tipo de entrada válido (compra o devolución).', 1;
        END

        IF NOT EXISTS (SELECT 1 FROM @Detalles)
            THROW 50017, N'Debe agregar al menos un producto para registrar la entrada.', 1;

        IF EXISTS (SELECT 1 FROM @Detalles WHERE Renglon <= 0)
            OR EXISTS (SELECT Renglon FROM @Detalles GROUP BY Renglon HAVING COUNT(*) > 1)
            THROW 50018, N'Los números de renglón del detalle deben ser positivos y únicos.', 1;

        INSERT INTO dbo.Entradas (
            NumeroConfirmacion, FechaHora, Tipo, IdProveedor, IdLocalOrigen,
            Conductor, Placa, Observaciones, IdUsuarioRegistro
        )
        VALUES (
            @NumeroConfirmacion, @Ahora, @Tipo, @IdProveedorFinal, @IdLocalFinal,
            @ConductorLimpio, @PlacaLimpia, @ObsLimpia, @IdUsuarioRegistro
        );

        SET @IdEntradaGenerado = SCOPE_IDENTITY();

        DECLARE @PrefijoDia NVARCHAR(16) = N'INT-' + CONVERT(NVARCHAR(8), @FechaCorte, 112) + N'-';
        DECLARE @SecLoteDia INT;

        SELECT @SecLoteDia = COUNT(*)
        FROM dbo.GruposExistencia WITH (UPDLOCK, HOLDLOCK)
        WHERE OrigenLote = 'INTERNO'
          AND Lote LIKE @PrefijoDia + N'%';

        DECLARE
            @Renglon          INT,
            @IdExistencia     INT,
            @CantEsperada     DECIMAL(18,3),
            @CantRecibida     DECIMAL(18,3),
            @CantAceptada     DECIMAL(18,3),
            @LoteEntrada      NVARCHAR(60),
            @VencEntrada      DATE,
            @VencComprobado   BIT,
            @ObsInc           NVARCHAR(300),
            @DecPermitidos    TINYINT,
            @CtrlLote         BIT,
            @CtrlVenc         BIT,
            @CantFaltante     DECIMAL(18,3),
            @CantNoAceptada   DECIMAL(18,3),
            @ObsIncLimpia     NVARCHAR(300),
            @ResVerif         VARCHAR(20),
            @IdDetalle        INT,
            @LoteFinal        NVARCHAR(60),
            @OrigenLoteFinal  VARCHAR(12),
            @VencFinal        DATE,
            @EstadoVerifFinal VARCHAR(15),
            @IdUsuVerifFinal  INT,
            @FechaVerifFinal  DATETIME,
            @ObsVerifFinal    NVARCHAR(300),
            @IdIncidencia     INT,
            @RenglonesConAceptacion INT = 0,
            @TotalRenglones   INT           = 0;

        DECLARE curDetalles CURSOR LOCAL FAST_FORWARD FOR
            SELECT
                Renglon, IdExistencia, CantidadEsperada, CantidadRecibida, CantidadAceptada,
                Lote, Vencimiento, VencimientoComprobado, ObservacionIncidencia
            FROM @Detalles
            ORDER BY Renglon ASC;

        OPEN curDetalles;
        FETCH NEXT FROM curDetalles INTO
            @Renglon, @IdExistencia, @CantEsperada, @CantRecibida, @CantAceptada,
            @LoteEntrada, @VencEntrada, @VencComprobado, @ObsInc;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @TotalRenglones += 1;

            IF @CantEsperada <= 0 OR @CantRecibida < 0
                THROW 50019, N'La cantidad esperada debe ser positiva y la recibida no puede ser negativa.', 1;

            IF @CantAceptada < 0 OR @CantAceptada > @CantRecibida
                THROW 50020, N'La cantidad aceptada debe estar entre cero y la cantidad recibida.', 1;

            SET @DecPermitidos = NULL;
            SELECT
                @DecPermitidos = um.DecimalesPermitidos,
                @CtrlLote      = p.ControlLote,
                @CtrlVenc      = p.ControlVencimiento
            FROM dbo.vw_ExistenciasActivas e
            JOIN dbo.Productos p ON p.IdProducto=e.IdProducto
            JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida=e.IdUnidadMedida
            WHERE e.IdExistencia=@IdExistencia;

            IF @DecPermitidos IS NULL
                THROW 50021, N'Una combinación producto, unidad y ubicación del detalle no está asociada, activa o compatible.', 1;

            IF @DecPermitidos = 0
               AND (@CantEsperada <> FLOOR(@CantEsperada)
                 OR @CantRecibida <> FLOOR(@CantRecibida)
                 OR @CantAceptada <> FLOOR(@CantAceptada))
                THROW 50022, N'Las unidades enteras no admiten cantidades con decimales.', 1;

            SET @CantFaltante   = CASE WHEN @CantEsperada > @CantRecibida THEN @CantEsperada - @CantRecibida ELSE 0 END;
            SET @CantNoAceptada = @CantRecibida - @CantAceptada;
            SET @ObsIncLimpia   = NULLIF(LTRIM(RTRIM(ISNULL(@ObsInc, N''))), N'');

            SET @ResVerif = CASE
                WHEN @CantFaltante > 0 OR @CantNoAceptada > 0 OR @ObsIncLimpia IS NOT NULL THEN 'CON_INCIDENCIA'
                ELSE 'CONFORME'
            END;

            INSERT INTO dbo.DetallesEntrada (
                IdEntrada, Renglon, IdExistencia,
                CantidadEsperada, CantidadRecibida, CantidadAceptada, ResultadoVerificacion
            )
            VALUES (
                @IdEntradaGenerado, @Renglon, @IdExistencia,
                @CantEsperada, @CantRecibida, @CantAceptada, @ResVerif
            );

            SET @IdDetalle = SCOPE_IDENTITY();

            IF @CantAceptada > 0
            BEGIN
                SET @RenglonesConAceptacion += 1;

                SET @LoteEntrada = NULLIF(UPPER(LTRIM(RTRIM(ISNULL(@LoteEntrada, N'')))), N'');
                IF @LoteEntrada IS NOT NULL
                BEGIN
                    SET @LoteFinal       = @LoteEntrada;
                    SET @OrigenLoteFinal = 'FABRICANTE';
                END
                ELSE IF @CtrlLote = 1
                BEGIN
                    SET @SecLoteDia     += 1;
                    SET @LoteFinal       = @PrefijoDia + RIGHT(N'00' + CAST(@SecLoteDia AS NVARCHAR(10)), IIF(LEN(@SecLoteDia)>2,LEN(@SecLoteDia),2));
                    SET @OrigenLoteFinal = 'INTERNO';
                END
                ELSE
                BEGIN
                    SET @LoteFinal       = NULL;
                    SET @OrigenLoteFinal = NULL;
                END

                IF @CtrlVenc = 1
                BEGIN
                    IF @VencComprobado = 1
                    BEGIN
                        IF @VencEntrada IS NULL
                            THROW 50023, N'Ingrese la fecha de vencimiento comprobada para el producto.', 1;

                        IF @VencEntrada < @FechaCorte
                            THROW 50024, N'No se permite aceptar mercadería vencida. Registre cantidad aceptada igual a cero y documente la incidencia.', 1;

                        SET @VencFinal        = @VencEntrada;
                        SET @EstadoVerifFinal = 'VERIFICADO';
                        SET @IdUsuVerifFinal  = @IdUsuarioRegistro;
                        SET @FechaVerifFinal  = @Ahora;
                        SET @ObsVerifFinal    = N'Vencimiento comprobado en recepción.';
                    END
                    ELSE
                    BEGIN
                        SET @VencFinal        = NULL;
                        SET @EstadoVerifFinal = 'PENDIENTE';
                        SET @IdUsuVerifFinal  = NULL;
                        SET @FechaVerifFinal  = NULL;
                        SET @ObsVerifFinal    = NULL;
                    END
                END
                ELSE
                BEGIN
                    SET @VencFinal        = NULL;
                    SET @EstadoVerifFinal = 'NO_REQUERIDO';
                    SET @IdUsuVerifFinal  = NULL;
                    SET @FechaVerifFinal  = NULL;
                    SET @ObsVerifFinal    = NULL;
                END

                INSERT INTO dbo.GruposExistencia (
                    IdExistencia, IdDetalleEntrada, IdOperacionAumento, FechaRecepcion,
                    Lote, OrigenLote, Vencimiento, EstadoVerificacionVencimiento,
                    IdUsuarioVerificacion, FechaVerificacion, ObservacionVerificacion,
                    CantidadRegistrada
                )
                VALUES (
                    @IdExistencia, @IdDetalle, NULL, @Ahora,
                    @LoteFinal, @OrigenLoteFinal, @VencFinal, @EstadoVerifFinal,
                    @IdUsuVerifFinal, @FechaVerifFinal, @ObsVerifFinal,
                    @CantAceptada
                );
            END

            IF @CantFaltante > 0
            BEGIN
                INSERT INTO dbo.IncidenciasRecepcion (
                    IdDetalleEntrada, Tipo, CantidadAfectada, Observaciones, FechaHora, IdUsuarioRegistro
                )
                VALUES (
                    @IdDetalle, 'FALTANTE', @CantFaltante,
                    ISNULL(@ObsIncLimpia, N'Diferencia respecto de la cantidad esperada.'),
                    @Ahora, @IdUsuarioRegistro
                );
                SET @IdIncidencia = SCOPE_IDENTITY();

                INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdIncidencia)
                VALUES (
                    'INCIDENCIA', @Ahora, @IdUsuarioRegistro,
                    CONCAT(N'Incidencia IN-', RIGHT(N'00000' + CAST(@IdIncidencia AS NVARCHAR(10)), IIF(LEN(@IdIncidencia)>5,LEN(@IdIncidencia),5)),
                           N': faltante de ', CAST(@CantFaltante AS NVARCHAR(30)), N' en renglón ', @Renglon, N'.'),
                    @IdIncidencia
                );
            END

            IF @CantNoAceptada > 0
            BEGIN
                INSERT INTO dbo.IncidenciasRecepcion (
                    IdDetalleEntrada, Tipo, CantidadAfectada, Observaciones, FechaHora, IdUsuarioRegistro
                )
                VALUES (
                    @IdDetalle, 'NO_ACEPTADO', @CantNoAceptada,
                    ISNULL(@ObsIncLimpia, N'Cantidad no aceptada durante la verificación física.'),
                    @Ahora, @IdUsuarioRegistro
                );
                SET @IdIncidencia = SCOPE_IDENTITY();

                INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdIncidencia)
                VALUES (
                    'INCIDENCIA', @Ahora, @IdUsuarioRegistro,
                    CONCAT(N'Incidencia IN-', RIGHT(N'00000' + CAST(@IdIncidencia AS NVARCHAR(10)), IIF(LEN(@IdIncidencia)>5,LEN(@IdIncidencia),5)),
                           N': no aceptado de ', CAST(@CantNoAceptada AS NVARCHAR(30)), N' en renglón ', @Renglon, N'.'),
                    @IdIncidencia
                );
            END

            IF @CantFaltante = 0 AND @CantNoAceptada = 0 AND @ObsIncLimpia IS NOT NULL
            BEGIN
                INSERT INTO dbo.IncidenciasRecepcion (
                    IdDetalleEntrada, Tipo, CantidadAfectada, Observaciones, FechaHora, IdUsuarioRegistro
                )
                VALUES (
                    @IdDetalle, 'OBSERVACION', 0, @ObsIncLimpia, @Ahora, @IdUsuarioRegistro
                );
                SET @IdIncidencia = SCOPE_IDENTITY();

                INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdIncidencia)
                VALUES (
                    'INCIDENCIA', @Ahora, @IdUsuarioRegistro,
                    CONCAT(N'Observación IN-', RIGHT(N'00000' + CAST(@IdIncidencia AS NVARCHAR(10)), IIF(LEN(@IdIncidencia)>5,LEN(@IdIncidencia),5)),
                           N' en renglón ', @Renglon, N': ', LEFT(@ObsIncLimpia, 250)),
                    @IdIncidencia
                );
            END

            FETCH NEXT FROM curDetalles INTO
                @Renglon, @IdExistencia, @CantEsperada, @CantRecibida, @CantAceptada,
                @LoteEntrada, @VencEntrada, @VencComprobado, @ObsInc;
        END

        CLOSE curDetalles;
        DEALLOCATE curDetalles;

        DECLARE @CodEntrada NVARCHAR(15) = N'EN-' + RIGHT(N'00000' + CAST(@IdEntradaGenerado AS NVARCHAR(10)), IIF(LEN(@IdEntradaGenerado)>5,LEN(@IdEntradaGenerado),5));
        DECLARE @ResumenEntrada NVARCHAR(400) = CASE
            WHEN @RenglonesConAceptacion > 0 THEN CONCAT(N'Entrada ', @CodEntrada, N' registrada. Renglones con aceptación: ', @RenglonesConAceptacion, N' de ', @TotalRenglones, N'.')
            ELSE CONCAT(N'Recepción ', @CodEntrada, N' sin aceptación (', @TotalRenglones, N' renglón/es, 0 aceptadas).')
        END;

        INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdEntrada)
        VALUES ('ENTRADA', @Ahora, @IdUsuarioRegistro, @ResumenEntrada, @IdEntradaGenerado);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF CURSOR_STATUS('local', 'curDetalles') >= -1
        BEGIN
            IF CURSOR_STATUS('local', 'curDetalles') >= 0 CLOSE curDetalles;
            DEALLOCATE curDetalles;
        END
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Stock_ConsultarExistencias
    @IdProducto   INT  = NULL,
    @IdUbicacion  INT  = NULL,
    @FechaCorte   DATE = NULL,
    @Pagina       INT  = 1,
    @TamanoPagina INT  = 100
AS
BEGIN
    SET NOCOUNT ON;

    SET @FechaCorte   = ISNULL(@FechaCorte, CAST(GETDATE() AS DATE));
    SET @Pagina       = CASE WHEN @Pagina < 1 THEN 1 ELSE @Pagina END;
    SET @TamanoPagina = CASE WHEN @TamanoPagina < 1 OR @TamanoPagina > 500 THEN 100 ELSE @TamanoPagina END;

    DECLARE @Offset BIGINT = (CONVERT(BIGINT,@Pagina) - 1) * @TamanoPagina;

    SELECT
        COUNT(*) OVER() AS TotalFilas,
        e.IdExistencia,
        e.IdProducto,
        p.Codigo                         AS CodigoProducto,
        p.Nombre                         AS NombreProducto,
        e.IdUnidadMedida,
        um.Simbolo                       AS UnidadControl,
        um.Dimension,
        um.FactorBase,
        um.DecimalesPermitidos,
        e.IdUbicacion,
        ub.Codigo                        AS CodigoUbicacion,
        ub.Nombre                        AS NombreUbicacion,
        ISNULL(SUM(ISNULL(g.CantidadRegistrada,0)), CAST(0 AS DECIMAL(18,3))) AS Registrada,
        ISNULL(SUM(
            CASE
                WHEN despacho.HabilitadoParaSalida=1
                THEN g.CantidadRegistrada
                ELSE 0
            END
        ), CAST(0 AS DECIMAL(18,3)))     AS Habilitada
    FROM dbo.Existencias e
    INNER JOIN dbo.Productos p         ON p.IdProducto      = e.IdProducto
    INNER JOIN dbo.UnidadesMedida um   ON um.IdUnidadMedida = e.IdUnidadMedida
    INNER JOIN dbo.Ubicaciones ub      ON ub.IdUbicacion    = e.IdUbicacion
    LEFT  JOIN dbo.GruposExistencia g  ON g.IdExistencia    = e.IdExistencia
    LEFT JOIN dbo.fn_GruposDespacho(@FechaCorte) despacho ON despacho.IdGrupo=g.IdGrupo
    WHERE e.Estado = 1 AND um.DecimalesPermitidos IS NOT NULL
      AND (@IdProducto  IS NULL OR e.IdProducto  = @IdProducto)
      AND (@IdUbicacion IS NULL OR e.IdUbicacion = @IdUbicacion)
    GROUP BY
        e.IdExistencia, e.IdProducto, p.Codigo, p.Nombre,
        e.IdUnidadMedida, um.Simbolo, um.Dimension, um.FactorBase, um.DecimalesPermitidos,
        e.IdUbicacion, ub.Codigo, ub.Nombre
    ORDER BY p.Codigo, um.Simbolo, ub.Codigo
    OFFSET @Offset ROWS FETCH NEXT @TamanoPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Stock_ConsultarGrupos
    @IdExistencia INT,
    @FechaCorte   DATE = NULL,
    @SoloConSaldo BIT  = 0
AS
BEGIN
    SET NOCOUNT ON;

    SET @FechaCorte = ISNULL(@FechaCorte, CAST(GETDATE() AS DATE));

    SELECT
        g.IdGrupo,
        g.IdExistencia,
        ISNULL(g.Lote, N'Sin lote')      AS Lote,
        g.OrigenLote,
        g.FechaRecepcion,
        g.Vencimiento,
        g.EstadoVerificacionVencimiento,
        g.CantidadRegistrada,
        um.DecimalesPermitidos,
        p.ControlVencimiento,
        despacho.TieneRevisionPendiente, despacho.HabilitadoParaSalida, despacho.CondicionDespacho
    FROM dbo.GruposExistencia g
    INNER JOIN dbo.Existencias e     ON e.IdExistencia    = g.IdExistencia
    INNER JOIN dbo.Productos p       ON p.IdProducto      = e.IdProducto
    INNER JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida = e.IdUnidadMedida
    JOIN dbo.fn_GruposDespacho(@FechaCorte) despacho ON despacho.IdGrupo=g.IdGrupo
    WHERE g.IdExistencia = @IdExistencia
      AND (@SoloConSaldo = 0 OR g.CantidadRegistrada > 0)
    ORDER BY
        CASE WHEN g.CantidadRegistrada > 0 THEN 0 ELSE 1 END,
        CASE WHEN p.ControlVencimiento = 1 AND g.Vencimiento IS NOT NULL THEN 0 ELSE 1 END,
        g.Vencimiento ASC,
        g.FechaRecepcion ASC,
        g.IdGrupo ASC;
END
GO
