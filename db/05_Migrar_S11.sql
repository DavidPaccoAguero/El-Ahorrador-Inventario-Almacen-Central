-- La aplicación ya convirtió las credenciales y conserva los identificadores.
IF EXISTS (
    SELECT 1 FROM dbo.GrupoExistencia g
    LEFT JOIN dbo.DetalleEntrada d ON d.IdDetalleEntrada = g.IdDetalleEntrada
    WHERE d.IdDetalleEntrada IS NULL OR d.IdProducto <> g.IdProducto
       OR d.IdUnidadMedida <> g.IdUnidadMedida OR d.IdUbicacion <> g.IdUbicacion
)
    THROW 50101, N'Hay grupos cuyo origen no coincide. La actualización se revierte.', 1;

INSERT dbo.Clasificaciones (Codigo, Nombre, RequiereAislamiento)
VALUES ('ALIMENTO', N'Alimentos', 0), ('CARNE', N'Carnes', 0),
       ('HIGIENE_PERSONAL', N'Higiene personal', 0), ('LIMPIEZA_HOGAR', N'Limpieza del hogar', 1);
INSERT dbo.TiposConservacion (Codigo, Nombre)
VALUES ('SECO', N'Seco'), ('REFRIGERADO', N'Refrigerado'), ('CONGELADO', N'Congelado');

;WITH Arbol AS (
    SELECT IdCategoria, IdCategoria AS Raiz FROM dbo.Categoria WHERE IdCategoriaSuperior IS NULL
    UNION ALL
    SELECT c.IdCategoria, a.Raiz FROM dbo.Categoria c JOIN Arbol a ON a.IdCategoria = c.IdCategoriaSuperior
)
SELECT IdCategoria, Raiz INTO #Arbol FROM Arbol OPTION (MAXRECURSION 0);

IF (SELECT COUNT(*) FROM #Arbol) <> (SELECT COUNT(*) FROM dbo.Categoria)
    THROW 50101, N'Hay categorías sin raíz. La actualización se revierte.', 1;

SELECT a.Raiz, MIN(p.Clasificacion) Clasificacion INTO #ClaseRaiz
FROM #Arbol a JOIN dbo.Producto p ON p.IdCategoria = a.IdCategoria
GROUP BY a.Raiz
HAVING COUNT(DISTINCT p.Clasificacion) = 1;

IF EXISTS (SELECT 1 FROM #Arbol a JOIN dbo.Producto p ON p.IdCategoria = a.IdCategoria
           LEFT JOIN #ClaseRaiz cr ON cr.Raiz = a.Raiz WHERE cr.Raiz IS NULL)
    THROW 50101, N'Hay categorías con clasificaciones incompatibles. La actualización se revierte.', 1;

SET IDENTITY_INSERT dbo.Categorias ON;
INSERT dbo.Categorias (IdCategoria, Nombre, Descripcion, IdCategoriaSuperior, IdClasificacion, Estado)
SELECT c.IdCategoria, c.Nombre, c.Descripcion, c.IdCategoriaSuperior, cl.IdClasificacion, c.Estado
FROM dbo.Categoria c JOIN #Arbol a ON a.IdCategoria = c.IdCategoria
LEFT JOIN #ClaseRaiz cr ON cr.Raiz = a.Raiz
JOIN dbo.Clasificaciones cl ON cl.Codigo = COALESCE(cr.Clasificacion, 'ALIMENTO');
SET IDENTITY_INSERT dbo.Categorias OFF;

SET IDENTITY_INSERT dbo.UnidadesMedida ON;
INSERT dbo.UnidadesMedida (IdUnidadMedida, Nombre, Simbolo, Descripcion, Dimension, FactorBase,
                          HabilitadaControlStock, DecimalesPermitidos, Estado)
SELECT m.IdUnidadMedida, m.Nombre, m.Simbolo, COALESCE(u.Descripcion, N''), m.Dimension, m.FactorBase,
       IIF(u.Estado = 1, 1, 0), IIF(u.Estado = 1, u.DecimalesPermitidos, NULL), m.Estado
FROM dbo.UnidadMedida m LEFT JOIN dbo.UnidadControlStock u ON u.IdUnidadMedida = m.IdUnidadMedida;
SET IDENTITY_INSERT dbo.UnidadesMedida OFF;

SET IDENTITY_INSERT dbo.Zonas ON;
INSERT dbo.Zonas (IdZona, Nombre, Descripcion, IdClasificacion, Estado)
SELECT z.IdZona, z.Nombre, z.Descripcion, cl.IdClasificacion, z.Estado
FROM dbo.Zona z JOIN dbo.Clasificaciones cl ON cl.Codigo = z.Clasificacion;
SET IDENTITY_INSERT dbo.Zonas OFF;

INSERT dbo.ZonasConservacion (IdZona, IdTipoConservacion, Estado)
SELECT z.IdZona, tc.IdTipoConservacion, MAX(CONVERT(INT, v.Permitida))
FROM dbo.Zona z
CROSS APPLY (VALUES ('SECO', z.PermiteSeco), ('REFRIGERADO', z.PermiteRefrigerado),
                    ('CONGELADO', z.PermiteCongelado)) v(Codigo, Permitida)
JOIN dbo.TiposConservacion tc ON tc.Codigo = v.Codigo
WHERE v.Permitida = 1 OR EXISTS (SELECT 1 FROM dbo.Ubicacion u WHERE u.IdZona=z.IdZona AND u.TipoConservacion=v.Codigo)
GROUP BY z.IdZona, tc.IdTipoConservacion;

SET IDENTITY_INSERT dbo.Ubicaciones ON;
INSERT dbo.Ubicaciones (IdUbicacion, Codigo, Nombre, Descripcion, IdZona, IdTipoConservacion, Estado)
SELECT u.IdUbicacion, u.Codigo, u.Nombre, u.Descripcion, u.IdZona, tc.IdTipoConservacion, u.Estado
FROM dbo.Ubicacion u JOIN dbo.TiposConservacion tc ON tc.Codigo = u.TipoConservacion;
SET IDENTITY_INSERT dbo.Ubicaciones OFF;

SET IDENTITY_INSERT dbo.Productos ON;
INSERT dbo.Productos (IdProducto, Codigo, Nombre, Descripcion, PresentacionFisica, IdCategoria,
                      IdTipoConservacion, ControlLote, ControlVencimiento, Estado)
SELECT p.IdProducto, p.Codigo, p.Nombre, p.Descripcion, p.PresentacionFisica, p.IdCategoria,
       tc.IdTipoConservacion, p.ControlLote, p.ControlVencimiento, p.Estado
FROM dbo.Producto p JOIN dbo.TiposConservacion tc ON tc.Codigo = p.ConservacionRequerida;
SET IDENTITY_INSERT dbo.Productos OFF;

INSERT dbo.Existencias (IdProducto, IdUnidadMedida, IdUbicacion, Estado)
SELECT e.IdProducto, u.IdUnidadMedida, e.IdUbicacion, IIF(e.Estado = 1 AND u.Estado = 1, 1, 0)
FROM dbo.Existencia e JOIN dbo.ProductoUnidadControlStock u ON u.IdProducto = e.IdProducto;

SET IDENTITY_INSERT dbo.Locales ON;
INSERT dbo.Locales (IdLocal, Nombre, Codigo)
SELECT IdLocal, Nombre, CONCAT('L-', IdLocal) FROM dbo.Local;
SET IDENTITY_INSERT dbo.Locales OFF;
INSERT dbo.Proveedores (Nombre) SELECT DISTINCT Proveedor FROM dbo.Entrada WHERE Proveedor IS NOT NULL;

SET IDENTITY_INSERT dbo.Entradas ON;
INSERT dbo.Entradas (IdEntrada, NumeroConfirmacion, FechaHora, Tipo, IdProveedor, IdLocalOrigen,
                     Conductor, Placa, Observaciones, IdUsuarioRegistro)
SELECT e.IdEntrada, e.NumeroConfirmacion, e.FechaHora, e.Tipo, p.IdProveedor, e.IdLocalOrigen,
       e.Conductor, e.Placa, e.Observaciones, e.IdUsuarioRegistro
FROM dbo.Entrada e LEFT JOIN dbo.Proveedores p ON p.Nombre = e.Proveedor;
SET IDENTITY_INSERT dbo.Entradas OFF;

SET IDENTITY_INSERT dbo.DetallesEntrada ON;
INSERT dbo.DetallesEntrada (IdDetalleEntrada, IdEntrada, Renglon, IdExistencia, CantidadEsperada,
                            CantidadRecibida, CantidadAceptada, ResultadoVerificacion)
SELECT d.IdDetalleEntrada, d.IdEntrada, d.Renglon, e.IdExistencia, d.CantidadEsperada,
       d.CantidadRecibida, d.CantidadAceptada, d.ResultadoVerificacion
FROM dbo.DetalleEntrada d JOIN dbo.Existencias e ON e.IdProducto=d.IdProducto
    AND e.IdUnidadMedida=d.IdUnidadMedida AND e.IdUbicacion=d.IdUbicacion;
SET IDENTITY_INSERT dbo.DetallesEntrada OFF;

SET IDENTITY_INSERT dbo.IncidenciasRecepcion ON;
INSERT dbo.IncidenciasRecepcion (IdIncidencia, IdDetalleEntrada, Tipo, CantidadAfectada,
                                 Observaciones, FechaHora, IdUsuarioRegistro)
SELECT IdIncidencia, IdDetalleEntrada, Tipo, CantidadAfectada, Observaciones, FechaHora, IdUsuarioRegistro
FROM dbo.IncidenciaRecepcion;
SET IDENTITY_INSERT dbo.IncidenciasRecepcion OFF;

SET IDENTITY_INSERT dbo.GruposExistencia ON;
INSERT dbo.GruposExistencia (IdGrupo, IdExistencia, IdDetalleEntrada, FechaRecepcion, Lote, OrigenLote,
    Vencimiento, EstadoVerificacionVencimiento, IdUsuarioVerificacion, FechaVerificacion,
    ObservacionVerificacion, CantidadRegistrada)
SELECT g.IdGrupo, d.IdExistencia, g.IdDetalleEntrada, g.FechaRecepcion, g.Lote, g.OrigenLote,
    g.Vencimiento, g.EstadoVerificacionVencimiento,
    IIF(g.EstadoVerificacionVencimiento = 'VERIFICADO', e.IdUsuarioRegistro, NULL),
    IIF(g.EstadoVerificacionVencimiento = 'VERIFICADO', g.FechaRecepcion, NULL),
    IIF(g.EstadoVerificacionVencimiento = 'VERIFICADO', N'Fecha comprobada al recibir según el registro de la semana 11.', NULL),
    g.CantidadRegistrada
FROM dbo.GrupoExistencia g JOIN dbo.DetallesEntrada d ON d.IdDetalleEntrada = g.IdDetalleEntrada
JOIN dbo.Entradas e ON e.IdEntrada = d.IdEntrada;
SET IDENTITY_INSERT dbo.GruposExistencia OFF;

SET IDENTITY_INSERT dbo.HistorialOperaciones ON;
INSERT dbo.HistorialOperaciones (IdHistorial, TipoOperacion, FechaHora, IdUsuario, Resumen, IdEntrada, IdIncidencia)
SELECT IdHistorial, TipoOperacion, FechaHora, IdUsuario, Resumen, IdEntrada, IdIncidencia
FROM dbo.HistorialOperacion;
SET IDENTITY_INSERT dbo.HistorialOperaciones OFF;

IF (SELECT COUNT(*) FROM dbo.DetalleEntrada) <> (SELECT COUNT(*) FROM dbo.DetallesEntrada)
 OR (SELECT COUNT(*) FROM dbo.Entrada) <> (SELECT COUNT(*) FROM dbo.Entradas)
 OR (SELECT COUNT(*) FROM dbo.GrupoExistencia) <> (SELECT COUNT(*) FROM dbo.GruposExistencia)
 OR (SELECT SUM(CantidadRegistrada) FROM dbo.GrupoExistencia) <> (SELECT SUM(CantidadRegistrada) FROM dbo.GruposExistencia)
 OR (SELECT COUNT(*) FROM dbo.HistorialOperacion) <> (SELECT COUNT(*) FROM dbo.HistorialOperaciones)
 OR (SELECT COUNT(*) FROM dbo.IncidenciaRecepcion) <> (SELECT COUNT(*) FROM dbo.IncidenciasRecepcion)
 OR (SELECT COUNT(*) FROM dbo.Usuario) <> (SELECT COUNT(*) FROM dbo.Usuarios)
    THROW 50101, N'La conciliación de la migración no coincide. Se conserva el esquema anterior.', 1;

-- Se retira el esquema sustituido después de comprobar que los datos pasaron completos.
DROP VIEW IF EXISTS dbo.vw_Existencia, dbo.vw_GrupoExistencia;
DROP TABLE dbo.HistorialOperacion, dbo.IncidenciaRecepcion, dbo.GrupoExistencia, dbo.DetalleEntrada,
    dbo.Entrada, dbo.Existencia, dbo.ProductoUnidadControlStock, dbo.Producto, dbo.Categoria,
    dbo.UnidadControlStock, dbo.UnidadMedida, dbo.Ubicacion, dbo.Zona, dbo.Local, dbo.Usuario;
