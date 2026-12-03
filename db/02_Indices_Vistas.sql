SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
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

CREATE OR ALTER VIEW dbo.vw_ExistenciasActivas
AS
SELECT e.IdExistencia,e.IdProducto,e.IdUnidadMedida,e.IdUbicacion
FROM dbo.Existencias e
JOIN dbo.Productos p ON p.IdProducto=e.IdProducto
JOIN dbo.Categorias c ON c.IdCategoria=p.IdCategoria
JOIN dbo.Clasificaciones cl ON cl.IdClasificacion=c.IdClasificacion
JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida=e.IdUnidadMedida
JOIN dbo.Ubicaciones ub ON ub.IdUbicacion=e.IdUbicacion
JOIN dbo.Zonas z ON z.IdZona=ub.IdZona
JOIN dbo.ZonasConservacion zc ON zc.IdZona=z.IdZona AND zc.IdTipoConservacion=ub.IdTipoConservacion
JOIN dbo.TiposConservacion tc ON tc.IdTipoConservacion=ub.IdTipoConservacion
WHERE e.Estado=1 AND p.Estado=1 AND c.Estado=1 AND cl.Estado=1 AND um.Estado=1
    AND um.HabilitadaControlStock=1 AND ub.Estado=1 AND z.Estado=1 AND zc.Estado=1 AND tc.Estado=1
    AND p.IdTipoConservacion=ub.IdTipoConservacion AND c.IdClasificacion=z.IdClasificacion;
GO

CREATE OR ALTER FUNCTION dbo.fn_GruposDespacho(@FechaCorte DATE)
RETURNS TABLE
AS
RETURN (
    SELECT g.IdGrupo,g.IdExistencia,
           CONVERT(BIT,IIF(r.IdGrupoAfectado IS NULL,0,1)) AS TieneRevisionPendiente,
           CONVERT(BIT,IIF(c.Estado=N'Habilitado',1,0)) AS HabilitadoParaSalida,
           c.Estado AS CondicionDespacho
    FROM dbo.GruposExistencia g
    JOIN dbo.Existencias e ON e.IdExistencia=g.IdExistencia
    JOIN dbo.Productos p ON p.IdProducto=e.IdProducto
    LEFT JOIN dbo.vw_ExistenciasActivas a ON a.IdExistencia=g.IdExistencia
    LEFT JOIN dbo.OperacionesRevisables r ON r.IdGrupoAfectado=g.IdGrupo AND r.Estado='PENDIENTE'
    CROSS APPLY (VALUES (CASE
        WHEN g.CantidadRegistrada<=0 THEN N'Sin stock'
        WHEN a.IdExistencia IS NULL THEN N'Bloqueado (catálogo inactivo o incompatible)'
        WHEN r.IdGrupoAfectado IS NOT NULL THEN N'Bloqueado (revisión pendiente)'
        WHEN g.EstadoVerificacionVencimiento='PENDIENTE'
            OR (p.ControlVencimiento=1 AND g.EstadoVerificacionVencimiento<>'VERIFICADO')
            THEN N'Bloqueado (vencimiento pendiente)'
        WHEN g.Vencimiento<@FechaCorte THEN N'Bloqueado (vencido)'
        ELSE N'Habilitado' END)) c(Estado)
);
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
    d.TieneRevisionPendiente, d.HabilitadoParaSalida, d.CondicionDespacho
FROM dbo.GruposExistencia g
INNER JOIN dbo.Existencias e        ON e.IdExistencia        = g.IdExistencia
INNER JOIN dbo.Productos p          ON p.IdProducto          = e.IdProducto
INNER JOIN dbo.Categorias cat       ON cat.IdCategoria       = p.IdCategoria
INNER JOIN dbo.Clasificaciones cl   ON cl.IdClasificacion    = cat.IdClasificacion
INNER JOIN dbo.TiposConservacion tc ON tc.IdTipoConservacion = p.IdTipoConservacion
INNER JOIN dbo.UnidadesMedida um    ON um.IdUnidadMedida     = e.IdUnidadMedida
INNER JOIN dbo.Ubicaciones ub       ON ub.IdUbicacion        = e.IdUbicacion
INNER JOIN dbo.Zonas z              ON z.IdZona              = ub.IdZona
JOIN dbo.fn_GruposDespacho(CONVERT(DATE,GETDATE())) d ON d.IdGrupo=g.IdGrupo;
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
