SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Sistema_VerificarSalud
AS
BEGIN
    SET NOCOUNT ON;

    IF OBJECT_ID(N'dbo.VersionEsquema',N'U') IS NULL
        THROW 50100, N'La base de datos no cuenta con la tabla VersionEsquema (esquema v13). Reinicie la aplicación para actualizar automáticamente.', 1;

    SELECT
        DB_NAME() AS BaseDatos,
        ISNULL((SELECT MAX(Version) FROM dbo.VersionEsquema),0) AS VersionEsquema,
        (SELECT COUNT(*) FROM dbo.Usuarios         WHERE Estado = 1)             AS UsuariosActivos,
        (SELECT COUNT(*) FROM dbo.Productos        WHERE Estado = 1)             AS ProductosActivos,
        (SELECT COUNT(*) FROM dbo.GruposExistencia WHERE CantidadRegistrada > 0) AS GruposConStock;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Usuario_ObtenerPorNombre
    @NombreUsuario NVARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdUsuario,
        NombreUsuario,
        NombreCompleto,
        Rol,
        ContrasenaHash,
        SalContrasena,
        Iteraciones,
        Estado
    FROM dbo.Usuarios
    WHERE NombreUsuario = LTRIM(RTRIM(@NombreUsuario));
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarCategorias
    @SoloActivas BIT          = 1,
    @Filtro      NVARCHAR(80) = N''
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FiltroLimpio NVARCHAR(80) = LTRIM(RTRIM(ISNULL(@Filtro, N'')));

    SELECT
        c.IdCategoria,
        c.Nombre,
        c.Descripcion,
        c.IdClasificacion,
        cl.Codigo               AS CodigoClasificacion,
        cl.Nombre               AS NombreClasificacion,
        cl.RequiereAislamiento,
        c.IdCategoriaSuperior,
        cp.Nombre               AS NombreCategoriaSuperior,
        c.Estado
    FROM dbo.Categorias c
    INNER JOIN dbo.Clasificaciones cl ON cl.IdClasificacion = c.IdClasificacion
    LEFT  JOIN dbo.Categorias cp      ON cp.IdCategoria     = c.IdCategoriaSuperior
    WHERE (@SoloActivas = 0 OR (c.Estado = 1 AND cl.Estado = 1))
      AND (
          @FiltroLimpio = N''
          OR c.Nombre LIKE N'%' + @FiltroLimpio + N'%'
          OR ISNULL(cp.Nombre, N'') LIKE N'%' + @FiltroLimpio + N'%'
          OR cl.Nombre LIKE N'%' + @FiltroLimpio + N'%'
      )
    ORDER BY
        CASE WHEN c.IdCategoriaSuperior IS NULL THEN 0 ELSE 1 END,
        c.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarTiposConservacion
    @SoloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdTipoConservacion,
        Codigo,
        Nombre,
        Estado
    FROM dbo.TiposConservacion
    WHERE (@SoloActivos = 0 OR Estado = 1)
    ORDER BY IdTipoConservacion;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarUnidadesStock
    @SoloActivas BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdUnidadMedida,
        Nombre,
        Simbolo,
        Descripcion,
        Dimension,
        FactorBase,
        HabilitadaControlStock,
        DecimalesPermitidos,
        Estado
    FROM dbo.UnidadesMedida
    WHERE HabilitadaControlStock = 1
      AND (@SoloActivas = 0 OR Estado = 1)
    ORDER BY IdUnidadMedida;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarUnidadesMedida
    @SoloActivas BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdUnidadMedida,
        Nombre,
        Simbolo,
        Descripcion,
        Dimension,
        FactorBase,
        HabilitadaControlStock,
        DecimalesPermitidos,
        Estado
    FROM dbo.UnidadesMedida
    WHERE (@SoloActivas = 0 OR Estado = 1)
    ORDER BY Dimension, IdUnidadMedida;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarUbicaciones
    @SoloActivas BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ub.IdUbicacion,
        ub.Codigo,
        ub.Nombre,
        ub.Descripcion,
        ub.IdZona,
        z.Nombre                AS NombreZona,
        z.IdClasificacion       AS IdClasificacionZona,
        cl.Codigo               AS CodigoClasificacionZona,
        cl.Nombre               AS NombreClasificacionZona,
        cl.RequiereAislamiento  AS RequiereAislamientoZona,
        ub.IdTipoConservacion,
        tc.Codigo               AS CodigoConservacion,
        tc.Nombre               AS NombreConservacion,
        ub.Estado
    FROM dbo.Ubicaciones ub
    INNER JOIN dbo.Zonas z              ON z.IdZona              = ub.IdZona
    INNER JOIN dbo.Clasificaciones cl   ON cl.IdClasificacion    = z.IdClasificacion
    INNER JOIN dbo.TiposConservacion tc ON tc.IdTipoConservacion = ub.IdTipoConservacion
    WHERE (@SoloActivas = 0 OR (ub.Estado = 1 AND z.Estado = 1 AND cl.Estado = 1 AND tc.Estado = 1))
    ORDER BY ub.Codigo;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarLocales
    @SoloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdLocal,
        Codigo,
        Nombre,
        Estado
    FROM dbo.Locales
    WHERE (@SoloActivos = 0 OR Estado = 1)
    ORDER BY IdLocal;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarProveedores
    @SoloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdProveedor,
        Nombre,
        Estado
    FROM dbo.Proveedores
    WHERE (@SoloActivos = 0 OR Estado = 1)
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Producto_Listar
    @Filtro      NVARCHAR(120) = N'',
    @SoloActivos BIT           = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FiltroLimpio NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@Filtro, N'')));

    SELECT
        p.IdProducto,
        p.Codigo,
        p.Nombre,
        p.Descripcion,
        p.PresentacionFisica,
        p.IdCategoria,
        c.Nombre                AS NombreCategoria,
        c.IdClasificacion,
        cl.Codigo               AS CodigoClasificacion,
        cl.Nombre               AS NombreClasificacion,
        cl.RequiereAislamiento,
        p.IdTipoConservacion,
        tc.Codigo               AS CodigoConservacion,
        tc.Nombre               AS NombreConservacion,
        p.ControlLote,
        p.ControlVencimiento,
        p.Estado
    FROM dbo.Productos p
    INNER JOIN dbo.Categorias c         ON c.IdCategoria         = p.IdCategoria
    INNER JOIN dbo.Clasificaciones cl   ON cl.IdClasificacion    = c.IdClasificacion
    INNER JOIN dbo.TiposConservacion tc ON tc.IdTipoConservacion = p.IdTipoConservacion
    WHERE (@SoloActivos = 0 OR p.Estado = 1)
      AND (
          @FiltroLimpio = N''
          OR p.Codigo LIKE N'%' + @FiltroLimpio + N'%'
          OR p.Nombre LIKE N'%' + @FiltroLimpio + N'%'
          OR c.Nombre LIKE N'%' + @FiltroLimpio + N'%'
      )
    ORDER BY p.Codigo;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Producto_RegistrarAtomico
    @IdUsuario             INT,
    @Codigo                NVARCHAR(30),
    @Nombre                NVARCHAR(120),
    @Descripcion           NVARCHAR(300),
    @PresentacionFisica    NVARCHAR(120),
    @IdCategoria           INT,
    @IdTipoConservacion    INT,
    @ControlLote           BIT,
    @ControlVencimiento    BIT,
    @IdUnidadMedidaInicial INT,
    @IdUbicacionInicial    INT,
    @IdProductoGenerado    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CodigoLimpio NVARCHAR(30)  = UPPER(LTRIM(RTRIM(ISNULL(@Codigo, N''))));
    DECLARE @NombreLimpio NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@Nombre, N'')));
    DECLARE @DescLimpia   NVARCHAR(300) = LTRIM(RTRIM(ISNULL(@Descripcion, N'')));
    DECLARE @PresLimpia   NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@PresentacionFisica, N'')));

    DECLARE @IdClasifProd  INT;
    DECLARE @AislaProd     BIT;
    DECLARE @IdTipoConsUbi INT;
    DECLARE @IdClasifZona  INT;
    DECLARE @AislaZona     BIT;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuarios
            WHERE IdUsuario = @IdUsuario AND Estado = 1 AND Rol = 'JEFE_ALMACEN'
        )
            THROW 50001, N'Solo un Jefe de Almacén activo puede registrar productos.', 1;

        IF @CodigoLimpio = N'' OR @NombreLimpio = N'' OR @DescLimpia = N'' OR @PresLimpia = N''
            THROW 50002, N'Complete el código, nombre, presentación física y descripción del producto.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK) WHERE UPPER(Codigo) = @CodigoLimpio)
            THROW 50003, N'El código ingresado ya se encuentra asignado a otro producto.', 1;

        SELECT
            @IdClasifProd = c.IdClasificacion,
            @AislaProd    = cl.RequiereAislamiento
        FROM dbo.Categorias c
        INNER JOIN dbo.Clasificaciones cl ON cl.IdClasificacion = c.IdClasificacion
        WHERE c.IdCategoria = @IdCategoria AND c.Estado = 1 AND cl.Estado = 1;

        IF @IdClasifProd IS NULL
            THROW 50004, N'Seleccione una categoría activa válida.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.TiposConservacion WHERE IdTipoConservacion = @IdTipoConservacion AND Estado = 1)
            THROW 50005, N'Seleccione una condición de conservación activa válida.', 1;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.UnidadesMedida
            WHERE IdUnidadMedida = @IdUnidadMedidaInicial AND Estado = 1 AND HabilitadaControlStock = 1
        )
            THROW 50006, N'Seleccione una unidad de control de stock activa.', 1;

        SELECT
            @IdTipoConsUbi = ub.IdTipoConservacion,
            @IdClasifZona  = z.IdClasificacion,
            @AislaZona     = cl.RequiereAislamiento
        FROM dbo.Ubicaciones ub
        INNER JOIN dbo.Zonas z              ON z.IdZona              = ub.IdZona
        INNER JOIN dbo.ZonasConservacion zc ON zc.IdZona             = ub.IdZona AND zc.IdTipoConservacion = ub.IdTipoConservacion
        INNER JOIN dbo.Clasificaciones cl   ON cl.IdClasificacion    = z.IdClasificacion
        WHERE ub.IdUbicacion = @IdUbicacionInicial
          AND ub.Estado = 1 AND z.Estado = 1 AND zc.Estado = 1 AND cl.Estado = 1;

        IF @IdTipoConsUbi IS NULL
            THROW 50007, N'Seleccione una ubicación física activa.', 1;

        IF @IdTipoConservacion <> @IdTipoConsUbi
            THROW 50008, N'La conservación requerida del producto no es compatible con la ubicación seleccionada.', 1;

        IF @AislaProd <> @AislaZona
            THROW 50009, N'Los productos de limpieza del hogar deben ubicarse separados de los alimentos y productos de higiene personal.', 1;

        IF @IdClasifProd <> @IdClasifZona
            THROW 50010, N'La ubicación seleccionada pertenece a una zona incompatible con la clasificación de la categoría.', 1;

        INSERT INTO dbo.Productos (
            Codigo, Nombre, Descripcion, PresentacionFisica,
            IdCategoria, IdTipoConservacion, ControlLote, ControlVencimiento, Estado
        )
        VALUES (
            @CodigoLimpio, @NombreLimpio, @DescLimpia, @PresLimpia,
            @IdCategoria, @IdTipoConservacion, @ControlLote, @ControlVencimiento, 1
        );

        SET @IdProductoGenerado = SCOPE_IDENTITY();

        INSERT INTO dbo.Existencias (IdProducto, IdUnidadMedida, IdUbicacion, Estado)
        VALUES (@IdProductoGenerado, @IdUnidadMedidaInicial, @IdUbicacionInicial, 1);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Existencia_ListarPorProducto
    @IdProducto  INT,
    @SoloActivas BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.IdExistencia,
        e.IdProducto,
        e.IdUnidadMedida,
        um.Nombre               AS NombreUnidad,
        um.Simbolo              AS UnidadControl,
        um.DecimalesPermitidos,
        e.IdUbicacion,
        ub.Codigo               AS CodigoUbicacion,
        ub.Nombre               AS NombreUbicacion,
        e.Estado
    FROM dbo.Existencias e
    INNER JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida = e.IdUnidadMedida
    INNER JOIN dbo.Ubicaciones ub    ON ub.IdUbicacion    = e.IdUbicacion
    WHERE e.IdProducto = @IdProducto
      AND (@SoloActivas = 0 OR (e.Estado = 1 AND um.Estado = 1 AND um.HabilitadaControlStock = 1 AND ub.Estado = 1))
    ORDER BY um.IdUnidadMedida, ub.Codigo;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Producto_ModificarAtomico
    @IdUsuario          INT,
    @IdProducto         INT,
    @Codigo             NVARCHAR(30),
    @Nombre             NVARCHAR(120),
    @Descripcion        NVARCHAR(300),
    @PresentacionFisica NVARCHAR(120),
    @IdCategoria        INT,
    @IdTipoConservacion INT,
    @ControlLote        BIT,
    @ControlVencimiento BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CodigoLimpio NVARCHAR(30)  = UPPER(LTRIM(RTRIM(ISNULL(@Codigo, N''))));
    DECLARE @NombreLimpio NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@Nombre, N'')));
    DECLARE @DescLimpia   NVARCHAR(300) = LTRIM(RTRIM(ISNULL(@Descripcion, N'')));
    DECLARE @PresLimpia   NVARCHAR(120) = LTRIM(RTRIM(ISNULL(@PresentacionFisica, N'')));

    DECLARE @EstadoActual   BIT;
    DECLARE @CtrlLoteActual BIT;
    DECLARE @CtrlVencActual BIT;
    DECLARE @IdClasifProd   INT;
    DECLARE @AislaProd      BIT;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuarios
            WHERE IdUsuario = @IdUsuario AND Estado = 1 AND Rol = 'JEFE_ALMACEN'
        )
            THROW 50001, N'Solo un Jefe de Almacén activo puede modificar productos.', 1;

        IF @CodigoLimpio = N'' OR @NombreLimpio = N'' OR @DescLimpia = N'' OR @PresLimpia = N''
            THROW 50002, N'Complete el código, nombre, presentación física y descripción del producto.', 1;

        SELECT
            @EstadoActual   = Estado,
            @CtrlLoteActual = ControlLote,
            @CtrlVencActual = ControlVencimiento
        FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK)
        WHERE IdProducto = @IdProducto;

        IF @EstadoActual IS NULL
            THROW 50060, N'El producto seleccionado no existe.', 1;

        IF @EstadoActual = 0
            THROW 50061, N'No se puede modificar un producto inactivo. Reactívelo primero si desea editarlo.', 1;

        IF EXISTS (
            SELECT 1 FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK)
            WHERE UPPER(Codigo) = @CodigoLimpio AND IdProducto <> @IdProducto
        )
            THROW 50003, N'El código ingresado ya se encuentra asignado a otro producto.', 1;

        SELECT
            @IdClasifProd = c.IdClasificacion,
            @AislaProd    = cl.RequiereAislamiento
        FROM dbo.Categorias c
        INNER JOIN dbo.Clasificaciones cl ON cl.IdClasificacion = c.IdClasificacion
        WHERE c.IdCategoria = @IdCategoria AND c.Estado = 1 AND cl.Estado = 1;

        IF @IdClasifProd IS NULL
            THROW 50004, N'Seleccione una categoría activa válida.', 1;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.TiposConservacion
            WHERE IdTipoConservacion = @IdTipoConservacion AND Estado = 1
        )
            THROW 50005, N'Seleccione una condición de conservación activa válida.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.Existencias e WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Ubicaciones ub ON ub.IdUbicacion = e.IdUbicacion
            WHERE e.IdProducto = @IdProducto
              AND e.Estado = 1
              AND ub.IdTipoConservacion <> @IdTipoConservacion
        )
            THROW 50062, N'No se puede cambiar la conservación porque el producto tiene ubicaciones activas asociadas con otra condición de conservación.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.Existencias e WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Ubicaciones ub      ON ub.IdUbicacion     = e.IdUbicacion
            INNER JOIN dbo.Zonas z             ON z.IdZona           = ub.IdZona
            INNER JOIN dbo.Clasificaciones clz ON clz.IdClasificacion = z.IdClasificacion
            WHERE e.IdProducto = @IdProducto
              AND e.Estado = 1
              AND (clz.RequiereAislamiento <> @AislaProd OR z.IdClasificacion <> @IdClasifProd)
        )
            THROW 50063, N'No se puede cambiar la categoría porque su clasificación o aislamiento es incompatible con las ubicaciones activas ya asociadas al producto.', 1;

        IF (@ControlLote <> @CtrlLoteActual OR @ControlVencimiento <> @CtrlVencActual)
           AND (
               EXISTS (
                   SELECT 1
                   FROM dbo.GruposExistencia g WITH (UPDLOCK, HOLDLOCK)
                   INNER JOIN dbo.Existencias e ON e.IdExistencia = g.IdExistencia
                   WHERE e.IdProducto = @IdProducto
               )
               OR EXISTS (
                   SELECT 1
                   FROM dbo.DetallesEntrada de WITH (UPDLOCK, HOLDLOCK)
                   INNER JOIN dbo.Existencias e ON e.IdExistencia = de.IdExistencia
                   WHERE e.IdProducto = @IdProducto
               )
               OR EXISTS (
                   SELECT 1
                   FROM dbo.OperacionesRevisables op WITH (UPDLOCK, HOLDLOCK)
                   INNER JOIN dbo.Existencias e ON e.IdExistencia = op.IdExistencia
                   WHERE e.IdProducto = @IdProducto
               )
           )
            THROW 50064, N'No se puede cambiar el control de lote ni de vencimiento porque el producto ya registra movimientos o grupos de inventario.', 1;

        UPDATE dbo.Productos
        SET Codigo             = @CodigoLimpio,
            Nombre             = @NombreLimpio,
            Descripcion        = @DescLimpia,
            PresentacionFisica = @PresLimpia,
            IdCategoria        = @IdCategoria,
            IdTipoConservacion = @IdTipoConservacion,
            ControlLote        = @ControlLote,
            ControlVencimiento = @ControlVencimiento
        WHERE IdProducto = @IdProducto;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Producto_CambiarEstado
    @IdUsuario   INT,
    @IdProducto  INT,
    @NuevoEstado BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EstadoActual       BIT;
    DECLARE @IdCategoria        INT;
    DECLARE @IdTipoConservacion INT;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuarios
            WHERE IdUsuario = @IdUsuario AND Estado = 1 AND Rol = 'JEFE_ALMACEN'
        )
            THROW 50001, N'Solo un Jefe de Almacén activo puede cambiar el estado de los productos.', 1;

        SELECT
            @EstadoActual       = Estado,
            @IdCategoria        = IdCategoria,
            @IdTipoConservacion = IdTipoConservacion
        FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK)
        WHERE IdProducto = @IdProducto;

        IF @EstadoActual IS NULL
            THROW 50060, N'El producto seleccionado no existe.', 1;

        IF @EstadoActual = @NuevoEstado
        BEGIN
            IF @NuevoEstado = 0
                THROW 50065, N'El producto seleccionado ya se encuentra inactivo.', 1;
            ELSE
                THROW 50066, N'El producto seleccionado ya se encuentra activo.', 1;
        END

        IF @NuevoEstado = 0
        BEGIN
            IF EXISTS (
                SELECT 1
                FROM dbo.GruposExistencia g WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Existencias e ON e.IdExistencia = g.IdExistencia
                WHERE e.IdProducto = @IdProducto
                  AND g.CantidadRegistrada > 0
            )
                THROW 50067, N'No se puede desactivar el producto mientras tenga stock registrado en el almacén.', 1;

            IF EXISTS (
                SELECT 1
                FROM dbo.OperacionesRevisables op WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Existencias e ON e.IdExistencia = op.IdExistencia
                WHERE e.IdProducto = @IdProducto
                  AND op.Estado = 'PENDIENTE'
            )
                THROW 50068, N'No se puede desactivar el producto porque tiene ajustes o pérdidas pendientes de revisión.', 1;
        END
        ELSE
        BEGIN
            IF NOT EXISTS (
                SELECT 1
                FROM dbo.Categorias c
                INNER JOIN dbo.Clasificaciones cl ON cl.IdClasificacion = c.IdClasificacion
                WHERE c.IdCategoria = @IdCategoria AND c.Estado = 1 AND cl.Estado = 1
            )
                THROW 50069, N'No se puede reactivar el producto porque su categoría o clasificación se encuentra inactiva.', 1;

            IF NOT EXISTS (
                SELECT 1
                FROM dbo.TiposConservacion
                WHERE IdTipoConservacion = @IdTipoConservacion AND Estado = 1
            )
                THROW 50070, N'No se puede reactivar el producto porque su condición de conservación se encuentra inactiva.', 1;
        END

        UPDATE dbo.Productos
        SET Estado = @NuevoEstado
        WHERE IdProducto = @IdProducto;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_ListarClasificaciones
    @SoloActivas BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdClasificacion,
        Codigo,
        Nombre,
        RequiereAislamiento,
        Estado
    FROM dbo.Clasificaciones
    WHERE (@SoloActivas = 0 OR Estado = 1)
    ORDER BY IdClasificacion;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Categoria_RegistrarAtomico
    @IdUsuario           INT,
    @Nombre              NVARCHAR(80),
    @Descripcion         NVARCHAR(250),
    @IdClasificacion     INT,
    @IdCategoriaSuperior INT = NULL,
    @IdCategoriaGenerada INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @NombreLimpio  NVARCHAR(80)  = LTRIM(RTRIM(ISNULL(@Nombre, N'')));
    DECLARE @DescLimpia    NVARCHAR(250) = LTRIM(RTRIM(ISNULL(@Descripcion, N'')));
    DECLARE @IdClasifPadre INT;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuarios
            WHERE IdUsuario = @IdUsuario AND Estado = 1 AND Rol = 'JEFE_ALMACEN'
        )
            THROW 50001, N'Solo un Jefe de Almacén activo puede registrar categorías.', 1;

        IF @NombreLimpio = N'' OR @DescLimpia = N''
            THROW 50071, N'Complete el nombre y la descripción de la categoría.', 1;

        IF EXISTS (
            SELECT 1 FROM dbo.Categorias WITH (UPDLOCK, HOLDLOCK)
            WHERE UPPER(Nombre) = UPPER(@NombreLimpio)
        )
            THROW 50072, N'Ya existe una categoría registrada con el mismo nombre.', 1;

        IF @IdCategoriaSuperior IS NOT NULL
        BEGIN
            SELECT @IdClasifPadre = c.IdClasificacion
            FROM dbo.Categorias c WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Clasificaciones cl ON cl.IdClasificacion = c.IdClasificacion
            WHERE c.IdCategoria = @IdCategoriaSuperior
              AND c.Estado = 1
              AND cl.Estado = 1;

            IF @IdClasifPadre IS NULL
                THROW 50074, N'Seleccione una categoría superior activa válida.', 1;

            IF @IdClasificacion <> @IdClasifPadre
                THROW 50075, N'La subcategoría debe heredar la misma clasificación que su categoría superior.', 1;
        END
        ELSE
        BEGIN
            IF NOT EXISTS (
                SELECT 1 FROM dbo.Clasificaciones
                WHERE IdClasificacion = @IdClasificacion AND Estado = 1
            )
                THROW 50073, N'Seleccione una clasificación activa válida.', 1;
        END

        INSERT INTO dbo.Categorias (Nombre, Descripcion, IdClasificacion, IdCategoriaSuperior, Estado)
        VALUES (@NombreLimpio, @DescLimpia, @IdClasificacion, @IdCategoriaSuperior, 1);

        SET @IdCategoriaGenerada = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Categoria_ModificarAtomico
    @IdUsuario           INT,
    @IdCategoria         INT,
    @Nombre              NVARCHAR(80),
    @Descripcion         NVARCHAR(250),
    @IdClasificacion     INT,
    @IdCategoriaSuperior INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @NombreLimpio   NVARCHAR(80)  = LTRIM(RTRIM(ISNULL(@Nombre, N'')));
    DECLARE @DescLimpia     NVARCHAR(250) = LTRIM(RTRIM(ISNULL(@Descripcion, N'')));
    DECLARE @EstadoActual   BIT;
    DECLARE @IdClasifActual INT;
    DECLARE @IdClasifPadre  INT;
    DECLARE @AislaFinal     BIT;
    DECLARE @ExisteCiclo    BIT           = 0;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuarios
            WHERE IdUsuario = @IdUsuario AND Estado = 1 AND Rol = 'JEFE_ALMACEN'
        )
            THROW 50001, N'Solo un Jefe de Almacén activo puede modificar categorías.', 1;

        IF @NombreLimpio = N'' OR @DescLimpia = N''
            THROW 50071, N'Complete el nombre y la descripción de la categoría.', 1;

        SELECT
            @EstadoActual   = Estado,
            @IdClasifActual = IdClasificacion
        FROM dbo.Categorias WITH (UPDLOCK, HOLDLOCK)
        WHERE IdCategoria = @IdCategoria;

        IF @EstadoActual IS NULL
            THROW 50076, N'La categoría seleccionada no existe.', 1;

        IF @EstadoActual = 0
            THROW 50077, N'No se puede modificar una categoría inactiva. Reactívela primero si desea editarla.', 1;

        IF EXISTS (
            SELECT 1 FROM dbo.Categorias WITH (UPDLOCK, HOLDLOCK)
            WHERE UPPER(Nombre) = UPPER(@NombreLimpio)
              AND IdCategoria <> @IdCategoria
        )
            THROW 50072, N'Ya existe otra categoría registrada con el mismo nombre.', 1;

        IF @IdCategoriaSuperior = @IdCategoria
            THROW 50078, N'Una categoría no puede ser su propia categoría superior.', 1;

        IF @IdCategoriaSuperior IS NOT NULL
        BEGIN
            SELECT
                @IdClasifPadre = c.IdClasificacion,
                @AislaFinal    = cl.RequiereAislamiento
            FROM dbo.Categorias c WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.Clasificaciones cl ON cl.IdClasificacion = c.IdClasificacion
            WHERE c.IdCategoria = @IdCategoriaSuperior
              AND c.Estado = 1
              AND cl.Estado = 1;

            IF @IdClasifPadre IS NULL
                THROW 50074, N'Seleccione una categoría superior activa válida.', 1;

            IF @IdClasificacion <> @IdClasifPadre
                THROW 50075, N'La subcategoría debe heredar la misma clasificación que su categoría superior.', 1;

            ;WITH Ancestros AS (
                SELECT IdCategoria, IdCategoriaSuperior
                FROM dbo.Categorias
                WHERE IdCategoria = @IdCategoriaSuperior
                UNION ALL
                SELECT c.IdCategoria, c.IdCategoriaSuperior
                FROM dbo.Categorias c
                INNER JOIN Ancestros a ON c.IdCategoria = a.IdCategoriaSuperior
            )
            SELECT @ExisteCiclo = 1
            FROM Ancestros
            WHERE IdCategoria = @IdCategoria
            OPTION (MAXRECURSION 100);

            IF @ExisteCiclo = 1
                THROW 50079, N'La categoría superior seleccionada generaría una referencia circular en la jerarquía.', 1;
        END
        ELSE
        BEGIN
            SELECT @AislaFinal = RequiereAislamiento
            FROM dbo.Clasificaciones
            WHERE IdClasificacion = @IdClasificacion AND Estado = 1;

            IF @AislaFinal IS NULL
                THROW 50073, N'Seleccione una clasificación activa válida.', 1;
        END

        IF @IdClasificacion <> @IdClasifActual
        BEGIN
            IF EXISTS (
                SELECT 1 FROM dbo.Categorias WITH (UPDLOCK, HOLDLOCK)
                WHERE IdCategoriaSuperior = @IdCategoria
            )
                THROW 50080, N'No se puede cambiar la clasificación de una categoría que tiene subcategorías asociadas.', 1;

            IF EXISTS (
                SELECT 1
                FROM dbo.Productos p WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Existencias e       ON e.IdProducto       = p.IdProducto
                INNER JOIN dbo.Ubicaciones ub      ON ub.IdUbicacion     = e.IdUbicacion
                INNER JOIN dbo.Zonas z             ON z.IdZona           = ub.IdZona
                INNER JOIN dbo.Clasificaciones clz ON clz.IdClasificacion = z.IdClasificacion
                WHERE p.IdCategoria = @IdCategoria
                  AND e.Estado = 1
                  AND (z.IdClasificacion <> @IdClasificacion OR clz.RequiereAislamiento <> @AislaFinal)
            )
                THROW 50081, N'No se puede cambiar la clasificación porque existen productos en esta categoría asociados a ubicaciones de otra zona.', 1;
        END

        UPDATE dbo.Categorias
        SET Nombre              = @NombreLimpio,
            Descripcion         = @DescLimpia,
            IdClasificacion     = @IdClasificacion,
            IdCategoriaSuperior = @IdCategoriaSuperior
        WHERE IdCategoria = @IdCategoria;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Categoria_CambiarEstado
    @IdUsuario   INT,
    @IdCategoria INT,
    @NuevoEstado BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EstadoActual        BIT;
    DECLARE @IdClasificacion     INT;
    DECLARE @IdCategoriaSuperior INT;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuarios
            WHERE IdUsuario = @IdUsuario AND Estado = 1 AND Rol = 'JEFE_ALMACEN'
        )
            THROW 50001, N'Solo un Jefe de Almacén activo puede cambiar el estado de las categorías.', 1;

        SELECT
            @EstadoActual        = Estado,
            @IdClasificacion     = IdClasificacion,
            @IdCategoriaSuperior = IdCategoriaSuperior
        FROM dbo.Categorias WITH (UPDLOCK, HOLDLOCK)
        WHERE IdCategoria = @IdCategoria;

        IF @EstadoActual IS NULL
            THROW 50076, N'La categoría seleccionada no existe.', 1;

        IF @EstadoActual = @NuevoEstado
        BEGIN
            IF @NuevoEstado = 0
                THROW 50082, N'La categoría seleccionada ya se encuentra inactiva.', 1;
            ELSE
                THROW 50083, N'La categoría seleccionada ya se encuentra activa.', 1;
        END

        IF @NuevoEstado = 0
        BEGIN
            IF EXISTS (
                SELECT 1 FROM dbo.Categorias WITH (UPDLOCK, HOLDLOCK)
                WHERE IdCategoriaSuperior = @IdCategoria AND Estado = 1
            )
                THROW 50084, N'No se puede desactivar la categoría porque tiene subcategorías activas asociadas.', 1;

            IF EXISTS (
                SELECT 1 FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK)
                WHERE IdCategoria = @IdCategoria AND Estado = 1
            )
                THROW 50085, N'No se puede desactivar la categoría porque tiene productos activos asociados.', 1;

            IF EXISTS (
                SELECT 1
                FROM dbo.Productos p WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Existencias e      ON e.IdProducto   = p.IdProducto
                INNER JOIN dbo.GruposExistencia g ON g.IdExistencia = e.IdExistencia
                WHERE p.IdCategoria = @IdCategoria AND g.CantidadRegistrada > 0
            )
            OR EXISTS (
                SELECT 1
                FROM dbo.Productos p WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Existencias e            ON e.IdProducto   = p.IdProducto
                INNER JOIN dbo.OperacionesRevisables op ON op.IdExistencia = e.IdExistencia
                WHERE p.IdCategoria = @IdCategoria AND op.Estado = 'PENDIENTE'
            )
                THROW 50086, N'No se puede desactivar la categoría mientras sus productos registren stock o revisiones pendientes.', 1;
        END
        ELSE
        BEGIN
            IF NOT EXISTS (
                SELECT 1 FROM dbo.Clasificaciones
                WHERE IdClasificacion = @IdClasificacion AND Estado = 1
            )
                THROW 50087, N'No se puede reactivar la categoría porque su clasificación se encuentra inactiva.', 1;

            IF @IdCategoriaSuperior IS NOT NULL
               AND NOT EXISTS (
                   SELECT 1 FROM dbo.Categorias WITH (UPDLOCK, HOLDLOCK)
                   WHERE IdCategoria = @IdCategoriaSuperior AND Estado = 1
               )
                THROW 50088, N'No se puede reactivar la subcategoría porque su categoría superior se encuentra inactiva.', 1;
        END

        UPDATE dbo.Categorias
        SET Estado = @NuevoEstado
        WHERE IdCategoria = @IdCategoria;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
