# El Ahorrador — Control de Inventario del Almacén Central

Aplicación de escritorio monopuesto desarrollada en **C# (.NET 10, Windows Forms)** y **SQL Server** para centralizar el control físico de existencias del Almacén Central de la empresa ficticia **El Ahorrador** (Arequipa, Perú), que abastece a seis locales minoristas.

---

## Alcance funcional

- **Gestión de catálogos normalizados:** administración completa de productos, categorías jerárquicas con herencia de clasificación, clasificaciones con control de aislamiento sanitario, tipos de conservación, zonas, ubicaciones, unidades de medida y asociaciones de existencias.
- **Recepción e incidencias:** registro atómico de entradas por compra a proveedor o devolución de local, separando cantidades esperada, recibida y aceptada, con registro de faltantes, no aceptados y observaciones.
- **Control de lotes y vencimientos:** generación automática de lote interno (`INT-YYYYMMDD-NN`) cuando el producto lo exige sin lote de fabricante, bloqueo automático para salidas ante vencimiento pendiente o expirado y verificación formal de vencimientos por el Jefe de Almacén.
- **Consulta de stock y equivalencias:** visualización paginada por producto, unidad de control de stock y ubicación, distinguiendo cantidad registrada vs. habilitada, detalle por grupo y cálculo de equivalencia informativa (masa/volumen) sin alterar saldos.
- **Salidas con rotación FEFO / FIFO:** selección priorizada de grupos habilitados y confirmación transaccional `SERIALIZABLE` con revalidación en servidor mediante CTE.
- **Ajustes, pérdidas y decisiones:** registro de operaciones revisables en estado `PENDIENTE` (sin alterar saldo hasta revisión), bloqueo único por grupo afectado y autorización o rechazo por el Jefe de Almacén con observación obligatoria.
- **Trazabilidad y administración de usuarios:** consulta filtrable del historial de operaciones (`HistorialOperaciones`) y administración de cuentas con roles (`JEFE_ALMACEN` y `AUXILIAR_ALMACEN`) y credenciales protegidas con `PBKDF2-HMAC-SHA256`.

> **Fuera de alcance:** inventario interno de los seis locales, compras comerciales, precios/valoración monetaria, punto de venta (POS), archivo digital de documentos externos, conteos físicos automatizados y rutas de transporte.

---

## Arquitectura de la solución

La solución se organiza en **cinco proyectos** desacoplados en `.NET 10`:

```text
ElAhorrador.Presentacion (WinForms)
   ├──► ElAhorrador.Negocio ──► ElAhorrador.Datos ──► SQL Server (SPs / TVPs)
   │       ├──► ElAhorrador.Seguridad ──► ElAhorrador.Entidades
   │       └──► ElAhorrador.Entidades
   ├──► ElAhorrador.Seguridad
   └──► ElAhorrador.Entidades
```

| Proyecto | Target | Responsabilidad principal |
|---|---|---|
| `ElAhorrador.Presentacion` | `net10.0-windows` | Ventana de acceso (`FrmLogin`), contenedor principal (`FrmPrincipal`), controles de usuario (`Uc*`, `Vista*`, `DialogoRegistro`), control de cambios sin guardar (`IVistaOperativa`) y utilidades UI (`UtilidadesUi`). No referencia a `Datos`. |
| `ElAhorrador.Negocio` | `net10.0` | Servicios de aplicación (`ServiciosAplicacion`, `ServicioAdministracion`, `ServicioCatalogos`, `ServicioInventario`, `ServicioRevisionInventario`, `ServicioUsuarios`, `ServicioSistema`), autorización por sesión y motor `SelectorRotacion` (FEFO/FIFO). |
| `ElAhorrador.Datos` | `net10.0` | Contratos de repositorio (`IRepositorio*`), repositorios ADO.NET (`Microsoft.Data.SqlClient 7.1.2`), conexión (`ConexionSql`), inicialización y migración automática de esquema (`InicializadorBaseDatosSql`) y traducción/bitácora de errores (`ManejadorErroresSql`). |
| `ElAhorrador.Entidades` | `net10.0` | Entidades de dominio, objetos de intercambio (comandos, filtros, registros de administración y resultados), enumeraciones y `ConversorEnumeraciones`. |
| `ElAhorrador.Seguridad` | `net10.0` | Gestión de `Sesion`, permisos por rol (`TienePermisoOperativo`, `TienePermisoJefe`) y criptografía `PBKDF2-HMAC-SHA256` (`CriptografiaContrasena`, sal de 32 bytes, ≥ 600 000 iteraciones). |

---

## Estructura del repositorio

```text
ElAhorrador/
├── db/
│   ├── 01_Esquema_Tablas.sql          # 21 tablas de negocio en plural con PK, FK, UNIQUE y CHECK
│   ├── 02_Indices_Vistas.sql          # 7 índices, función fn_GruposDespacho y 3 vistas de inventario
│   ├── 03a_SP_Sistema_Catalogos.sql   # SPs de salud, usuarios, catálogos, productos y categorías
│   ├── 03b_SP_Entradas_Stock.sql      # TVP TipoDetalleEntrada y SPs de entradas y consulta de stock
│   ├── 03c_SP_Salidas.sql             # TVPs de salida y confirmación atómica FEFO/FIFO por CTE
│   ├── 03d_SP_Revisiones.sql          # SPs de registro de ajustes y pérdidas en estado PENDIENTE
│   ├── 03e_SP_Administracion.sql      # Vista vw_HistorialDetalle y SPs de decisiones, vencimientos, historial, usuarios y catálogos
│   ├── 04_Datos_Semilla.sql           # Catálogos base, 6 locales, 3 usuarios y recepción inicial
│   ├── 05_Migrar_S11.sql              # Migración transaccional desde el esquema de Semana 11
│   ├── 06_Actualizar_S13.sql          # Actualización de esquema a versión 13, claves compuestas y 3 triggers
│   └── verificacion/                  # Pruebas de integración SQL (Integracion_S13.sql) y recorrido .NET (Recorrido.csproj)
└── src/ElAhorrador/
    ├── ElAhorrador.slnx               # Solución principal (ElAhorrador.Presentacion como proyecto de inicio)
    ├── ElAhorrador.Presentacion/      # FrmLogin, FrmPrincipal, Controles/, Infraestructura/
    ├── ElAhorrador.Negocio/           # Servicios/, Rotacion/, ServiciosAplicacion
    ├── ElAhorrador.Datos/             # Contratos/, Infraestructura/, Repositorios/, appsettings.json
    ├── ElAhorrador.Entidades/         # Dominio/, Intercambio/, Enumeraciones.cs
    └── ElAhorrador.Seguridad/         # Sesion.cs, CriptografiaContrasena.cs
```

---

## Base de datos

- **Motor:** SQL Server Express / LocalDB (`(localdb)\MSSQLLocalDB`), base de datos `ElAhorrador` (esquema versión **13** controlado en `dbo.VersionEsquema`).
- **Modelo físico:** 21 tablas de negocio en plural (`Clasificaciones`, `TiposConservacion`, `Categorias`, `UnidadesMedida`, `Zonas`, `ZonasConservacion`, `Ubicaciones`, `Productos`, `Existencias`, `Locales`, `Proveedores`, `Usuarios`, `Entradas`, `DetallesEntrada`, `IncidenciasRecepcion`, `OperacionesRevisables`, `GruposExistencia`, `Salidas`, `DetallesSalida`, `DetallesSalidaGrupo`, `HistorialOperaciones`) más la tabla técnica `VersionEsquema`.
- **Vistas, funciones, índices y triggers:** 4 vistas (`vw_ExistenciasActivas`, `vw_GruposExistencia`, `vw_Existencias`, `vw_HistorialDetalle`), función de tabla `fn_GruposDespacho`, 7 índices (2 únicos filtrados y 5 no agrupados orientados a FEFO/FIFO, bloqueo de revisiones e historial) y 3 triggers de coherencia entre grupos, aumentos autorizados y salidas (`trg_Grupos_ValidarAumento`, `trg_DetallesSalidaGrupo_ValidarExistencia`, `trg_DetallesSalida_ValidarExistencia`).
- **Integridad y concurrencia:** procedimientos almacenados con `SET XACT_ABORT ON`, aislamiento `SERIALIZABLE`, bloqueos `UPDLOCK, HOLDLOCK` ordenados por `IdGrupo`, parámetros de tipo tabla (TVP) e idempotencia mediante `UNIQUE (IdUsuarioRegistro, NumeroConfirmacion)`.
- **Inicialización automática:** `InicializadorBaseDatosSql` crea la base `ElAhorrador` si no existe, aplica migraciones desde esquemas anteriores (S11/S12) bajo bloqueo de aplicación (`sp_getapplock`) y carga `04_Datos_Semilla.sql` en instalaciones nuevas.

---

## Estado de funcionalidades

| Módulo / Caso de Uso | Estado | Componentes principales |
|---|---|---|
| `CU-10` / `CU-11` Iniciar y cerrar sesión | Terminado | `FrmLogin`, `FrmPrincipal`, `ServicioUsuarios`, `Sesion`, `CriptografiaContrasena` |
| `CU-01` Gestionar productos | Terminado | `UcProductos`, `ServicioCatalogos`, `usp_Producto_*` |
| `CU-02` Gestionar categorías | Terminado | `UcCategorias`, `ServicioCatalogos`, `usp_Categoria_*` |
| `CU-03` / `CU-08` Zonas, ubicaciones, unidades y existencias | Terminado | `UcCatalogos`, `VistaCatalogo`, `DialogoRegistro`, `ServicioAdministracion`, `usp_Zona_Guardar`, `usp_Ubicacion_Guardar`, `usp_Unidad_Guardar`, `usp_Existencia_Guardar` |
| `CU-04` Registrar entradas e incidencias | Terminado | `UcEntradas`, `ServicioInventario`, `usp_Entrada_RegistrarAtomica` |
| `CU-05` Consultar stock y equivalencias | Terminado | `UcStock`, `ServicioInventario`, `usp_Stock_Consultar*` |
| `CU-06` Registrar salidas (FEFO / FIFO) | Terminado | `UcSalidas`, `SelectorRotacion`, `usp_Salida_ConfirmarAtomica` |
| `CU-07` Registrar pérdidas | Terminado | `UcPerdidas`, `ServicioRevisionInventario`, `usp_Revision_RegistrarPerdidaAtomico` |
| `CU-13` Registrar ajustes | Terminado | `UcAjustes`, `ServicioRevisionInventario`, `usp_Revision_RegistrarAjusteAtomico` |
| `CU-14` / `CU-15` / `CU-16` Decisiones y verificación de vencimientos | Terminado | `UcAdministracion`, `VistaRevision`, `ServicioAdministracion`, `usp_Revision_ListarPendientes`, `usp_Revision_Decidir`, `usp_Revision_VerificarVencimiento` |
| `CU-09` Historial de operaciones | Terminado | `UcAdministracion`, `VistaHistorial`, `ServicioAdministracion`, `vw_HistorialDetalle`, `usp_Historial_Consultar` |
| `CU-12` Gestionar usuarios | Terminado | `UcAdministracion`, `VistaCuentas`, `DialogoRegistro`, `ServicioAdministracion`, `usp_Usuario_Listar`, `usp_Usuario_Guardar` |

---

## Requisitos y ejecución local

### Prerrequisitos
- Windows 10/11 (x64)
- [.NET 10 SDK](https://dotnet.microsoft.com/) (con soporte Windows Desktop)
- Visual Studio 2022 (17.13+) o Visual Studio 2026 Community con la carga de trabajo de desarrollo de escritorio .NET y soporte para soluciones `.slnx`
- SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`)

### Pasos de ejecución
1. Clonar el repositorio completo (conservando juntas las carpetas `db/` y `src/`):
   ```bash
   git clone [https://github.com/DavidPaccoAguero/El-Ahorrador-Inventario-Almacen-Central.git](https://github.com/DavidPaccoAguero/El-Ahorrador-Inventario-Almacen-Central.git)
   cd El-Ahorrador-Inventario-Almacen-Central
   ```
2. Abrir `src/ElAhorrador/ElAhorrador.slnx` en Visual Studio y ejecutar con **`F5`** (`ElAhorrador.Presentacion` ya figura como proyecto de inicio).
   - Al abrir `FrmLogin`, `InicializadorBaseDatosSql` verifica la instancia `(localdb)\MSSQLLocalDB` y crea o actualiza automáticamente la base `ElAhorrador` a la versión 13 con sus tablas, procedimientos, triggers y datos semilla.
   - Si se desea apuntar a otra instancia de SQL Server, basta con ajustar `CadenaConexion` en `src/ElAhorrador/ElAhorrador.Datos/appsettings.json`.

### Verificación e integración (`db/verificacion/`)
Para validar la entrega sin afectar la base operativa, la carpeta `db/verificacion/` incluye dos pruebas diseñadas para ejecutarse sobre una base temporal recién instalada con prefijo `QA_S13_`:
- **`Integracion_S13.sql`:** valida nueve escenarios (`INT-01` a `INT-09`) de recepción con faltantes e idempotencia, bloqueos de vencimiento, revisión de pérdidas y aumentos, rotación FEFO/FIFO con reversión ante fallos, prevención de ciclos en categorías y paginación de stock.
- **`Recorrido.csproj` (`Program.cs`):** ejecuta un recorrido extremo a extremo por `Datos`, `Negocio`, `Seguridad` y `Presentacion` (salud SQL, autenticación PBKDF2 y roles, equivalencias, catálogos administrables, historial filtrado, manejo seguro de errores de conexión y carga de las siete vistas WinForms).

### Cuentas de prueba (datos semilla)

| Usuario | Contraseña | Nombre | Rol |
|---|---|---|---|
| `d.pacco` | `Admin123*` | David Pacco | Jefe de Almacén |
| `e.buendia` | `Auxiliar123*` | Erick Buendia | Auxiliar de Almacén |
| `p.pachauri` | `Auxiliar123*` | Piero Pachauri | Auxiliar de Almacén |

*(En la base de datos estas contraseñas se almacenan exclusivamente como hashes `PBKDF2-HMAC-SHA256` en `db/04_Datos_Semilla.sql`).*

---

## Tecnologías

- **Lenguaje y plataforma:** C#, .NET 10, Windows Forms
- **Acceso a datos:** ADO.NET (`Microsoft.Data.SqlClient 7.1.2`)
- **Base de datos:** Microsoft SQL Server Express / LocalDB
- **Modelado y prototipado:** StarUML, Miro
- **Control de versiones:** Git y GitHub (commits semánticos y flujo `develop` / `main`)

---

## Equipo y créditos académicos

**Programa de Estudios:** Desarrollo de Sistemas de Información — Instituto del Sur (ISUR), Arequipa  
**Curso:** Experiencias Formativas en Situaciones Reales de Trabajo (EFSRT I) · Periodo 2026-II  
**Docente Guía:** Elvis Cáceres Villanueva

| Integrante | GitHub | Rol principal |
|---|---|---|
| David Ederson Pacco Agüero | [@DavidPaccoAguero](https://github.com/DavidPaccoAguero) | Coordinación, análisis y capa de negocio/seguridad |
| Erick Jesús Filomeno Buendia Flores | [@ErickJFBuendiaF](https://github.com/ErickJFBuendiaF) | Base de datos SQL Server y capa de datos ADO.NET |
| Piero Fabián Pachauri Amaro | [@PieroPachauri](https://github.com/PieroPachauri) | Capa de presentación WinForms, pruebas y documentación |