# El Ahorrador — Control de Inventario del Almacén Central

Aplicación de escritorio monopuesto desarrollada en **C# (.NET 10, Windows Forms)** y **SQL Server** para centralizar el control físico de existencias del Almacén Central de la empresa ficticia **El Ahorrador** (Arequipa, Perú), que abastece a seis locales minoristas.

---

## Alcance funcional

- **Gestión de catálogos normalizados:** productos, categorías jerárquicas con herencia de clasificación, clasificaciones con control de aislamiento sanitario, tipos de conservación, zonas, ubicaciones, unidades de medida y asociaciones de existencias.
- **Recepción e incidencias:** registro atómico de entradas por compra a proveedor o devolución de local, separando cantidades esperada, recibida y aceptada, con registro de faltantes, no aceptados y observaciones.
- **Control de lotes y vencimientos:** generación automática de lote interno (`INT-YYYYMMDD-NN`) cuando el producto lo exige sin lote de fabricante y bloqueo automático para salidas ante vencimiento pendiente o expirado.
- **Consulta de stock y equivalencias:** visualización paginada por producto, unidad de control de stock y ubicación, distinguiendo cantidad registrada vs. habilitada, detalle por grupo y cálculo de equivalencia informativa (masa/volumen) sin alterar saldos.
- **Salidas con rotación FEFO / FIFO:** selección priorizada de grupos habilitados y confirmación transaccional `SERIALIZABLE` con revalidación en servidor mediante CTE.
- **Ajustes, pérdidas y trazabilidad:** registro de operaciones revisables en estado `PENDIENTE` (sin alterar saldo hasta autorización del Jefe de Almacén), bloqueo único por grupo afectado y bitácora inmutable en `HistorialOperaciones`.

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
| `ElAhorrador.Presentacion` | `net10.0-windows` | Ventana de acceso (`FrmLogin`), contenedor principal (`FrmPrincipal`), controles de usuario (`Uc*`), control de cambios sin guardar (`IVistaOperativa`) y utilidades UI (`UtilidadesUi`). No referencia a `Datos`. |
| `ElAhorrador.Negocio` | `net10.0` | Servicios de aplicación (`ServiciosAplicacion`), autorización por sesión, reglas de inventario, motor `SelectorRotacion` (FEFO/FIFO) y verificación de salud (`ServicioSistema`). |
| `ElAhorrador.Datos` | `net10.0` | Contratos de repositorio (`IRepositorio*`), repositorios ADO.NET (`Microsoft.Data.SqlClient 7.1.2`), conexión (`ConexionSql`), auto-inicialización de scripts (`InicializadorBaseDatosSql`) y traducción de errores (`ManejadorErroresSql`). |
| `ElAhorrador.Entidades` | `net10.0` | Entidades de dominio, objetos de intercambio (comandos, filtros y resultados), enumeraciones y `ConversorEnumeraciones`. |
| `ElAhorrador.Seguridad` | `net10.0` | Gestión de `Sesion` y permisos por rol (`TienePermisoOperativo`, `TienePermisoJefe`) y criptografía `PBKDF2-HMAC-SHA256` (`CriptografiaContrasena`, sal de 32 bytes, ≥ 600 000 iteraciones). |

---

## Estructura del repositorio

```text
ElAhorrador/
├── db/
│   ├── 01_Esquema_Tablas.sql          # 21 tablas normalizadas en plural con PK, FK, UNIQUE y CHECK
│   ├── 02_Indices_Vistas.sql          # 9 índices (4 únicos filtrados, 5 de cobertura) y 2 vistas
│   ├── 03a_SP_Sistema_Catalogos.sql   # SPs de salud, usuarios, catálogos, productos y categorías
│   ├── 03b_SP_Entradas_Stock.sql      # TVP TipoDetalleEntrada y SPs de entradas y consulta de stock
│   ├── 03c_SP_Salidas.sql             # TVPs de salida y confirmación atómica FEFO/FIFO por CTE
│   ├── 03d_SP_Revisiones.sql          # SPs de registro de ajustes y pérdidas en estado PENDIENTE
│   └── 04_Datos_Semilla.sql           # Catálogos base, 6 locales, 3 usuarios y recepción inicial
└── src/ElAhorrador/
    ├── ElAhorrador.Presentacion/      # FrmLogin, FrmPrincipal, Controles/Uc*, Infraestructura/
    ├── ElAhorrador.Negocio/           # Servicios/, Rotacion/, ServiciosAplicacion
    ├── ElAhorrador.Datos/             # Contratos/, Infraestructura/, Repositorios/
    ├── ElAhorrador.Entidades/         # Dominio/, Intercambio/, Enumeraciones.cs
    └── ElAhorrador.Seguridad/         # Sesion.cs, CriptografiaContrasena.cs
```

---

## Base de datos

- **Motor:** SQL Server Express / LocalDB (`(localdb)\MSSQLLocalDB`), base de datos `ElAhorrador`.
- **Modelo físico:** 21 tablas en plural (`Clasificaciones`, `TiposConservacion`, `Categorias`, `UnidadesMedida`, `Zonas`, `ZonasConservacion`, `Ubicaciones`, `Productos`, `Existencias`, `Locales`, `Proveedores`, `Usuarios`, `Entradas`, `DetallesEntrada`, `IncidenciasRecepcion`, `OperacionesRevisables`, `GruposExistencia`, `Salidas`, `DetallesSalida`, `DetallesSalidaGrupo`, `HistorialOperaciones`).
- **Vistas e índices:** `vw_GruposExistencia`, `vw_Existencias` y 9 índices orientados a rotación FEFO, unicidad del hecho físico, bloqueo único por grupo pendiente y consultas de historial.
- **Integridad y concurrencia:** procedimientos almacenados con `SET XACT_ABORT ON`, aislamiento `SERIALIZABLE`, bloqueos `UPDLOCK, HOLDLOCK` en orden de `IdGrupo`, parámetros de tipo tabla (TVP) e idempotencia mediante `UNIQUE (IdUsuarioRegistro, NumeroConfirmacion)`.

---

## Estado de funcionalidades

| Módulo / Caso de Uso | Estado | Componentes principales |
|---|---|---|
| `CU-10` / `CU-11` Iniciar y cerrar sesión | Terminado | `FrmLogin`, `FrmPrincipal`, `ServicioUsuarios`, `Sesion`, `CriptografiaContrasena` |
| `CU-01` Gestionar productos | Terminado | `UcProductos`, `ServicioCatalogos`, `usp_Producto_*` |
| `CU-02` Gestionar categorías | Terminado | `UcCategorias`, `ServicioCatalogos`, `usp_Categoria_*` |
| `CU-04` Registrar entradas e incidencias | Terminado | `UcEntradas`, `ServicioInventario`, `usp_Entrada_RegistrarAtomica` |
| `CU-05` Consultar stock y equivalencias | Terminado | `UcStock`, `ServicioInventario`, `usp_Stock_Consultar*` |
| `CU-06` Registrar salidas (FEFO / FIFO) | Terminado | `UcSalidas`, `SelectorRotacion`, `usp_Salida_ConfirmarAtomica` |
| `CU-07` Registrar pérdidas | Terminado | `UcPerdidas`, `ServicioRevisionInventario`, `usp_Revision_RegistrarPerdidaAtomico` |
| `CU-13` Registrar ajustes | Terminado | `UcAjustes`, `ServicioRevisionInventario`, `usp_Revision_RegistrarAjusteAtomico` |
| `CU-03` / `CU-08` Zonas, ubicaciones y unidades | En desarrollo | Pestañas en `UcCatalogos` y SPs de lectura operativos |
| `CU-14` / `CU-15` / `CU-16` Decisiones y verificación de vencimientos | Programado (Semana 13) | `ServicioRevisionInventario`, `IRepositorioRevision` |
| `CU-09` / `CU-12` Historial de operaciones y CRUD de usuarios | Programado (Semana 13) | `ServicioHistorial`, `ServicioUsuarios` |

---

## Requisitos y ejecución local

### Prerrequisitos
- Windows 10/11 (x64)
- [.NET 10 SDK](https://dotnet.microsoft.com/) (con soporte Windows Desktop)
- Visual Studio 2026 Community (carga de desarrollo de escritorio .NET)
- SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`)

### Pasos de ejecución
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/DavidPaccoAguero/El-Ahorrador-Inventario-Almacen-Central.git](https://github.com/DavidPaccoAguero/El-Ahorrador-Inventario-Almacen-Central.git)
   cd El-Ahorrador-Inventario-Almacen-Central
   ```
2. Verificar que la instancia LocalDB esté iniciada:
   ```powershell
   sqllocaldb start MSSQLLocalDB
   ```
3. Abrir la solución en Visual Studio, establecer **`ElAhorrador.Presentacion`** como proyecto de inicio y compilar/ejecutar (`F5`).
   - Al abrir `FrmLogin`, `InicializadorBaseDatosSql` verifica la instancia local y ejecuta automáticamente los scripts de la carpeta `db/` en orden si la base de datos no existe o requiere actualización de esquema.

### Cuentas de prueba (datos semilla)

| Usuario | Nombre | Rol |
|---|---|---|
| `d.pacco` | David Pacco | Jefe de Almacén |
| `e.buendia` | Erick Buendia | Auxiliar de Almacén |
| `p.pachauri` | Piero Pachauri | Auxiliar de Almacén |

*(Las credenciales se almacenan exclusivamente como hashes `PBKDF2-HMAC-SHA256` en `db/04_Datos_Semilla.sql`).*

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
