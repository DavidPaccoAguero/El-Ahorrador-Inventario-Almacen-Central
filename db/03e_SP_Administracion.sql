CREATE OR ALTER PROCEDURE dbo.usp_Jefe_Comprobar @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario=@IdUsuario AND Rol='JEFE_ALMACEN' AND Estado=1)
        THROW 50110, N'Esta operación requiere una cuenta activa de Jefe de Almacén.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Revision_ListarPendientes @IdUsuario INT, @Vencimientos BIT
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
    IF @Vencimientos=1
        SELECT IdGrupo AS [Código], NombreProducto AS Producto, UnidadControl AS Unidad,
            CodigoUbicacion AS Ubicación, Lote, CantidadRegistrada AS Cantidad, FechaRecepcion AS [Recepción]
        FROM dbo.vw_GruposExistencia
        WHERE EstadoVerificacionVencimiento='PENDIENTE' AND CantidadRegistrada>0
        ORDER BY FechaRecepcion, IdGrupo;
    ELSE
        SELECT o.IdOperacion AS [Código], o.TipoOperacion AS Tipo, o.DireccionAjuste AS [Dirección],
            p.Nombre AS Producto, o.IdGrupoAfectado AS Grupo, o.Cantidad, um.Simbolo AS Unidad,
            u.NombreCompleto AS Solicitante, o.ReferenciaOrigen AS Referencia, o.RenglonOrigen AS [Renglón],
            o.TipoPerdida AS [Tipo de pérdida], o.Motivo, o.FechaRegistro AS [Registro]
        FROM dbo.OperacionesRevisables o
        JOIN dbo.Existencias e ON e.IdExistencia=o.IdExistencia
        JOIN dbo.Productos p ON p.IdProducto=e.IdProducto
        JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida=e.IdUnidadMedida
        JOIN dbo.Usuarios u ON u.IdUsuario=o.IdUsuarioRegistro
        WHERE o.Estado='PENDIENTE'
        ORDER BY o.FechaRegistro, o.IdOperacion;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Revision_Decidir
    @IdUsuario INT, @IdOperacion INT, @Autoriza BIT, @Observacion NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
        IF NULLIF(TRIM(@Observacion),N'') IS NULL
            THROW 50111, N'Indique el motivo de la decisión.', 1;

        DECLARE @Ahora DATETIME=GETDATE(), @Estado VARCHAR(12)=IIF(@Autoriza=1,'AUTORIZADO','RECHAZADO');
        DECLARE @Existencia INT, @Grupo INT, @Cantidad DECIMAL(18,3), @EstadoActual VARCHAR(12);
        SELECT @Existencia=IdExistencia, @Grupo=IdGrupoAfectado, @Cantidad=Cantidad, @EstadoActual=Estado
        FROM dbo.OperacionesRevisables WITH (UPDLOCK,HOLDLOCK) WHERE IdOperacion=@IdOperacion;
        IF @EstadoActual IS NULL OR @EstadoActual<>@Estado AND @EstadoActual<>'PENDIENTE'
            THROW 50112, N'La solicitud no existe o ya tiene otra decisión.', 1;
        IF @EstadoActual=@Estado
        BEGIN
            COMMIT;
            RETURN;
        END;

        IF @Autoriza=1 AND @Grupo IS NOT NULL
        BEGIN
            UPDATE dbo.GruposExistencia SET CantidadRegistrada=CantidadRegistrada-@Cantidad
            WHERE IdGrupo=@Grupo AND IdExistencia=@Existencia AND CantidadRegistrada>=@Cantidad;
            IF @@ROWCOUNT=0 THROW 50113, N'El grupo ya no tiene saldo suficiente. La solicitud sigue pendiente.', 1;
        END;

        IF @Autoriza=1 AND @Grupo IS NULL AND NOT EXISTS (
                SELECT 1 FROM dbo.vw_ExistenciasActivas WHERE IdExistencia=@Existencia)
            THROW 50113, N'La existencia no está habilitada. La solicitud sigue pendiente.', 1;

        UPDATE dbo.OperacionesRevisables
        SET Estado=@Estado, IdUsuarioDecision=@IdUsuario, FechaDecision=@Ahora, ObservacionDecision=TRIM(@Observacion)
        WHERE IdOperacion=@IdOperacion;

        IF @Autoriza=1 AND @Grupo IS NULL
            INSERT dbo.GruposExistencia (IdExistencia,IdOperacionAumento,FechaRecepcion,Lote,OrigenLote,
                Vencimiento,EstadoVerificacionVencimiento,IdUsuarioVerificacion,FechaVerificacion,CantidadRegistrada)
            SELECT IdExistencia,IdOperacion,@Ahora,LoteNuevoGrupo,OrigenLoteNuevoGrupo,
                VencimientoNuevoGrupo,CASE WHEN VencimientoPendiente=1 THEN 'PENDIENTE'
                    WHEN VencimientoNuevoGrupo IS NOT NULL THEN 'VERIFICADO' ELSE 'NO_REQUERIDO' END,
                IIF(VencimientoNuevoGrupo IS NULL,NULL,@IdUsuario),
                IIF(VencimientoNuevoGrupo IS NULL,NULL,@Ahora),Cantidad
            FROM dbo.OperacionesRevisables WHERE IdOperacion=@IdOperacion;

        INSERT dbo.HistorialOperaciones (TipoOperacion,IdUsuario,FechaHora,Resumen,IdOperacion)
        VALUES ('DECISION',@IdUsuario,@Ahora,CONCAT(N'Solicitud ',@IdOperacion,N' ',@Estado,N'. ',TRIM(@Observacion)),@IdOperacion);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Revision_VerificarVencimiento
    @IdUsuario INT, @IdGrupo INT, @Vencimiento DATE, @Observacion NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
        IF @Vencimiento IS NULL OR NULLIF(TRIM(@Observacion),N'') IS NULL
            THROW 50111, N'Ingrese la fecha comprobada y una observación.', 1;

        DECLARE @Ahora DATETIME=GETDATE();
        UPDATE dbo.GruposExistencia
        SET Vencimiento=@Vencimiento, EstadoVerificacionVencimiento='VERIFICADO',
            IdUsuarioVerificacion=@IdUsuario,FechaVerificacion=@Ahora,ObservacionVerificacion=TRIM(@Observacion)
        WHERE IdGrupo=@IdGrupo AND EstadoVerificacionVencimiento='PENDIENTE' AND CantidadRegistrada>0;
        IF @@ROWCOUNT=0
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.GruposExistencia WHERE IdGrupo=@IdGrupo
                AND EstadoVerificacionVencimiento='VERIFICADO' AND Vencimiento=@Vencimiento)
                THROW 50114, N'El grupo no tiene un vencimiento pendiente.', 1;
            COMMIT;
            RETURN;
        END;

        INSERT dbo.HistorialOperaciones (TipoOperacion,IdUsuario,FechaHora,Resumen,IdGrupoVerificado)
        VALUES ('VERIFICACION_VENCIMIENTO',@IdUsuario,@Ahora,
            CONCAT(N'Grupo ',@IdGrupo,N' verificado para ',CONVERT(CHAR(10),@Vencimiento,23),N'. ',TRIM(@Observacion)),@IdGrupo);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Usuario_Listar @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
    SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, Estado
    FROM dbo.Usuarios ORDER BY NombreUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Usuario_Guardar
    @IdUsuario INT, @IdCuenta INT, @Usuario NVARCHAR(40), @Nombre NVARCHAR(120), @Rol VARCHAR(20),
    @Activo BIT, @Hash VARBINARY(32)=NULL, @Sal VARBINARY(32)=NULL, @Iteraciones INT=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
        IF NULLIF(TRIM(@Usuario),N'') IS NULL OR NULLIF(TRIM(@Nombre),N'') IS NULL
            THROW 50115, N'Ingrese el usuario y el nombre completo.', 1;
        IF @IdCuenta=@IdUsuario AND (@Activo=0 OR @Rol<>'JEFE_ALMACEN')
            THROW 50115, N'La cuenta que inició esta sesión debe permanecer activa como Jefe.', 1;

        IF @IdCuenta=0
        BEGIN
            IF @Hash IS NULL THROW 50115, N'Ingrese la contraseña de la cuenta nueva.', 1;
            INSERT dbo.Usuarios (NombreUsuario,NombreCompleto,Rol,Estado,ContrasenaHash,SalContrasena,Iteraciones)
            VALUES (TRIM(@Usuario),TRIM(@Nombre),@Rol,@Activo,@Hash,@Sal,@Iteraciones);
        END
        ELSE
        BEGIN
            UPDATE dbo.Usuarios SET NombreUsuario=TRIM(@Usuario),NombreCompleto=TRIM(@Nombre),Rol=@Rol,Estado=@Activo,
                ContrasenaHash=COALESCE(@Hash,ContrasenaHash),SalContrasena=COALESCE(@Sal,SalContrasena),
                Iteraciones=COALESCE(@Iteraciones,Iteraciones)
            WHERE IdUsuario=@IdCuenta;
            IF @@ROWCOUNT=0 THROW 50115, N'La cuenta ya no está disponible.', 1;
        END;
        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WITH (UPDLOCK,HOLDLOCK) WHERE Rol='JEFE_ALMACEN' AND Estado=1)
            THROW 50115, N'Debe permanecer al menos un Jefe de Almacén activo.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER VIEW dbo.vw_HistorialDetalle
AS
SELECT h.IdHistorial, h.TipoOperacion, h.FechaHora, h.IdUsuario, h.Resumen, x.IdExistencia,
       x.Cantidad, x.Origen, x.Decision, x.IdLocalDestino
FROM dbo.HistorialOperaciones h
OUTER APPLY (
    SELECT d.IdExistencia,d.CantidadAceptada AS Cantidad,
        COALESCE(pr.Nombre,l.Nombre) AS Origen, CAST(NULL AS VARCHAR(12)) AS Decision, CAST(NULL AS INT) AS IdLocalDestino
    FROM dbo.Entradas ee
    JOIN dbo.DetallesEntrada d ON d.IdEntrada=ee.IdEntrada
    LEFT JOIN dbo.Proveedores pr ON pr.IdProveedor=ee.IdProveedor
    LEFT JOIN dbo.Locales l ON l.IdLocal=ee.IdLocalOrigen
    WHERE ee.IdEntrada=h.IdEntrada
    UNION ALL
    SELECT d.IdExistencia,i.CantidadAfectada,COALESCE(pr.Nombre,l.Nombre),NULL,NULL
    FROM dbo.IncidenciasRecepcion i JOIN dbo.DetallesEntrada d ON d.IdDetalleEntrada=i.IdDetalleEntrada
    JOIN dbo.Entradas e ON e.IdEntrada=d.IdEntrada
    LEFT JOIN dbo.Proveedores pr ON pr.IdProveedor=e.IdProveedor
    LEFT JOIN dbo.Locales l ON l.IdLocal=e.IdLocalOrigen
    WHERE i.IdIncidencia=h.IdIncidencia
    UNION ALL
    SELECT d.IdExistencia,d.CantidadEntregada,l.Nombre,NULL,s.IdLocalDestino
    FROM dbo.DetallesSalida d JOIN dbo.Salidas s ON s.IdSalida=d.IdSalida
    JOIN dbo.Locales l ON l.IdLocal=s.IdLocalDestino WHERE d.IdSalida=h.IdSalida
    UNION ALL
    SELECT o.IdExistencia,o.Cantidad,o.ReferenciaOrigen,IIF(h.TipoOperacion='DECISION',o.Estado,'PENDIENTE'),NULL
    FROM dbo.OperacionesRevisables o WHERE o.IdOperacion=h.IdOperacion
    UNION ALL
    SELECT g.IdExistencia,NULL,CONCAT(N'Grupo ',g.IdGrupo),NULL,NULL
    FROM dbo.GruposExistencia g WHERE g.IdGrupo=h.IdGrupoVerificado
) x;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Historial_Consultar
    @IdUsuario INT, @Desde DATE, @Hasta DATE, @Tipo VARCHAR(30)=NULL,
    @Producto NVARCHAR(120)=NULL, @Autor NVARCHAR(120)=NULL, @Local NVARCHAR(60)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
    IF @Desde>@Hasta THROW 50116, N'La fecha inicial debe ser anterior o igual a la final.', 1;
    SELECT h.IdHistorial AS Evento,h.FechaHora AS Fecha,h.TipoOperacion AS Tipo,
        u.NombreCompleto AS Autor,p.Nombre AS Producto,h.Cantidad,um.Simbolo AS Unidad,
        h.Origen AS [Origen o destino],h.Decision AS [Decisión],h.Resumen
    FROM dbo.vw_HistorialDetalle h
    JOIN dbo.Usuarios u ON u.IdUsuario=h.IdUsuario
    LEFT JOIN dbo.Existencias e ON e.IdExistencia=h.IdExistencia
    LEFT JOIN dbo.Productos p ON p.IdProducto=e.IdProducto
    LEFT JOIN dbo.UnidadesMedida um ON um.IdUnidadMedida=e.IdUnidadMedida
    LEFT JOIN dbo.Locales l ON l.IdLocal=h.IdLocalDestino
    WHERE h.FechaHora>=@Desde AND h.FechaHora<DATEADD(DAY,1,CONVERT(DATETIME,@Hasta))
        AND (@Tipo IS NULL OR h.TipoOperacion=@Tipo)
        AND (@Producto IS NULL OR p.Nombre LIKE N'%'+@Producto+N'%' OR p.Codigo=@Producto)
        AND (@Autor IS NULL OR u.NombreCompleto LIKE N'%'+@Autor+N'%' OR u.NombreUsuario=@Autor)
        AND (@Local IS NULL OR l.Nombre LIKE N'%'+@Local+N'%' OR l.Codigo=@Local)
    ORDER BY h.FechaHora DESC,h.IdHistorial DESC,p.Nombre;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Catalogo_AdministrarListar @IdUsuario INT, @Catalogo VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
    IF @Catalogo='ZONAS'
        SELECT z.IdZona,z.Nombre,z.Descripcion,z.IdClasificacion,c.Nombre AS [Clasificación],z.Estado,
            CONVERT(BIT,MAX(IIF(tc.Codigo='SECO' AND zc.Estado=1,1,0))) AS Seco,
            CONVERT(BIT,MAX(IIF(tc.Codigo='REFRIGERADO' AND zc.Estado=1,1,0))) AS Refrigerado,
            CONVERT(BIT,MAX(IIF(tc.Codigo='CONGELADO' AND zc.Estado=1,1,0))) AS Congelado
        FROM dbo.Zonas z JOIN dbo.Clasificaciones c ON c.IdClasificacion=z.IdClasificacion
        LEFT JOIN dbo.ZonasConservacion zc ON zc.IdZona=z.IdZona
        LEFT JOIN dbo.TiposConservacion tc ON tc.IdTipoConservacion=zc.IdTipoConservacion
        GROUP BY z.IdZona,z.Nombre,z.Descripcion,z.IdClasificacion,c.Nombre,z.Estado ORDER BY z.Nombre;
    ELSE IF @Catalogo='UBICACIONES'
        SELECT u.IdUbicacion,u.Codigo,u.Nombre,u.Descripcion,u.IdZona,z.Nombre AS Zona,
            u.IdTipoConservacion,t.Nombre AS [Conservación],u.Estado
        FROM dbo.Ubicaciones u JOIN dbo.Zonas z ON z.IdZona=u.IdZona
        JOIN dbo.TiposConservacion t ON t.IdTipoConservacion=u.IdTipoConservacion ORDER BY u.Codigo;
    ELSE IF @Catalogo='UNIDADES'
        SELECT IdUnidadMedida,Nombre,Simbolo,Descripcion,Dimension,FactorBase,
            HabilitadaControlStock,Estado FROM dbo.UnidadesMedida ORDER BY Nombre;
    ELSE IF @Catalogo='EXISTENCIAS'
        SELECT e.IdExistencia,e.IdProducto,p.Nombre AS Producto,e.IdUnidadMedida,m.Simbolo AS Unidad,
            e.IdUbicacion,u.Codigo AS [Ubicación],e.Estado
        FROM dbo.Existencias e JOIN dbo.Productos p ON p.IdProducto=e.IdProducto
        JOIN dbo.UnidadesMedida m ON m.IdUnidadMedida=e.IdUnidadMedida
        JOIN dbo.Ubicaciones u ON u.IdUbicacion=e.IdUbicacion ORDER BY p.Nombre,m.Simbolo,u.Codigo;
    ELSE IF @Catalogo='CLASIFICACIONES'
        SELECT IdClasificacion,Nombre FROM dbo.Clasificaciones WHERE Estado=1 ORDER BY Nombre;
    ELSE IF @Catalogo='CONSERVACION'
        SELECT IdTipoConservacion,Nombre FROM dbo.TiposConservacion WHERE Estado=1 ORDER BY Nombre;
    ELSE IF @Catalogo='PRODUCTOS'
        SELECT IdProducto,CONCAT(Codigo,N' · ',Nombre) AS Nombre FROM dbo.Productos ORDER BY Codigo;
    ELSE
        THROW 50117, N'El catálogo seleccionado no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Zona_Guardar @IdUsuario INT, @Id INT, @Nombre NVARCHAR(80),
    @Descripcion NVARCHAR(250), @Clase INT, @Activo BIT, @Seco BIT, @Refrigerado BIT, @Congelado BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
        IF NULLIF(TRIM(@Nombre),N'') IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.Clasificaciones WHERE IdClasificacion=@Clase AND Estado=1)
            OR (@Activo=1 AND @Seco=0 AND @Refrigerado=0 AND @Congelado=0)
            THROW 50118, N'Ingrese el nombre, la clasificación y al menos una conservación para una zona activa.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Ubicaciones u JOIN dbo.Zonas z ON z.IdZona=u.IdZona
            JOIN dbo.TiposConservacion tc ON tc.IdTipoConservacion=u.IdTipoConservacion
            WHERE u.IdZona=@Id AND u.Estado=1 AND (@Activo=0 OR z.IdClasificacion<>@Clase
                OR (tc.Codigo='SECO' AND @Seco=0) OR (tc.Codigo='REFRIGERADO' AND @Refrigerado=0)
                OR (tc.Codigo='CONGELADO' AND @Congelado=0)))
            THROW 50118, N'Hay ubicaciones activas que dependen de esta zona y su configuración.', 1;

        IF @Id=0
        BEGIN
            INSERT dbo.Zonas (Nombre,Descripcion,IdClasificacion,Estado) VALUES (TRIM(@Nombre),@Descripcion,@Clase,@Activo);
            SET @Id=SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            UPDATE dbo.Zonas SET Nombre=TRIM(@Nombre),Descripcion=@Descripcion,IdClasificacion=@Clase,Estado=@Activo
            WHERE IdZona=@Id;
            IF @@ROWCOUNT=0 THROW 50118, N'La zona ya no está disponible.', 1;
        END;

        UPDATE zc SET Estado=v.Estado FROM dbo.ZonasConservacion zc
        JOIN dbo.TiposConservacion t ON t.IdTipoConservacion=zc.IdTipoConservacion
        JOIN (VALUES ('SECO',@Seco),('REFRIGERADO',@Refrigerado),('CONGELADO',@Congelado)) v(Codigo,Estado)
            ON v.Codigo=t.Codigo WHERE zc.IdZona=@Id;
        INSERT dbo.ZonasConservacion (IdZona,IdTipoConservacion,Estado)
        SELECT @Id,t.IdTipoConservacion,1 FROM dbo.TiposConservacion t
        JOIN (VALUES ('SECO',@Seco),('REFRIGERADO',@Refrigerado),('CONGELADO',@Congelado)) v(Codigo,Estado)
            ON v.Codigo=t.Codigo WHERE v.Estado=1
            AND NOT EXISTS (SELECT 1 FROM dbo.ZonasConservacion zc WHERE zc.IdZona=@Id AND zc.IdTipoConservacion=t.IdTipoConservacion);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Ubicacion_Guardar @IdUsuario INT, @Id INT, @Codigo NVARCHAR(30),
    @Nombre NVARCHAR(80), @Descripcion NVARCHAR(250), @Zona INT, @Conservacion INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
        IF NULLIF(TRIM(@Codigo),N'') IS NULL OR NULLIF(TRIM(@Nombre),N'') IS NULL
            THROW 50119, N'Ingrese el código y nombre de la ubicación.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.ZonasConservacion zc JOIN dbo.Zonas z ON z.IdZona=zc.IdZona
            JOIN dbo.TiposConservacion t ON t.IdTipoConservacion=zc.IdTipoConservacion
            WHERE zc.IdZona=@Zona AND zc.IdTipoConservacion=@Conservacion
                AND (@Activo=0 OR (zc.Estado=1 AND z.Estado=1 AND t.Estado=1)))
            THROW 50119, N'La zona no admite la conservación seleccionada.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Existencias e JOIN dbo.Ubicaciones u ON u.IdUbicacion=e.IdUbicacion
            WHERE u.IdUbicacion=@Id AND ((@Activo=0 AND e.Estado=1) OR u.IdZona<>@Zona OR u.IdTipoConservacion<>@Conservacion))
            THROW 50119, N'La ubicación tiene existencias asociadas. Retire las asociaciones activas antes de desactivarla.', 1;
        IF @Id=0
            INSERT dbo.Ubicaciones (Codigo,Nombre,Descripcion,IdZona,IdTipoConservacion,Estado)
            VALUES (TRIM(@Codigo),TRIM(@Nombre),@Descripcion,@Zona,@Conservacion,@Activo);
        ELSE
        BEGIN
            UPDATE dbo.Ubicaciones SET Codigo=TRIM(@Codigo),Nombre=TRIM(@Nombre),Descripcion=@Descripcion,
                IdZona=@Zona,IdTipoConservacion=@Conservacion,Estado=@Activo WHERE IdUbicacion=@Id;
            IF @@ROWCOUNT=0 THROW 50119, N'La ubicación ya no está disponible.', 1;
        END;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Unidad_Guardar @IdUsuario INT, @Id INT, @Nombre NVARCHAR(60),
    @Simbolo NVARCHAR(15), @Descripcion NVARCHAR(250), @Dimension VARCHAR(15), @Factor DECIMAL(18,9)=NULL,
    @Stock BIT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
        IF NULLIF(TRIM(@Nombre),N'') IS NULL OR NULLIF(TRIM(@Simbolo),N'') IS NULL
            THROW 50120, N'Ingrese el nombre y símbolo de la unidad.', 1;
        IF (@Dimension IN ('MASA','VOLUMEN') AND ISNULL(@Factor,0)<=0)
            OR (@Dimension IN ('UNIDAD','PRESENTACION') AND @Factor IS NOT NULL)
            THROW 50120, N'Use un factor positivo solo para masa o volumen.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Existencias e JOIN dbo.UnidadesMedida u ON u.IdUnidadMedida=e.IdUnidadMedida
            WHERE u.IdUnidadMedida=@Id AND (u.Dimension<>@Dimension OR ISNULL(u.FactorBase,0)<>ISNULL(@Factor,0)
                OR (e.Estado=1 AND (@Stock=0 OR @Activo=0))))
            THROW 50120, N'Una unidad asociada conserva su dimensión y factor. Retire las asociaciones activas para desactivarla.', 1;

        DECLARE @Decimales TINYINT=CASE WHEN @Stock=0 THEN NULL WHEN @Dimension IN ('MASA','VOLUMEN') THEN 3 ELSE 0 END;
        IF @Id=0
            INSERT dbo.UnidadesMedida (Nombre,Simbolo,Descripcion,Dimension,FactorBase,HabilitadaControlStock,DecimalesPermitidos,Estado)
            VALUES (TRIM(@Nombre),TRIM(@Simbolo),@Descripcion,@Dimension,@Factor,@Stock,@Decimales,@Activo);
        ELSE
        BEGIN
            UPDATE dbo.UnidadesMedida SET Nombre=TRIM(@Nombre),Simbolo=TRIM(@Simbolo),Descripcion=@Descripcion,
                Dimension=@Dimension,FactorBase=@Factor,HabilitadaControlStock=@Stock,DecimalesPermitidos=@Decimales,Estado=@Activo
            WHERE IdUnidadMedida=@Id;
            IF @@ROWCOUNT=0 THROW 50120, N'La unidad ya no está disponible.', 1;
        END;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Existencia_Guardar @IdUsuario INT,
    @Producto INT, @Unidad INT, @Ubicacion INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC dbo.usp_Jefe_Comprobar @IdUsuario;
        DECLARE @Id INT;
        SELECT @Id=IdExistencia FROM dbo.Existencias WITH (UPDLOCK,HOLDLOCK)
        WHERE IdProducto=@Producto AND IdUnidadMedida=@Unidad AND IdUbicacion=@Ubicacion;
        IF @Activo=0 AND (EXISTS (SELECT 1 FROM dbo.GruposExistencia WHERE IdExistencia=@Id AND CantidadRegistrada>0)
                OR EXISTS (SELECT 1 FROM dbo.OperacionesRevisables WHERE IdExistencia=@Id AND Estado='PENDIENTE'))
            THROW 50121, N'La asociación aún tiene stock u operaciones en revisión.', 1;

        IF @Id IS NULL AND @Activo=1
        BEGIN
            INSERT dbo.Existencias (IdProducto,IdUnidadMedida,IdUbicacion) VALUES (@Producto,@Unidad,@Ubicacion);
            SET @Id=SCOPE_IDENTITY();
        END
        ELSE
            UPDATE dbo.Existencias SET Estado=@Activo WHERE IdExistencia=@Id;

        IF @Activo=1 AND NOT EXISTS (SELECT 1 FROM dbo.vw_ExistenciasActivas WHERE IdExistencia=@Id)
            THROW 50121, N'La combinación de producto, unidad y ubicación no es activa o compatible.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO
