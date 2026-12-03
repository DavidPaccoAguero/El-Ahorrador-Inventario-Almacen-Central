-- Actualización del esquema sobre la misma base y dentro de la transacción del inicializador.
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Entradas')
           AND name='FechaHora' AND system_type_id=42)
BEGIN
    DROP INDEX IF EXISTS IX_GruposExistencia_RotacionFEFO ON dbo.GruposExistencia;
    DROP INDEX IF EXISTS IX_HistorialOperaciones_FechaTipo ON dbo.HistorialOperaciones;
    DROP INDEX IF EXISTS IX_OperacionesRevisables_EstadoTipo ON dbo.OperacionesRevisables;

    DECLARE @tabla NVARCHAR(130), @col NVARCHAR(130), @nula BIT, @defecto NVARCHAR(130),
            @sql NVARCHAR(MAX), @reponer NVARCHAR(MAX) = N'';
    DECLARE fechas CURSOR LOCAL FAST_FORWARD FOR
        SELECT OBJECT_NAME(c.object_id), c.name, c.is_nullable, d.name
        FROM sys.columns c LEFT JOIN sys.default_constraints d ON d.object_id=c.default_object_id
        WHERE c.system_type_id=42 AND c.object_id IN (
            OBJECT_ID(N'dbo.Entradas'), OBJECT_ID(N'dbo.IncidenciasRecepcion'),
            OBJECT_ID(N'dbo.OperacionesRevisables'), OBJECT_ID(N'dbo.GruposExistencia'),
            OBJECT_ID(N'dbo.Salidas'), OBJECT_ID(N'dbo.HistorialOperaciones'));
    SELECT @reponer += N'ALTER TABLE dbo.' + QUOTENAME(OBJECT_NAME(parent_object_id)) +
        N' WITH CHECK ADD CONSTRAINT ' + QUOTENAME(name) + N' CHECK ' + definition + N';'
    FROM sys.check_constraints
    WHERE name IN ('CK_OperacionesRevisables_Decision','CK_GruposExistencia_CoherenciaVencimiento');
    ALTER TABLE dbo.OperacionesRevisables DROP CONSTRAINT CK_OperacionesRevisables_Decision;
    ALTER TABLE dbo.GruposExistencia DROP CONSTRAINT CK_GruposExistencia_CoherenciaVencimiento;
    OPEN fechas;
    FETCH NEXT FROM fechas INTO @tabla, @col, @nula, @defecto;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @sql = N'';
        IF @defecto IS NOT NULL
            SET @sql += N'ALTER TABLE dbo.'+QUOTENAME(@tabla)+N' DROP CONSTRAINT '+QUOTENAME(@defecto)+N';';
        SET @sql += N'ALTER TABLE dbo.'+QUOTENAME(@tabla)+N' ALTER COLUMN '+QUOTENAME(@col)
            + N' DATETIME ' + IIF(@nula=1,N'NULL;',N'NOT NULL;');
        IF @defecto IS NOT NULL
            SET @sql += N'ALTER TABLE dbo.'+QUOTENAME(@tabla)+N' ADD CONSTRAINT '+QUOTENAME(@defecto)
                + N' DEFAULT GETDATE() FOR '+QUOTENAME(@col)+N';';
        EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM fechas INTO @tabla, @col, @nula, @defecto;
    END;
    CLOSE fechas;
    DEALLOCATE fechas;
    EXEC sys.sp_executesql @reponer;
END;
GO
ALTER TABLE dbo.DetallesEntrada DROP CONSTRAINT CK_DetallesEntrada_Recibida;
ALTER TABLE dbo.DetallesEntrada WITH CHECK ADD CONSTRAINT CK_DetallesEntrada_Recibida CHECK (CantidadRecibida >= 0);

DROP INDEX IF EXISTS UQ_GruposExistencia_DetalleEntrada ON dbo.GruposExistencia;
DROP INDEX IF EXISTS UQ_GruposExistencia_OperacionAumento ON dbo.GruposExistencia;

ALTER TABLE dbo.DetallesEntrada ADD CONSTRAINT UQ_DetallesEntrada_Origen UNIQUE (IdDetalleEntrada, IdExistencia);
ALTER TABLE dbo.OperacionesRevisables ADD CONSTRAINT UQ_OperacionesRevisables_Origen UNIQUE (IdOperacion, IdExistencia);
ALTER TABLE dbo.GruposExistencia ADD CONSTRAINT UQ_GruposExistencia_Origen UNIQUE (IdGrupo, IdExistencia);
ALTER TABLE dbo.GruposExistencia DROP CONSTRAINT FK_GruposExistencia_DetallesEntrada, FK_GruposExistencia_OperacionesAumento;
ALTER TABLE dbo.GruposExistencia WITH CHECK ADD
    CONSTRAINT FK_GruposExistencia_DetallesEntrada FOREIGN KEY (IdDetalleEntrada, IdExistencia)
        REFERENCES dbo.DetallesEntrada (IdDetalleEntrada, IdExistencia),
    CONSTRAINT FK_GruposExistencia_OperacionesAumento FOREIGN KEY (IdOperacionAumento, IdExistencia)
        REFERENCES dbo.OperacionesRevisables (IdOperacion, IdExistencia);
ALTER TABLE dbo.OperacionesRevisables DROP CONSTRAINT FK_OperacionesRevisables_GruposExistencia;
ALTER TABLE dbo.OperacionesRevisables WITH CHECK ADD CONSTRAINT FK_OperacionesRevisables_GruposExistencia
    FOREIGN KEY (IdGrupoAfectado, IdExistencia) REFERENCES dbo.GruposExistencia (IdGrupo, IdExistencia);

IF EXISTS (SELECT 1 FROM dbo.DetallesSalidaGrupo dg
    JOIN dbo.DetallesSalida d ON d.IdDetalleSalida=dg.IdDetalleSalida
    JOIN dbo.GruposExistencia g ON g.IdGrupo=dg.IdGrupo WHERE d.IdExistencia<>g.IdExistencia)
    THROW 50101, N'Una salida antigua referencia un grupo de otra existencia.', 1;
GO

CREATE OR ALTER TRIGGER dbo.trg_Grupos_ValidarAumento ON dbo.GruposExistencia
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.OperacionesRevisables o ON o.IdOperacion=i.IdOperacionAumento
        WHERE o.TipoOperacion<>'AJUSTE' OR o.DireccionAjuste<>'AUMENTO' OR o.Estado<>'AUTORIZADO')
        THROW 50102, N'Un grupo nuevo por ajuste requiere un aumento autorizado.', 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.DetallesSalidaGrupo dg ON dg.IdGrupo=i.IdGrupo
        JOIN dbo.DetallesSalida d ON d.IdDetalleSalida=dg.IdDetalleSalida WHERE d.IdExistencia<>i.IdExistencia)
        THROW 50102, N'El grupo pertenece a otra existencia.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_DetallesSalidaGrupo_ValidarExistencia ON dbo.DetallesSalidaGrupo
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.DetallesSalida d ON d.IdDetalleSalida=i.IdDetalleSalida
        JOIN dbo.GruposExistencia g ON g.IdGrupo=i.IdGrupo WHERE d.IdExistencia<>g.IdExistencia)
        THROW 50102, N'El grupo pertenece a otra existencia.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_DetallesSalida_ValidarExistencia ON dbo.DetallesSalida
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.DetallesSalidaGrupo dg ON dg.IdDetalleSalida=i.IdDetalleSalida
        JOIN dbo.GruposExistencia g ON g.IdGrupo=dg.IdGrupo WHERE i.IdExistencia<>g.IdExistencia)
        THROW 50102, N'El grupo pertenece a otra existencia.', 1;
END;
GO
