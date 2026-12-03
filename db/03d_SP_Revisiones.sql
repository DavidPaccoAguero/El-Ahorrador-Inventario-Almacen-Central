SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Revision_SiguienteConfirmacion
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(MAX(NumeroConfirmacion), 0) + 1 AS SiguienteNumero
    FROM dbo.OperacionesRevisables
    WHERE IdUsuarioRegistro = @IdUsuario;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Revision_RegistrarAjusteAtomico
    @IdUsuarioRegistro     INT,
    @NumeroConfirmacion    INT,
    @ReferenciaOrigen      NVARCHAR(80),
    @RenglonOrigen         INT,
    @IdExistencia          INT,
    @DireccionAjuste       VARCHAR(12),
    @IdGrupoAfectado       INT           = NULL,
    @Cantidad              DECIMAL(18,3),
    @Motivo                NVARCHAR(300),
    @LoteNuevoGrupo        NVARCHAR(60)  = NULL,
    @VencimientoNuevoGrupo DATE          = NULL,
    @VencimientoPendiente  BIT           = 0,
    @FechaCorte            DATE,
    @IdOperacionGenerado   INT OUTPUT,
    @YaRegistrada          BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @FechaCorte = CONVERT(DATE,GETDATE());
    SET @IdOperacionGenerado = NULL;
    SET @YaRegistrada = 0;

    DECLARE @Ahora         DATETIME  = GETDATE();
    DECLARE @RefNorm       NVARCHAR(80)  = REPLACE(REPLACE(UPPER(LTRIM(RTRIM(ISNULL(@ReferenciaOrigen, N'')))), N' ', N''), N'-', N'');
    DECLARE @MotivoLimpio  NVARCHAR(300) = LTRIM(RTRIM(ISNULL(@Motivo, N'')));
    DECLARE @DecPermitidos TINYINT;
    DECLARE @CtrlLote      BIT;
    DECLARE @CtrlVenc      BIT;
    DECLARE @LoteFinal     NVARCHAR(60)  = NULL;
    DECLARE @OrigenLote    VARCHAR(12)   = NULL;
    DECLARE @VencFinal     DATE          = NULL;
    DECLARE @VencPendFinal BIT           = 0;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuarioRegistro AND Estado = 1)
            THROW 50040, N'La cuenta de usuario no se encuentra activa.', 1;

        SELECT @IdOperacionGenerado = IdOperacion
        FROM dbo.OperacionesRevisables WITH (UPDLOCK, HOLDLOCK)
        WHERE IdUsuarioRegistro = @IdUsuarioRegistro
          AND NumeroConfirmacion = @NumeroConfirmacion;

        IF @IdOperacionGenerado IS NOT NULL
        BEGIN
            SET @YaRegistrada = 1;
            COMMIT TRANSACTION;
            RETURN;
        END

        IF @RefNorm = N'' OR @RenglonOrigen <= 0 OR @MotivoLimpio = N'' OR @Cantidad <= 0
            THROW 50041, N'Complete referencia de origen, renglón positivo, motivo y cantidad positiva.', 1;

        IF @DireccionAjuste NOT IN ('AUMENTO', 'DISMINUCION')
            THROW 50042, N'Seleccione una dirección de ajuste válida (AUMENTO o DISMINUCION).', 1;

        SELECT
            @DecPermitidos = um.DecimalesPermitidos,
            @CtrlLote      = p.ControlLote,
            @CtrlVenc      = p.ControlVencimiento
        FROM dbo.Existencias e
        INNER JOIN dbo.Productos p       ON p.IdProducto      = e.IdProducto
        INNER JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida = e.IdUnidadMedida
        INNER JOIN dbo.Ubicaciones ub    ON ub.IdUbicacion    = e.IdUbicacion
        WHERE e.IdExistencia = @IdExistencia
          AND e.Estado = 1 AND p.Estado = 1 AND um.Estado = 1 AND ub.Estado = 1;

        IF @DecPermitidos IS NULL
            THROW 50043, N'Seleccione una combinación activa de producto, unidad y ubicación.', 1;

        IF @DecPermitidos = 0 AND @Cantidad <> FLOOR(@Cantidad)
            THROW 50044, N'La unidad seleccionada solo admite cantidades enteras.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.OperacionesRevisables WITH (UPDLOCK, HOLDLOCK)
            WHERE ReferenciaOrigen = @RefNorm
              AND RenglonOrigen = @RenglonOrigen
              AND IdExistencia = @IdExistencia
              AND Estado IN ('PENDIENTE', 'AUTORIZADO')
        )
            THROW 50045, N'La referencia y el renglón ya están vinculados con un ajuste o una pérdida activa.', 1;

        IF @DireccionAjuste = 'DISMINUCION'
        BEGIN
            IF @IdGrupoAfectado IS NULL
                THROW 50046, N'Seleccione el grupo afectado para el ajuste de disminución.', 1;

            DECLARE @SaldoGrupo DECIMAL(18,3);
            SELECT @SaldoGrupo = CantidadRegistrada
            FROM dbo.GruposExistencia WITH (UPDLOCK, HOLDLOCK)
            WHERE IdGrupo = @IdGrupoAfectado AND IdExistencia = @IdExistencia;

            IF @SaldoGrupo IS NULL
                THROW 50047, N'El grupo seleccionado no corresponde al producto, unidad y ubicación indicados.', 1;

            IF @SaldoGrupo < @Cantidad
                THROW 50048, N'La cantidad del ajuste de disminución supera la cantidad registrada del grupo.', 1;

            IF EXISTS (
                SELECT 1
                FROM dbo.OperacionesRevisables WITH (UPDLOCK, HOLDLOCK)
                WHERE IdGrupoAfectado = @IdGrupoAfectado AND Estado = 'PENDIENTE'
            )
                THROW 50049, N'El grupo seleccionado ya cuenta con una disminución o pérdida pendiente de revisión.', 1;
        END
        ELSE
        BEGIN
            SET @IdGrupoAfectado = NULL;

            DECLARE @LoteLimpio NVARCHAR(60) = NULLIF(UPPER(LTRIM(RTRIM(ISNULL(@LoteNuevoGrupo, N'')))), N'');
            IF @LoteLimpio IS NOT NULL
            BEGIN
                SET @LoteFinal  = @LoteLimpio;
                SET @OrigenLote = 'FABRICANTE';
            END
            ELSE IF @CtrlLote = 1
            BEGIN
                DECLARE @PrefAj NVARCHAR(18) = N'INT-AJ-' + CONVERT(NVARCHAR(8), @FechaCorte, 112) + N'-';
                DECLARE @SeqAj INT = (
                    SELECT COUNT(*) + 1
                    FROM dbo.OperacionesRevisables WITH (UPDLOCK, HOLDLOCK)
                    WHERE LoteNuevoGrupo LIKE @PrefAj + N'%'
                );
                SET @LoteFinal  = @PrefAj + RIGHT(N'00' + CAST(@SeqAj AS NVARCHAR(10)), IIF(LEN(@SeqAj)>2,LEN(@SeqAj),2));
                SET @OrigenLote = 'INTERNO';
            END

            IF @CtrlVenc = 1
            BEGIN
                IF @VencimientoPendiente = 1
                BEGIN
                    SET @VencPendFinal = 1;
                    SET @VencFinal     = NULL;
                END
                ELSE
                BEGIN
                    IF @VencimientoNuevoGrupo IS NULL OR @VencimientoNuevoGrupo < @FechaCorte
                        THROW 50050, N'Para un aumento con vencimiento comprobado ingrese una fecha vigente o marque vencimiento pendiente.', 1;

                    SET @VencPendFinal = 0;
                    SET @VencFinal     = @VencimientoNuevoGrupo;
                END
            END
            ELSE
            BEGIN
                SET @VencPendFinal = 0;
                SET @VencFinal     = NULL;
            END
        END

        INSERT INTO dbo.OperacionesRevisables (
            TipoOperacion, NumeroConfirmacion, ReferenciaOrigen, RenglonOrigen,
            IdExistencia, IdGrupoAfectado, Cantidad, DireccionAjuste, TipoPerdida, Motivo,
            LoteNuevoGrupo, OrigenLoteNuevoGrupo, VencimientoNuevoGrupo, VencimientoPendiente,
            Estado, FechaRegistro, IdUsuarioRegistro
        )
        VALUES (
            'AJUSTE', @NumeroConfirmacion, @RefNorm, @RenglonOrigen,
            @IdExistencia, @IdGrupoAfectado, @Cantidad, @DireccionAjuste, NULL, @MotivoLimpio,
            @LoteFinal, @OrigenLote, @VencFinal, @VencPendFinal,
            'PENDIENTE', @Ahora, @IdUsuarioRegistro
        );

        SET @IdOperacionGenerado = SCOPE_IDENTITY();

        DECLARE @CodAj NVARCHAR(15) = N'AJ-' + RIGHT(N'00000' + CAST(@IdOperacionGenerado AS NVARCHAR(10)), IIF(LEN(@IdOperacionGenerado)>5,LEN(@IdOperacionGenerado),5));

        INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdOperacion)
        VALUES (
            'AJUSTE', @Ahora, @IdUsuarioRegistro,
            CONCAT(N'Ajuste ', @CodAj, N' (', @DireccionAjuste, N', ', CAST(@Cantidad AS NVARCHAR(30)),
                   N') registrado como PENDIENTE. Ref: ', @RefNorm, N' #', @RenglonOrigen, N'.'),
            @IdOperacionGenerado
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Revision_RegistrarPerdidaAtomico
    @IdUsuarioRegistro   INT,
    @NumeroConfirmacion  INT,
    @ReferenciaOrigen    NVARCHAR(80),
    @RenglonOrigen       INT,
    @IdExistencia        INT,
    @IdGrupoAfectado     INT,
    @Cantidad            DECIMAL(18,3),
    @TipoPerdida         NVARCHAR(80),
    @Motivo              NVARCHAR(300) = NULL,
    @IdOperacionGenerado INT OUTPUT,
    @YaRegistrada        BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @IdOperacionGenerado = NULL;
    SET @YaRegistrada = 0;

    DECLARE @Ahora         DATETIME  = GETDATE();
    DECLARE @RefNorm       NVARCHAR(80)  = REPLACE(REPLACE(UPPER(LTRIM(RTRIM(ISNULL(@ReferenciaOrigen, N'')))), N' ', N''), N'-', N'');
    DECLARE @TipoLimpio    NVARCHAR(80)  = LTRIM(RTRIM(ISNULL(@TipoPerdida, N'')));
    DECLARE @MotivoLimpio  NVARCHAR(300) = NULLIF(LTRIM(RTRIM(ISNULL(@Motivo, N''))), N'');
    DECLARE @DecPermitidos TINYINT;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuarioRegistro AND Estado = 1)
            THROW 50040, N'La cuenta de usuario no se encuentra activa.', 1;

        SELECT @IdOperacionGenerado = IdOperacion
        FROM dbo.OperacionesRevisables WITH (UPDLOCK, HOLDLOCK)
        WHERE IdUsuarioRegistro = @IdUsuarioRegistro
          AND NumeroConfirmacion = @NumeroConfirmacion;

        IF @IdOperacionGenerado IS NOT NULL
        BEGIN
            SET @YaRegistrada = 1;
            COMMIT TRANSACTION;
            RETURN;
        END

        IF @RefNorm = N'' OR @RenglonOrigen <= 0 OR @TipoLimpio = N'' OR @Cantidad <= 0
            THROW 50041, N'Complete referencia de origen, renglón positivo, tipo de pérdida y cantidad positiva.', 1;

        SELECT @DecPermitidos = um.DecimalesPermitidos
        FROM dbo.Existencias e
        INNER JOIN dbo.Productos p       ON p.IdProducto      = e.IdProducto
        INNER JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida = e.IdUnidadMedida
        INNER JOIN dbo.Ubicaciones ub    ON ub.IdUbicacion    = e.IdUbicacion
        WHERE e.IdExistencia = @IdExistencia
          AND e.Estado = 1 AND p.Estado = 1 AND um.Estado = 1 AND ub.Estado = 1;

        IF @DecPermitidos IS NULL
            THROW 50043, N'Seleccione una combinación activa de producto, unidad y ubicación.', 1;

        IF @DecPermitidos = 0 AND @Cantidad <> FLOOR(@Cantidad)
            THROW 50044, N'La unidad seleccionada solo admite cantidades enteras.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.OperacionesRevisables WITH (UPDLOCK, HOLDLOCK)
            WHERE ReferenciaOrigen = @RefNorm
              AND RenglonOrigen = @RenglonOrigen
              AND IdExistencia = @IdExistencia
              AND Estado IN ('PENDIENTE', 'AUTORIZADO')
        )
            THROW 50045, N'La referencia y el renglón ya están vinculados con un ajuste o una pérdida activa.', 1;

        DECLARE @SaldoGrupo DECIMAL(18,3);
        SELECT @SaldoGrupo = CantidadRegistrada
        FROM dbo.GruposExistencia WITH (UPDLOCK, HOLDLOCK)
        WHERE IdGrupo = @IdGrupoAfectado AND IdExistencia = @IdExistencia;

        IF @SaldoGrupo IS NULL
            THROW 50047, N'El grupo seleccionado no corresponde al producto, unidad y ubicación indicados.', 1;

        IF @SaldoGrupo < @Cantidad
            THROW 50048, N'La cantidad de la pérdida supera la cantidad registrada del grupo.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.OperacionesRevisables WITH (UPDLOCK, HOLDLOCK)
            WHERE IdGrupoAfectado = @IdGrupoAfectado AND Estado = 'PENDIENTE'
        )
            THROW 50049, N'El grupo seleccionado ya cuenta con una disminución o pérdida pendiente de revisión.', 1;

        INSERT INTO dbo.OperacionesRevisables (
            TipoOperacion, NumeroConfirmacion, ReferenciaOrigen, RenglonOrigen,
            IdExistencia, IdGrupoAfectado, Cantidad, DireccionAjuste, TipoPerdida, Motivo,
            LoteNuevoGrupo, OrigenLoteNuevoGrupo, VencimientoNuevoGrupo, VencimientoPendiente,
            Estado, FechaRegistro, IdUsuarioRegistro
        )
        VALUES (
            'PERDIDA', @NumeroConfirmacion, @RefNorm, @RenglonOrigen,
            @IdExistencia, @IdGrupoAfectado, @Cantidad, NULL, @TipoLimpio, @MotivoLimpio,
            NULL, NULL, NULL, 0,
            'PENDIENTE', @Ahora, @IdUsuarioRegistro
        );

        SET @IdOperacionGenerado = SCOPE_IDENTITY();

        DECLARE @CodPe NVARCHAR(15) = N'PE-' + RIGHT(N'00000' + CAST(@IdOperacionGenerado AS NVARCHAR(10)), IIF(LEN(@IdOperacionGenerado)>5,LEN(@IdOperacionGenerado),5));

        INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdOperacion)
        VALUES (
            'PERDIDA', @Ahora, @IdUsuarioRegistro,
            CONCAT(N'Pérdida ', @CodPe, N' (', @TipoLimpio, N', ', CAST(@Cantidad AS NVARCHAR(30)),
                   N') registrada como PENDIENTE. Ref: ', @RefNorm, N' #', @RenglonOrigen, N'.'),
            @IdOperacionGenerado
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
