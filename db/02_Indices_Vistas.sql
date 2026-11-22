USE ElAhorrador;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_GruposExistencia_DetalleEntrada' AND object_id = OBJECT_ID(N'dbo.GruposExistencia'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_GruposExistencia_DetalleEntrada
        ON dbo.GruposExistencia (IdDetalleEntrada)
        WHERE IdDetalleEntrada IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_GruposExistencia_OperacionAumento' AND object_id = OBJECT_ID(N'dbo.GruposExistencia'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_GruposExistencia_OperacionAumento
        ON dbo.GruposExistencia (IdOperacionAumento)
        WHERE IdOperacionAumento IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_OperacionesRevisables_OrigenUnico' AND object_id = OBJECT_ID(N'dbo.OperacionesRevisables'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_OperacionesRevisables_OrigenUnico
        ON dbo.OperacionesRevisables (ReferenciaOrigen, RenglonOrigen, IdExistencia)
        WHERE Estado IN ('PENDIENTE', 'AUTORIZADO');
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_OperacionesRevisables_DisminucionPendienteUnica' AND object_id = OBJECT_ID(N'dbo.OperacionesRevisables'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_OperacionesRevisables_DisminucionPendienteUnica
        ON dbo.OperacionesRevisables (IdGrupoAfectado)
        WHERE Estado = 'PENDIENTE' AND IdGrupoAfectado IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_GruposExistencia_RotacionFEFO' AND object_id = OBJECT_ID(N'dbo.GruposExistencia'))
    CREATE NONCLUSTERED INDEX IX_GruposExistencia_RotacionFEFO
        ON dbo.GruposExistencia (IdExistencia, EstadoVerificacionVencimiento, Vencimiento, FechaRecepcion, IdGrupo)
        INCLUDE (CantidadRegistrada, Lote, OrigenLote)
        WHERE CantidadRegistrada > 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HistorialOperaciones_FechaTipo' AND object_id = OBJECT_ID(N'dbo.HistorialOperaciones'))
    CREATE NONCLUSTERED INDEX IX_HistorialOperaciones_FechaTipo
        ON dbo.HistorialOperaciones (FechaHora DESC, TipoOperacion)
        INCLUDE (IdUsuario, Resumen, IdEntrada, IdIncidencia, IdSalida, IdOperacion, IdGrupoVerificado);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DetallesEntrada_EntradaExistencia' AND object_id = OBJECT_ID(N'dbo.DetallesEntrada'))
    CREATE NONCLUSTERED INDEX IX_DetallesEntrada_EntradaExistencia
        ON dbo.DetallesEntrada (IdEntrada, IdExistencia);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DetallesSalida_SalidaExistencia' AND object_id = OBJECT_ID(N'dbo.DetallesSalida'))
    CREATE NONCLUSTERED INDEX IX_DetallesSalida_SalidaExistencia
        ON dbo.DetallesSalida (IdSalida, IdExistencia);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_OperacionesRevisables_EstadoTipo' AND object_id = OBJECT_ID(N'dbo.OperacionesRevisables'))
    CREATE NONCLUSTERED INDEX IX_OperacionesRevisables_EstadoTipo
        ON dbo.OperacionesRevisables (Estado, TipoOperacion, FechaRegistro DESC)
        INCLUDE (IdExistencia, IdGrupoAfectado, Cantidad, DireccionAjuste, TipoPerdida, IdUsuarioRegistro);
GO

CREATE OR ALTER VIEW dbo.vw_GruposExistencia
AS
SELECT
    g.IdGrupo,
    g.IdExistencia,
    e.IdProducto,
    p.Codigo                         AS CodigoProducto,
    p.Nombre                         AS NombreProducto,
    cat.IdCategoria,
    cat.Nombre                       AS NombreCategoria,
    cl.IdClasificacion,
    cl.Codigo                        AS CodigoClasificacion,
    cl.Nombre                        AS NombreClasificacion,
    tc.IdTipoConservacion,
    tc.Codigo                        AS CodigoConservacion,
    tc.Nombre                        AS NombreConservacion,
    p.ControlLote,
    p.ControlVencimiento,
    e.IdUnidadMedida,
    um.Nombre                        AS NombreUnidad,
    um.Simbolo                       AS UnidadControl,
    um.DecimalesPermitidos,
    e.IdUbicacion,
    ub.Codigo                        AS CodigoUbicacion,
    ub.Nombre                        AS NombreUbicacion,
    z.IdZona,
    z.Nombre                         AS NombreZona,
    g.FechaRecepcion,
    ISNULL(g.Lote, N'Sin lote')      AS Lote,
    g.OrigenLote,
    g.Vencimiento,
    g.EstadoVerificacionVencimiento,
    g.IdUsuarioVerificacion,
    g.FechaVerificacion,
    g.ObservacionVerificacion,
    g.CantidadRegistrada,
    CAST(CASE
        WHEN EXISTS (
            SELECT 1 FROM dbo.OperacionesRevisables op
            WHERE op.IdGrupoAfectado = g.IdGrupo AND op.Estado = 'PENDIENTE'
        ) THEN 1 ELSE 0
    END AS BIT)                      AS TieneRevisionPendiente,
    CAST(CASE
        WHEN g.CantidadRegistrada <= 0 THEN 0
        WHEN g.EstadoVerificacionVencimiento = 'PENDIENTE' THEN 0
        WHEN g.Vencimiento IS NOT NULL AND g.Vencimiento < CAST(SYSDATETIME() AS DATE) THEN 0
        WHEN EXISTS (
            SELECT 1 FROM dbo.OperacionesRevisables op
            WHERE op.IdGrupoAfectado = g.IdGrupo AND op.Estado = 'PENDIENTE'
        ) THEN 0
        ELSE 1
    END AS BIT)                      AS HabilitadoParaSalida,
    CASE
        WHEN g.CantidadRegistrada <= 0 THEN N'Sin stock'
        WHEN EXISTS (
            SELECT 1 FROM dbo.OperacionesRevisables op
            WHERE op.IdGrupoAfectado = g.IdGrupo AND op.Estado = 'PENDIENTE'
        ) THEN N'Bloqueado (revisión pendiente)'
        WHEN g.EstadoVerificacionVencimiento = 'PENDIENTE' THEN N'Bloqueado (vencimiento pendiente)'
        WHEN g.Vencimiento IS NOT NULL AND g.Vencimiento < CAST(SYSDATETIME() AS DATE) THEN N'Bloqueado (vencido)'
        ELSE N'Habilitado'
    END                              AS CondicionDespacho
FROM dbo.GruposExistencia g
INNER JOIN dbo.Existencias e        ON e.IdExistencia        = g.IdExistencia
INNER JOIN dbo.Productos p          ON p.IdProducto          = e.IdProducto
INNER JOIN dbo.Categorias cat       ON cat.IdCategoria       = p.IdCategoria
INNER JOIN dbo.Clasificaciones cl   ON cl.IdClasificacion    = cat.IdClasificacion
INNER JOIN dbo.TiposConservacion tc ON tc.IdTipoConservacion = p.IdTipoConservacion
INNER JOIN dbo.UnidadesMedida um    ON um.IdUnidadMedida     = e.IdUnidadMedida
INNER JOIN dbo.Ubicaciones ub       ON ub.IdUbicacion        = e.IdUbicacion
INNER JOIN dbo.Zonas z              ON z.IdZona              = ub.IdZona;
GO

CREATE OR ALTER VIEW dbo.vw_Existencias
AS
SELECT
    e.IdExistencia,
    e.IdProducto,
    p.Codigo                         AS CodigoProducto,
    p.Nombre                         AS NombreProducto,
    e.IdUnidadMedida,
    um.Simbolo                       AS UnidadControl,
    um.DecimalesPermitidos,
    e.IdUbicacion,
    ub.Codigo                        AS CodigoUbicacion,
    ub.Nombre                        AS NombreUbicacion,
    e.Estado,
    ISNULL(SUM(vg.CantidadRegistrada), CAST(0 AS DECIMAL(18,3))) AS Registrada,
    ISNULL(SUM(CASE WHEN vg.HabilitadoParaSalida = 1 THEN vg.CantidadRegistrada ELSE 0 END), CAST(0 AS DECIMAL(18,3))) AS Habilitada
FROM dbo.Existencias e
INNER JOIN dbo.Productos p            ON p.IdProducto      = e.IdProducto
INNER JOIN dbo.UnidadesMedida um      ON um.IdUnidadMedida = e.IdUnidadMedida
INNER JOIN dbo.Ubicaciones ub         ON ub.IdUbicacion    = e.IdUbicacion
LEFT  JOIN dbo.vw_GruposExistencia vg ON vg.IdExistencia   = e.IdExistencia
GROUP BY
    e.IdExistencia, e.IdProducto, p.Codigo, p.Nombre,
    e.IdUnidadMedida, um.Simbolo, um.DecimalesPermitidos,
    e.IdUbicacion, ub.Codigo, ub.Nombre, e.Estado;
GO
