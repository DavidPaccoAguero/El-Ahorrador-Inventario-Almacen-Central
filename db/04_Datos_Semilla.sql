USE ElAhorrador;
GO

SET NOCOUNT ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Clasificaciones)
BEGIN
    INSERT INTO dbo.Clasificaciones (Codigo, Nombre, RequiereAislamiento, Estado) VALUES
    ('ALIMENTO',         N'Alimentos',          0, 1),
    ('CARNE',            N'Carnes',             0, 1),
    ('HIGIENE_PERSONAL', N'Higiene personal',   0, 1),
    ('LIMPIEZA_HOGAR',   N'Limpieza del hogar', 1, 1);

    INSERT INTO dbo.TiposConservacion (Codigo, Nombre, Estado) VALUES
    ('SECO',        N'Seco',        1),
    ('REFRIGERADO', N'Refrigerado', 1),
    ('CONGELADO',   N'Congelado',   1);

    INSERT INTO dbo.Categorias (Nombre, Descripcion, IdClasificacion, IdCategoriaSuperior, Estado) VALUES
    (N'Alimentos',          N'Categoría raíz de productos alimenticios',          1, NULL, 1),
    (N'Bebidas',            N'Aguas y bebidas embotelladas',                      1, 1,    1),
    (N'Lácteos',            N'Productos lácteos refrigerados',                    1, 1,    1),
    (N'Carnes y embutidos', N'Cortes cárnicos refrigerados y congelados',         2, NULL, 1),
    (N'Higiene personal',   N'Productos de aseo y cuidado personal',              3, NULL, 1),
    (N'Limpieza del hogar', N'Detergentes y desinfectantes domésticos',           4, NULL, 1);

    INSERT INTO dbo.UnidadesMedida (Nombre, Simbolo, Descripcion, Dimension, FactorBase, HabilitadaControlStock, DecimalesPermitidos, Estado) VALUES
    (N'Unidad',    N'unidad',   N'Control por unidad entera',          'UNIDAD',       NULL,           1, 0, 1),
    (N'Six-pack',  N'six-pack', N'Control por presentación six-pack',  'PRESENTACION', NULL,           1, 0, 1),
    (N'Kilogramo', N'kg',       N'Control de masa en kilogramos',      'MASA',         1000.000000000, 1, 3, 1),
    (N'Gramo',     N'g',        N'Control de masa en gramos',          'MASA',         1.000000000,    1, 3, 1),
    (N'Litro',     N'L',        N'Control de volumen en litros',       'VOLUMEN',      1000.000000000, 1, 3, 1),
    (N'Mililitro', N'mL',       N'Control de volumen en mililitros',   'VOLUMEN',      1.000000000,    1, 3, 1);

    INSERT INTO dbo.Zonas (Nombre, Descripcion, IdClasificacion, Estado) VALUES
    (N'Productos secos',        N'Almacenamiento seco de alimentos y bebidas',        1, 1),
    (N'Refrigerados y lácteos', N'Almacenamiento refrigerado de alimentos',           1, 1),
    (N'Carnes',                 N'Almacenamiento de carnes refrigeradas y congeladas', 2, 1),
    (N'Higiene personal',       N'Almacenamiento seco de higiene personal',           3, 1),
    (N'Limpieza del hogar',     N'Almacenamiento aislado de productos de limpieza',   4, 1);

    INSERT INTO dbo.ZonasConservacion (IdZona, IdTipoConservacion, Estado) VALUES
    (1, 1, 1),
    (2, 2, 1),
    (3, 2, 1),
    (3, 3, 1),
    (4, 1, 1),
    (5, 1, 1);

    INSERT INTO dbo.Ubicaciones (Codigo, Nombre, Descripcion, IdZona, IdTipoConservacion, Estado) VALUES
    (N'SEC-01',  N'Estante seco 01',       N'Ubicación de alimentos secos',             1, 1, 1),
    (N'REF-01',  N'Cámara refrigerada 01', N'Ubicación refrigerada de lácteos',         2, 2, 1),
    (N'CAR-R01', N'Carnes refrigeradas',   N'Cámara refrigerada de carnes',             3, 2, 1),
    (N'CAR-C01', N'Carnes congeladas',     N'Cámara de congelación de carnes',          3, 3, 1),
    (N'HIG-01',  N'Estante higiene 01',    N'Ubicación de productos de higiene',        4, 1, 1),
    (N'LIM-01',  N'Estante limpieza 01',   N'Ubicación aislada de limpieza del hogar',  5, 1, 1);

    INSERT INTO dbo.Productos (Codigo, Nombre, Descripcion, PresentacionFisica, IdCategoria, IdTipoConservacion, ControlLote, ControlVencimiento, Estado) VALUES
    (N'AG-625',  N'Agua de mesa 625 mL',    N'Agua de mesa en botella sellada',    N'Botella de 625 mL', 2, 1, 1, 1, 1),
    (N'YG-1000', N'Yogurt natural 1 L',     N'Yogurt natural entero refrigerado',  N'Botella de 1 L',    3, 2, 1, 1, 1),
    (N'LP-500',  N'Lejía concentrada 1 L',  N'Desinfectante doméstico en botella', N'Botella de 1 L',    6, 1, 1, 1, 1);

    INSERT INTO dbo.Existencias (IdProducto, IdUnidadMedida, IdUbicacion, Estado) VALUES
    (1, 1, 1, 1),
    (1, 2, 1, 1),
    (2, 1, 2, 1),
    (3, 1, 6, 1);

    INSERT INTO dbo.Locales (Codigo, Nombre, Estado) VALUES
    (N'LOC-01', N'Local 01', 1),
    (N'LOC-02', N'Local 02', 1),
    (N'LOC-03', N'Local 03', 1),
    (N'LOC-04', N'Local 04', 1),
    (N'LOC-05', N'Local 05', 1),
    (N'LOC-06', N'Local 06', 1);

    INSERT INTO dbo.Proveedores (Nombre, Estado) VALUES
    (N'Distribuidora Central',   1),
    (N'Lácteos del Sur S.A.C.',  1);

    -- Credenciales semilla (PBKDF2-HMAC-SHA256, 600 000 iteraciones):
    -- d.pacco -> Admin123* | e.buendia -> Auxiliar123* | p.pachauri -> Auxiliar123*
    INSERT INTO dbo.Usuarios (NombreUsuario, NombreCompleto, Rol, ContrasenaHash, SalContrasena, Iteraciones, Estado) VALUES
    (
        N'd.pacco', N'David Pacco', 'JEFE_ALMACEN',
        0xEC169418712ABF33672A58079D8F3D92C6831A866AEB03C5FE3A4A6C2A6C0A0B,
        0xF21AAF8F2F1637ABBC8BE07614781F4BE69A3D2FC99D9BFF21864C36A23380F6,
        600000, 1
    ),
    (
        N'e.buendia', N'Erick Buendia', 'AUXILIAR_ALMACEN',
        0xBCFD2E16834513F7B98D9ADC8AA9F095EF6F1895DBBFE8A384E7D44ABD118052,
        0x243DB3C79AB523B7978CF2FA5F21B80F0D6E15C2343DAF84F946B992AB6B8472,
        600000, 1
    ),
    (
        N'p.pachauri', N'Piero Pachauri', 'AUXILIAR_ALMACEN',
        0x0A4733917D37F6D272056EDABE6A09BE4B39551389C98BC2F42787F98952CD81,
        0x8C17D9C49D4188B1ECD08811DC89D11D898717A22D1F23DD51F5FFA9A7B2844D,
        600000, 1
    );

    INSERT INTO dbo.Entradas (NumeroConfirmacion, FechaHora, Tipo, IdProveedor, IdLocalOrigen, Conductor, Placa, Observaciones, IdUsuarioRegistro)
    VALUES (1, '2026-11-07T09:15:00', 'COMPRA_PROVEEDOR', 1, NULL, N'Luis Ramos', N'V5A-318', N'Recepción inicial de mercadería', 2);

    INSERT INTO dbo.DetallesEntrada (IdEntrada, Renglon, IdExistencia, CantidadEsperada, CantidadRecibida, CantidadAceptada, ResultadoVerificacion) VALUES
    (1, 1, 1, 8, 6, 6, 'CON_INCIDENCIA'),
    (1, 2, 1, 9, 9, 9, 'CONFORME'),
    (1, 3, 2, 4, 4, 4, 'CONFORME');

    INSERT INTO dbo.IncidenciasRecepcion (IdDetalleEntrada, Tipo, CantidadAfectada, Observaciones, FechaHora, IdUsuarioRegistro)
    VALUES (1, 'FALTANTE', 2, N'Diferencia respecto de la cantidad esperada', '2026-11-07T09:15:00', 2);

    INSERT INTO dbo.GruposExistencia (
        IdExistencia, IdDetalleEntrada, IdOperacionAumento, FechaRecepcion,
        Lote, OrigenLote, Vencimiento, EstadoVerificacionVencimiento,
        IdUsuarioVerificacion, FechaVerificacion, ObservacionVerificacion, CantidadRegistrada
    ) VALUES
    (1, 1, NULL, '2026-11-07T09:15:00', N'L-251', 'FABRICANTE', '2027-01-10', 'VERIFICADO', 2, '2026-11-07T09:15:00', N'Vencimiento comprobado en recepción.', 6),
    (1, 2, NULL, '2026-11-07T09:15:00', N'L-252', 'FABRICANTE', '2027-02-10', 'VERIFICADO', 2, '2026-11-07T09:15:00', N'Vencimiento comprobado en recepción.', 9),
    (2, 3, NULL, '2026-11-07T09:15:00', N'L-251', 'FABRICANTE', '2027-01-10', 'VERIFICADO', 2, '2026-11-07T09:15:00', N'Vencimiento comprobado en recepción.', 4);

    INSERT INTO dbo.HistorialOperaciones (TipoOperacion, FechaHora, IdUsuario, Resumen, IdEntrada, IdIncidencia) VALUES
    ('ENTRADA',    '2026-11-07T09:15:00', 2, N'Entrada EN-00001 registrada: 15 unidades y 4 six-pack aceptados.', 1, NULL),
    ('INCIDENCIA', '2026-11-07T09:15:00', 2, N'Incidencia IN-00001: faltante de 2 unidades en AG-625.',         NULL, 1);
END
GO
