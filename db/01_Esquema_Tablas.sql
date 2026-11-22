USE master;
GO

IF DB_ID(N'ElAhorrador') IS NOT NULL AND OBJECT_ID(N'ElAhorrador.dbo.ZonasConservacion', N'U') IS NULL
BEGIN
    ALTER DATABASE ElAhorrador SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ElAhorrador;
END
GO

IF DB_ID(N'ElAhorrador') IS NULL
    CREATE DATABASE ElAhorrador;
GO

USE ElAhorrador;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.Clasificaciones', N'U') IS NULL
CREATE TABLE dbo.Clasificaciones (
    IdClasificacion     INT IDENTITY(1,1) NOT NULL,
    Codigo              VARCHAR(25)       NOT NULL,
    Nombre              NVARCHAR(80)      NOT NULL,
    RequiereAislamiento BIT               NOT NULL CONSTRAINT DF_Clasificaciones_RequiereAislamiento DEFAULT (0),
    Estado              BIT               NOT NULL CONSTRAINT DF_Clasificaciones_Estado DEFAULT (1),
    CONSTRAINT PK_Clasificaciones PRIMARY KEY CLUSTERED (IdClasificacion),
    CONSTRAINT UQ_Clasificaciones_Codigo UNIQUE (Codigo),
    CONSTRAINT UQ_Clasificaciones_Nombre UNIQUE (Nombre)
);
GO

IF OBJECT_ID(N'dbo.TiposConservacion', N'U') IS NULL
CREATE TABLE dbo.TiposConservacion (
    IdTipoConservacion INT IDENTITY(1,1) NOT NULL,
    Codigo             VARCHAR(20)       NOT NULL,
    Nombre             NVARCHAR(60)      NOT NULL,
    Estado             BIT               NOT NULL CONSTRAINT DF_TiposConservacion_Estado DEFAULT (1),
    CONSTRAINT PK_TiposConservacion PRIMARY KEY CLUSTERED (IdTipoConservacion),
    CONSTRAINT UQ_TiposConservacion_Codigo UNIQUE (Codigo),
    CONSTRAINT UQ_TiposConservacion_Nombre UNIQUE (Nombre)
);
GO

IF OBJECT_ID(N'dbo.Categorias', N'U') IS NULL
CREATE TABLE dbo.Categorias (
    IdCategoria         INT IDENTITY(1,1) NOT NULL,
    Nombre              NVARCHAR(80)      NOT NULL,
    Descripcion         NVARCHAR(250)     NOT NULL,
    IdClasificacion     INT               NOT NULL,
    IdCategoriaSuperior INT               NULL,
    Estado              BIT               NOT NULL CONSTRAINT DF_Categorias_Estado DEFAULT (1),
    CONSTRAINT PK_Categorias PRIMARY KEY CLUSTERED (IdCategoria),
    CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre),
    CONSTRAINT UQ_Categorias_IdClasificacion UNIQUE (IdCategoria, IdClasificacion),
    CONSTRAINT FK_Categorias_Clasificaciones FOREIGN KEY (IdClasificacion) REFERENCES dbo.Clasificaciones (IdClasificacion),
    CONSTRAINT FK_Categorias_Superior_Herencia FOREIGN KEY (IdCategoriaSuperior, IdClasificacion) REFERENCES dbo.Categorias (IdCategoria, IdClasificacion),
    CONSTRAINT CK_Categorias_SinAutoCiclo CHECK (IdCategoriaSuperior IS NULL OR IdCategoriaSuperior <> IdCategoria)
);
GO

IF OBJECT_ID(N'dbo.UnidadesMedida', N'U') IS NULL
CREATE TABLE dbo.UnidadesMedida (
    IdUnidadMedida         INT IDENTITY(1,1) NOT NULL,
    Nombre                 NVARCHAR(60)      NOT NULL,
    Simbolo                NVARCHAR(15)      NOT NULL,
    Descripcion            NVARCHAR(250)     NOT NULL,
    Dimension              VARCHAR(15)       NOT NULL,
    FactorBase             DECIMAL(18,9)     NULL,
    HabilitadaControlStock BIT               NOT NULL CONSTRAINT DF_UnidadesMedida_HabilitadaStock DEFAULT (1),
    DecimalesPermitidos    TINYINT           NULL,
    Estado                 BIT               NOT NULL CONSTRAINT DF_UnidadesMedida_Estado DEFAULT (1),
    CONSTRAINT PK_UnidadesMedida PRIMARY KEY CLUSTERED (IdUnidadMedida),
    CONSTRAINT UQ_UnidadesMedida_Nombre UNIQUE (Nombre),
    CONSTRAINT UQ_UnidadesMedida_Simbolo UNIQUE (Simbolo),
    CONSTRAINT CK_UnidadesMedida_Dimension CHECK (Dimension IN ('MASA', 'VOLUMEN', 'UNIDAD', 'PRESENTACION')),
    CONSTRAINT CK_UnidadesMedida_FactorBase CHECK (
        (Dimension IN ('MASA', 'VOLUMEN') AND FactorBase IS NOT NULL AND FactorBase > 0) OR
        (Dimension IN ('UNIDAD', 'PRESENTACION') AND FactorBase IS NULL)
    ),
    CONSTRAINT CK_UnidadesMedida_ControlStock CHECK (
        (HabilitadaControlStock = 0 AND DecimalesPermitidos IS NULL) OR
        (HabilitadaControlStock = 1 AND Dimension IN ('MASA', 'VOLUMEN') AND DecimalesPermitidos = 3) OR
        (HabilitadaControlStock = 1 AND Dimension IN ('UNIDAD', 'PRESENTACION') AND DecimalesPermitidos = 0)
    )
);
GO

IF OBJECT_ID(N'dbo.Zonas', N'U') IS NULL
CREATE TABLE dbo.Zonas (
    IdZona          INT IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(80)      NOT NULL,
    Descripcion     NVARCHAR(250)     NOT NULL,
    IdClasificacion INT               NOT NULL,
    Estado          BIT               NOT NULL CONSTRAINT DF_Zonas_Estado DEFAULT (1),
    CONSTRAINT PK_Zonas PRIMARY KEY CLUSTERED (IdZona),
    CONSTRAINT UQ_Zonas_Nombre UNIQUE (Nombre),
    CONSTRAINT FK_Zonas_Clasificaciones FOREIGN KEY (IdClasificacion) REFERENCES dbo.Clasificaciones (IdClasificacion)
);
GO

IF OBJECT_ID(N'dbo.ZonasConservacion', N'U') IS NULL
CREATE TABLE dbo.ZonasConservacion (
    IdZona             INT NOT NULL,
    IdTipoConservacion INT NOT NULL,
    Estado             BIT NOT NULL CONSTRAINT DF_ZonasConservacion_Estado DEFAULT (1),
    CONSTRAINT PK_ZonasConservacion PRIMARY KEY CLUSTERED (IdZona, IdTipoConservacion),
    CONSTRAINT FK_ZonasConservacion_Zonas FOREIGN KEY (IdZona) REFERENCES dbo.Zonas (IdZona),
    CONSTRAINT FK_ZonasConservacion_TiposConservacion FOREIGN KEY (IdTipoConservacion) REFERENCES dbo.TiposConservacion (IdTipoConservacion)
);
GO

IF OBJECT_ID(N'dbo.Ubicaciones', N'U') IS NULL
CREATE TABLE dbo.Ubicaciones (
    IdUbicacion        INT IDENTITY(1,1) NOT NULL,
    Codigo             NVARCHAR(30)      NOT NULL,
    Nombre             NVARCHAR(80)      NOT NULL,
    Descripcion        NVARCHAR(250)     NOT NULL,
    IdZona             INT               NOT NULL,
    IdTipoConservacion INT               NOT NULL,
    Estado             BIT               NOT NULL CONSTRAINT DF_Ubicaciones_Estado DEFAULT (1),
    CONSTRAINT PK_Ubicaciones PRIMARY KEY CLUSTERED (IdUbicacion),
    CONSTRAINT UQ_Ubicaciones_Codigo UNIQUE (Codigo),
    CONSTRAINT FK_Ubicaciones_ZonasConservacion FOREIGN KEY (IdZona, IdTipoConservacion) REFERENCES dbo.ZonasConservacion (IdZona, IdTipoConservacion)
);
GO

IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
CREATE TABLE dbo.Productos (
    IdProducto         INT IDENTITY(1,1) NOT NULL,
    Codigo             NVARCHAR(30)      NOT NULL,
    Nombre             NVARCHAR(120)     NOT NULL,
    Descripcion        NVARCHAR(300)     NOT NULL,
    PresentacionFisica NVARCHAR(120)     NOT NULL,
    IdCategoria        INT               NOT NULL,
    IdTipoConservacion INT               NOT NULL,
    ControlLote        BIT               NOT NULL,
    ControlVencimiento BIT               NOT NULL,
    Estado             BIT               NOT NULL CONSTRAINT DF_Productos_Estado DEFAULT (1),
    CONSTRAINT PK_Productos PRIMARY KEY CLUSTERED (IdProducto),
    CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (IdCategoria) REFERENCES dbo.Categorias (IdCategoria),
    CONSTRAINT FK_Productos_TiposConservacion FOREIGN KEY (IdTipoConservacion) REFERENCES dbo.TiposConservacion (IdTipoConservacion)
);
GO

IF OBJECT_ID(N'dbo.Existencias', N'U') IS NULL
CREATE TABLE dbo.Existencias (
    IdExistencia   INT IDENTITY(1,1) NOT NULL,
    IdProducto     INT               NOT NULL,
    IdUnidadMedida INT               NOT NULL,
    IdUbicacion    INT               NOT NULL,
    Estado         BIT               NOT NULL CONSTRAINT DF_Existencias_Estado DEFAULT (1),
    CONSTRAINT PK_Existencias PRIMARY KEY CLUSTERED (IdExistencia),
    CONSTRAINT UQ_Existencias_Triada UNIQUE (IdProducto, IdUnidadMedida, IdUbicacion),
    CONSTRAINT FK_Existencias_Productos FOREIGN KEY (IdProducto) REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT FK_Existencias_UnidadesMedida FOREIGN KEY (IdUnidadMedida) REFERENCES dbo.UnidadesMedida (IdUnidadMedida),
    CONSTRAINT FK_Existencias_Ubicaciones FOREIGN KEY (IdUbicacion) REFERENCES dbo.Ubicaciones (IdUbicacion)
);
GO

IF OBJECT_ID(N'dbo.Locales', N'U') IS NULL
CREATE TABLE dbo.Locales (
    IdLocal INT IDENTITY(1,1) NOT NULL,
    Codigo  NVARCHAR(20)      NOT NULL,
    Nombre  NVARCHAR(60)      NOT NULL,
    Estado  BIT               NOT NULL CONSTRAINT DF_Locales_Estado DEFAULT (1),
    CONSTRAINT PK_Locales PRIMARY KEY CLUSTERED (IdLocal),
    CONSTRAINT UQ_Locales_Codigo UNIQUE (Codigo),
    CONSTRAINT UQ_Locales_Nombre UNIQUE (Nombre)
);
GO

IF OBJECT_ID(N'dbo.Proveedores', N'U') IS NULL
CREATE TABLE dbo.Proveedores (
    IdProveedor INT IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(120)     NOT NULL,
    Estado      BIT               NOT NULL CONSTRAINT DF_Proveedores_Estado DEFAULT (1),
    CONSTRAINT PK_Proveedores PRIMARY KEY CLUSTERED (IdProveedor),
    CONSTRAINT UQ_Proveedores_Nombre UNIQUE (Nombre)
);
GO

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
CREATE TABLE dbo.Usuarios (
    IdUsuario      INT IDENTITY(1,1) NOT NULL,
    NombreUsuario  NVARCHAR(40)      NOT NULL,
    NombreCompleto NVARCHAR(120)     NOT NULL,
    Rol            VARCHAR(20)       NOT NULL,
    ContrasenaHash VARBINARY(32)     NOT NULL,
    SalContrasena  VARBINARY(32)     NOT NULL,
    Iteraciones    INT               NOT NULL,
    Estado         BIT               NOT NULL CONSTRAINT DF_Usuarios_Estado DEFAULT (1),
    CONSTRAINT PK_Usuarios PRIMARY KEY CLUSTERED (IdUsuario),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN ('JEFE_ALMACEN', 'AUXILIAR_ALMACEN')),
    CONSTRAINT CK_Usuarios_Iteraciones CHECK (Iteraciones >= 600000)
);
GO

IF OBJECT_ID(N'dbo.Entradas', N'U') IS NULL
CREATE TABLE dbo.Entradas (
    IdEntrada          INT IDENTITY(1,1) NOT NULL,
    NumeroConfirmacion INT               NOT NULL,
    FechaHora          DATETIME2(0)      NOT NULL CONSTRAINT DF_Entradas_FechaHora DEFAULT (SYSDATETIME()),
    Tipo               VARCHAR(20)       NOT NULL,
    IdProveedor        INT               NULL,
    IdLocalOrigen      INT               NULL,
    Conductor          NVARCHAR(120)     NOT NULL,
    Placa              NVARCHAR(15)      NOT NULL,
    Observaciones      NVARCHAR(300)     NULL,
    IdUsuarioRegistro  INT               NOT NULL,
    CONSTRAINT PK_Entradas PRIMARY KEY CLUSTERED (IdEntrada),
    CONSTRAINT UQ_Entradas_Confirmacion UNIQUE (IdUsuarioRegistro, NumeroConfirmacion),
    CONSTRAINT FK_Entradas_Proveedores FOREIGN KEY (IdProveedor) REFERENCES dbo.Proveedores (IdProveedor),
    CONSTRAINT FK_Entradas_Locales FOREIGN KEY (IdLocalOrigen) REFERENCES dbo.Locales (IdLocal),
    CONSTRAINT FK_Entradas_Usuarios FOREIGN KEY (IdUsuarioRegistro) REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_Entradas_NumeroConfirmacion CHECK (NumeroConfirmacion > 0),
    CONSTRAINT CK_Entradas_Tipo CHECK (Tipo IN ('COMPRA_PROVEEDOR', 'DEVOLUCION_LOCAL')),
    CONSTRAINT CK_Entradas_OrigenExclusivo CHECK (
        (Tipo = 'COMPRA_PROVEEDOR' AND IdProveedor IS NOT NULL AND IdLocalOrigen IS NULL) OR
        (Tipo = 'DEVOLUCION_LOCAL' AND IdProveedor IS NULL AND IdLocalOrigen IS NOT NULL)
    )
);
GO

IF OBJECT_ID(N'dbo.DetallesEntrada', N'U') IS NULL
CREATE TABLE dbo.DetallesEntrada (
    IdDetalleEntrada      INT IDENTITY(1,1) NOT NULL,
    IdEntrada             INT               NOT NULL,
    Renglon               INT               NOT NULL,
    IdExistencia          INT               NOT NULL,
    CantidadEsperada      DECIMAL(18,3)     NOT NULL,
    CantidadRecibida      DECIMAL(18,3)     NOT NULL,
    CantidadAceptada      DECIMAL(18,3)     NOT NULL,
    ResultadoVerificacion VARCHAR(20)       NOT NULL,
    CONSTRAINT PK_DetallesEntrada PRIMARY KEY CLUSTERED (IdDetalleEntrada),
    CONSTRAINT UQ_DetallesEntrada_Renglon UNIQUE (IdEntrada, Renglon),
    CONSTRAINT FK_DetallesEntrada_Entradas FOREIGN KEY (IdEntrada) REFERENCES dbo.Entradas (IdEntrada),
    CONSTRAINT FK_DetallesEntrada_Existencias FOREIGN KEY (IdExistencia) REFERENCES dbo.Existencias (IdExistencia),
    CONSTRAINT CK_DetallesEntrada_Renglon CHECK (Renglon > 0),
    CONSTRAINT CK_DetallesEntrada_Esperada CHECK (CantidadEsperada > 0),
    CONSTRAINT CK_DetallesEntrada_Recibida CHECK (CantidadRecibida > 0),
    CONSTRAINT CK_DetallesEntrada_Cantidades CHECK (CantidadAceptada >= 0 AND CantidadAceptada <= CantidadRecibida),
    CONSTRAINT CK_DetallesEntrada_Resultado CHECK (ResultadoVerificacion IN ('CONFORME', 'CON_INCIDENCIA'))
);
GO

IF OBJECT_ID(N'dbo.IncidenciasRecepcion', N'U') IS NULL
CREATE TABLE dbo.IncidenciasRecepcion (
    IdIncidencia      INT IDENTITY(1,1) NOT NULL,
    IdDetalleEntrada  INT               NOT NULL,
    Tipo              VARCHAR(20)       NOT NULL,
    CantidadAfectada  DECIMAL(18,3)     NOT NULL,
    Observaciones     NVARCHAR(300)     NOT NULL,
    FechaHora         DATETIME2(0)      NOT NULL CONSTRAINT DF_IncidenciasRecepcion_FechaHora DEFAULT (SYSDATETIME()),
    IdUsuarioRegistro INT               NOT NULL,
    CONSTRAINT PK_IncidenciasRecepcion PRIMARY KEY CLUSTERED (IdIncidencia),
    CONSTRAINT UQ_IncidenciasRecepcion_DetalleTipo UNIQUE (IdDetalleEntrada, Tipo),
    CONSTRAINT FK_IncidenciasRecepcion_DetallesEntrada FOREIGN KEY (IdDetalleEntrada) REFERENCES dbo.DetallesEntrada (IdDetalleEntrada),
    CONSTRAINT FK_IncidenciasRecepcion_Usuarios FOREIGN KEY (IdUsuarioRegistro) REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_IncidenciasRecepcion_Tipo CHECK (Tipo IN ('FALTANTE', 'NO_ACEPTADO', 'OBSERVACION')),
    CONSTRAINT CK_IncidenciasRecepcion_TipoCantidad CHECK (
        (Tipo IN ('FALTANTE', 'NO_ACEPTADO') AND CantidadAfectada > 0) OR
        (Tipo = 'OBSERVACION' AND CantidadAfectada = 0)
    )
);
GO

IF OBJECT_ID(N'dbo.OperacionesRevisables', N'U') IS NULL
CREATE TABLE dbo.OperacionesRevisables (
    IdOperacion           INT IDENTITY(1,1) NOT NULL,
    TipoOperacion         VARCHAR(10)       NOT NULL,
    NumeroConfirmacion    INT               NOT NULL,
    ReferenciaOrigen      NVARCHAR(80)      NOT NULL,
    RenglonOrigen         INT               NOT NULL,
    IdExistencia          INT               NOT NULL,
    IdGrupoAfectado       INT               NULL,
    Cantidad              DECIMAL(18,3)     NOT NULL,
    DireccionAjuste       VARCHAR(12)       NULL,
    TipoPerdida           NVARCHAR(80)      NULL,
    Motivo                NVARCHAR(300)     NULL,
    LoteNuevoGrupo        NVARCHAR(60)      NULL,
    OrigenLoteNuevoGrupo  VARCHAR(12)       NULL,
    VencimientoNuevoGrupo DATE              NULL,
    VencimientoPendiente  BIT               NOT NULL CONSTRAINT DF_OperacionesRevisables_VencPend DEFAULT (0),
    Estado                VARCHAR(12)       NOT NULL CONSTRAINT DF_OperacionesRevisables_Estado DEFAULT ('PENDIENTE'),
    FechaRegistro         DATETIME2(0)      NOT NULL CONSTRAINT DF_OperacionesRevisables_FechaReg DEFAULT (SYSDATETIME()),
    IdUsuarioRegistro     INT               NOT NULL,
    FechaDecision         DATETIME2(0)      NULL,
    IdUsuarioDecision     INT               NULL,
    ObservacionDecision   NVARCHAR(300)     NULL,
    CONSTRAINT PK_OperacionesRevisables PRIMARY KEY CLUSTERED (IdOperacion),
    CONSTRAINT UQ_OperacionesRevisables_Confirmacion UNIQUE (IdUsuarioRegistro, NumeroConfirmacion),
    CONSTRAINT FK_OperacionesRevisables_Existencias FOREIGN KEY (IdExistencia) REFERENCES dbo.Existencias (IdExistencia),
    CONSTRAINT FK_OperacionesRevisables_UsuarioRegistro FOREIGN KEY (IdUsuarioRegistro) REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT FK_OperacionesRevisables_UsuarioDecision FOREIGN KEY (IdUsuarioDecision) REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_OperacionesRevisables_Tipo CHECK (TipoOperacion IN ('AJUSTE', 'PERDIDA')),
    CONSTRAINT CK_OperacionesRevisables_NumConf CHECK (NumeroConfirmacion > 0),
    CONSTRAINT CK_OperacionesRevisables_Renglon CHECK (RenglonOrigen > 0),
    CONSTRAINT CK_OperacionesRevisables_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_OperacionesRevisables_Direccion CHECK (DireccionAjuste IS NULL OR DireccionAjuste IN ('AUMENTO', 'DISMINUCION')),
    CONSTRAINT CK_OperacionesRevisables_OrigenLote CHECK (OrigenLoteNuevoGrupo IS NULL OR OrigenLoteNuevoGrupo IN ('FABRICANTE', 'INTERNO')),
    CONSTRAINT CK_OperacionesRevisables_Estado CHECK (Estado IN ('PENDIENTE', 'AUTORIZADO', 'RECHAZADO')),
    CONSTRAINT CK_OperacionesRevisables_CoherenciaLote CHECK (
        (LoteNuevoGrupo IS NULL AND OrigenLoteNuevoGrupo IS NULL) OR
        (LoteNuevoGrupo IS NOT NULL AND OrigenLoteNuevoGrupo IS NOT NULL)
    ),
    CONSTRAINT CK_OperacionesRevisables_ReglasTipo CHECK (
        (TipoOperacion = 'AJUSTE' AND DireccionAjuste = 'AUMENTO' AND IdGrupoAfectado IS NULL AND TipoPerdida IS NULL AND Motivo IS NOT NULL AND LEN(LTRIM(RTRIM(Motivo))) > 0 AND (VencimientoPendiente = 0 OR VencimientoNuevoGrupo IS NULL)) OR
        (TipoOperacion = 'AJUSTE' AND DireccionAjuste = 'DISMINUCION' AND IdGrupoAfectado IS NOT NULL AND TipoPerdida IS NULL AND Motivo IS NOT NULL AND LEN(LTRIM(RTRIM(Motivo))) > 0 AND LoteNuevoGrupo IS NULL AND OrigenLoteNuevoGrupo IS NULL AND VencimientoNuevoGrupo IS NULL AND VencimientoPendiente = 0) OR
        (TipoOperacion = 'PERDIDA' AND DireccionAjuste IS NULL AND IdGrupoAfectado IS NOT NULL AND TipoPerdida IS NOT NULL AND LEN(LTRIM(RTRIM(TipoPerdida))) > 0 AND LoteNuevoGrupo IS NULL AND OrigenLoteNuevoGrupo IS NULL AND VencimientoNuevoGrupo IS NULL AND VencimientoPendiente = 0)
    ),
    CONSTRAINT CK_OperacionesRevisables_Decision CHECK (
        (Estado = 'PENDIENTE' AND FechaDecision IS NULL AND IdUsuarioDecision IS NULL AND ObservacionDecision IS NULL) OR
        (Estado IN ('AUTORIZADO', 'RECHAZADO') AND FechaDecision IS NOT NULL AND IdUsuarioDecision IS NOT NULL AND ObservacionDecision IS NOT NULL AND LEN(LTRIM(RTRIM(ObservacionDecision))) > 0)
    )
);
GO

IF OBJECT_ID(N'dbo.GruposExistencia', N'U') IS NULL
CREATE TABLE dbo.GruposExistencia (
    IdGrupo                       INT IDENTITY(501,1) NOT NULL,
    IdExistencia                  INT               NOT NULL,
    IdDetalleEntrada              INT               NULL,
    IdOperacionAumento            INT               NULL,
    FechaRecepcion                DATETIME2(0)      NOT NULL CONSTRAINT DF_GruposExistencia_FechaRec DEFAULT (SYSDATETIME()),
    Lote                          NVARCHAR(60)      NULL,
    OrigenLote                    VARCHAR(12)       NULL,
    Vencimiento                   DATE              NULL,
    EstadoVerificacionVencimiento VARCHAR(15)       NOT NULL,
    IdUsuarioVerificacion         INT               NULL,
    FechaVerificacion             DATETIME2(0)      NULL,
    ObservacionVerificacion       NVARCHAR(300)     NULL,
    CantidadRegistrada            DECIMAL(18,3)     NOT NULL,
    CONSTRAINT PK_GruposExistencia PRIMARY KEY CLUSTERED (IdGrupo),
    CONSTRAINT FK_GruposExistencia_Existencias FOREIGN KEY (IdExistencia) REFERENCES dbo.Existencias (IdExistencia),
    CONSTRAINT FK_GruposExistencia_DetallesEntrada FOREIGN KEY (IdDetalleEntrada) REFERENCES dbo.DetallesEntrada (IdDetalleEntrada),
    CONSTRAINT FK_GruposExistencia_OperacionesAumento FOREIGN KEY (IdOperacionAumento) REFERENCES dbo.OperacionesRevisables (IdOperacion),
    CONSTRAINT FK_GruposExistencia_UsuarioVerificacion FOREIGN KEY (IdUsuarioVerificacion) REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_GruposExistencia_OrigenExclusivo CHECK (
        (IdDetalleEntrada IS NOT NULL AND IdOperacionAumento IS NULL) OR
        (IdDetalleEntrada IS NULL AND IdOperacionAumento IS NOT NULL)
    ),
    CONSTRAINT CK_GruposExistencia_OrigenLote CHECK (OrigenLote IS NULL OR OrigenLote IN ('FABRICANTE', 'INTERNO')),
    CONSTRAINT CK_GruposExistencia_CoherenciaLote CHECK (
        (Lote IS NULL AND OrigenLote IS NULL) OR
        (Lote IS NOT NULL AND OrigenLote IS NOT NULL)
    ),
    CONSTRAINT CK_GruposExistencia_EstadoVerif CHECK (EstadoVerificacionVencimiento IN ('NO_REQUERIDO', 'PENDIENTE', 'VERIFICADO')),
    CONSTRAINT CK_GruposExistencia_CoherenciaVencimiento CHECK (
        (EstadoVerificacionVencimiento IN ('NO_REQUERIDO', 'PENDIENTE') AND Vencimiento IS NULL AND IdUsuarioVerificacion IS NULL AND FechaVerificacion IS NULL) OR
        (EstadoVerificacionVencimiento = 'VERIFICADO' AND Vencimiento IS NOT NULL AND IdUsuarioVerificacion IS NOT NULL AND FechaVerificacion IS NOT NULL)
    ),
    CONSTRAINT CK_GruposExistencia_Cantidad CHECK (CantidadRegistrada >= 0)
);
GO

IF OBJECT_ID(N'dbo.FK_OperacionesRevisables_GruposExistencia', N'F') IS NULL
    ALTER TABLE dbo.OperacionesRevisables
        ADD CONSTRAINT FK_OperacionesRevisables_GruposExistencia
            FOREIGN KEY (IdGrupoAfectado) REFERENCES dbo.GruposExistencia (IdGrupo);
GO

IF OBJECT_ID(N'dbo.Salidas', N'U') IS NULL
CREATE TABLE dbo.Salidas (
    IdSalida             INT IDENTITY(1,1) NOT NULL,
    NumeroConfirmacion   INT               NOT NULL,
    FechaHora            DATETIME2(0)      NOT NULL CONSTRAINT DF_Salidas_FechaHora DEFAULT (SYSDATETIME()),
    IdLocalDestino       INT               NOT NULL,
    ResponsableRecepcion NVARCHAR(120)     NOT NULL,
    Conductor            NVARCHAR(120)     NOT NULL,
    Placa                NVARCHAR(15)      NOT NULL,
    IdUsuarioRegistro    INT               NOT NULL,
    CONSTRAINT PK_Salidas PRIMARY KEY CLUSTERED (IdSalida),
    CONSTRAINT UQ_Salidas_Confirmacion UNIQUE (IdUsuarioRegistro, NumeroConfirmacion),
    CONSTRAINT FK_Salidas_Locales FOREIGN KEY (IdLocalDestino) REFERENCES dbo.Locales (IdLocal),
    CONSTRAINT FK_Salidas_Usuarios FOREIGN KEY (IdUsuarioRegistro) REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_Salidas_NumConf CHECK (NumeroConfirmacion > 0)
);
GO

IF OBJECT_ID(N'dbo.DetallesSalida', N'U') IS NULL
CREATE TABLE dbo.DetallesSalida (
    IdDetalleSalida   INT IDENTITY(1,1) NOT NULL,
    IdSalida          INT               NOT NULL,
    IdExistencia      INT               NOT NULL,
    CantidadEntregada DECIMAL(18,3)     NOT NULL,
    CONSTRAINT PK_DetallesSalida PRIMARY KEY CLUSTERED (IdDetalleSalida),
    CONSTRAINT UQ_DetallesSalida_Existencia UNIQUE (IdSalida, IdExistencia),
    CONSTRAINT FK_DetallesSalida_Salidas FOREIGN KEY (IdSalida) REFERENCES dbo.Salidas (IdSalida),
    CONSTRAINT FK_DetallesSalida_Existencias FOREIGN KEY (IdExistencia) REFERENCES dbo.Existencias (IdExistencia),
    CONSTRAINT CK_DetallesSalida_Cantidad CHECK (CantidadEntregada > 0)
);
GO

IF OBJECT_ID(N'dbo.DetallesSalidaGrupo', N'U') IS NULL
CREATE TABLE dbo.DetallesSalidaGrupo (
    IdDetalleSalida  INT           NOT NULL,
    IdGrupo          INT           NOT NULL,
    CantidadAsignada DECIMAL(18,3) NOT NULL,
    CONSTRAINT PK_DetallesSalidaGrupo PRIMARY KEY CLUSTERED (IdDetalleSalida, IdGrupo),
    CONSTRAINT FK_DetallesSalidaGrupo_DetallesSalida FOREIGN KEY (IdDetalleSalida) REFERENCES dbo.DetallesSalida (IdDetalleSalida),
    CONSTRAINT FK_DetallesSalidaGrupo_GruposExistencia FOREIGN KEY (IdGrupo) REFERENCES dbo.GruposExistencia (IdGrupo),
    CONSTRAINT CK_DetallesSalidaGrupo_Cantidad CHECK (CantidadAsignada > 0)
);
GO

IF OBJECT_ID(N'dbo.HistorialOperaciones', N'U') IS NULL
CREATE TABLE dbo.HistorialOperaciones (
    IdHistorial       BIGINT IDENTITY(1,1) NOT NULL,
    TipoOperacion     VARCHAR(30)          NOT NULL,
    FechaHora         DATETIME2(0)         NOT NULL CONSTRAINT DF_HistorialOperaciones_FechaHora DEFAULT (SYSDATETIME()),
    IdUsuario         INT                  NOT NULL,
    Resumen           NVARCHAR(400)        NOT NULL,
    IdEntrada         INT                  NULL,
    IdIncidencia      INT                  NULL,
    IdSalida          INT                  NULL,
    IdOperacion       INT                  NULL,
    IdGrupoVerificado INT                  NULL,
    CONSTRAINT PK_HistorialOperaciones PRIMARY KEY CLUSTERED (IdHistorial),
    CONSTRAINT FK_HistorialOperaciones_Usuarios FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT FK_HistorialOperaciones_Entradas FOREIGN KEY (IdEntrada) REFERENCES dbo.Entradas (IdEntrada),
    CONSTRAINT FK_HistorialOperaciones_IncidenciasRecepcion FOREIGN KEY (IdIncidencia) REFERENCES dbo.IncidenciasRecepcion (IdIncidencia),
    CONSTRAINT FK_HistorialOperaciones_Salidas FOREIGN KEY (IdSalida) REFERENCES dbo.Salidas (IdSalida),
    CONSTRAINT FK_HistorialOperaciones_OperacionesRevisables FOREIGN KEY (IdOperacion) REFERENCES dbo.OperacionesRevisables (IdOperacion),
    CONSTRAINT FK_HistorialOperaciones_GruposExistencia FOREIGN KEY (IdGrupoVerificado) REFERENCES dbo.GruposExistencia (IdGrupo),
    CONSTRAINT CK_HistorialOperaciones_Tipo CHECK (TipoOperacion IN ('ENTRADA', 'INCIDENCIA', 'SALIDA', 'AJUSTE', 'PERDIDA', 'DECISION', 'VERIFICACION_VENCIMIENTO')),
    CONSTRAINT CK_HistorialOperaciones_ReferenciaUnica CHECK (
        (TipoOperacion = 'ENTRADA' AND IdEntrada IS NOT NULL AND IdIncidencia IS NULL AND IdSalida IS NULL AND IdOperacion IS NULL AND IdGrupoVerificado IS NULL) OR
        (TipoOperacion = 'INCIDENCIA' AND IdEntrada IS NULL AND IdIncidencia IS NOT NULL AND IdSalida IS NULL AND IdOperacion IS NULL AND IdGrupoVerificado IS NULL) OR
        (TipoOperacion = 'SALIDA' AND IdEntrada IS NULL AND IdIncidencia IS NULL AND IdSalida IS NOT NULL AND IdOperacion IS NULL AND IdGrupoVerificado IS NULL) OR
        (TipoOperacion IN ('AJUSTE', 'PERDIDA', 'DECISION') AND IdEntrada IS NULL AND IdIncidencia IS NULL AND IdSalida IS NULL AND IdOperacion IS NOT NULL AND IdGrupoVerificado IS NULL) OR
        (TipoOperacion = 'VERIFICACION_VENCIMIENTO' AND IdEntrada IS NULL AND IdIncidencia IS NULL AND IdSalida IS NULL AND IdOperacion IS NULL AND IdGrupoVerificado IS NOT NULL)
    )
);
GO
