
SET NOCOUNT ON;
IF DB_NAME() NOT LIKE 'QA[_]S13[_]%' OR NOT EXISTS (SELECT 1 FROM dbo.VersionEsquema WHERE Version=13)
    THROW 50990, N'Use una base de demostración recién instalada con prefijo QA_S13_.', 1;
IF EXISTS(SELECT 1 FROM dbo.Entradas WHERE NumeroConfirmacion>=8100)
    THROW 50990, N'Use una base de demostración nueva para repetir el guion.', 1;

DECLARE @Jefe INT=(SELECT TOP 1 IdUsuario FROM dbo.Usuarios WHERE Rol='JEFE_ALMACEN' AND Estado=1 ORDER BY IdUsuario);
DECLARE @Aux INT=(SELECT TOP 1 IdUsuario FROM dbo.Usuarios WHERE Rol='AUXILIAR_ALMACEN' AND Estado=1 ORDER BY IdUsuario);
DECLARE @Fecha DATE=CONVERT(DATE,GETDATE()), @FechaAnterior DATE=DATEADD(DAY,-1,GETDATE());
DECLARE @Existencia INT=(SELECT TOP 1 a.IdExistencia FROM dbo.vw_ExistenciasActivas a
    JOIN dbo.Productos p ON p.IdProducto=a.IdProducto WHERE p.ControlVencimiento=1 ORDER BY a.IdExistencia);
DECLARE @Ubicacion INT=(SELECT IdUbicacion FROM dbo.Existencias WHERE IdExistencia=@Existencia);
DECLARE @OtraExistencia INT=(SELECT MIN(IdExistencia) FROM dbo.Existencias WHERE IdExistencia<>@Existencia);
DECLARE @Local INT=(SELECT MIN(IdLocal) FROM dbo.Locales WHERE Estado=1);
DECLARE @Proveedor NVARCHAR(120)=(SELECT TOP 1 Nombre FROM dbo.Proveedores ORDER BY IdProveedor);
DECLARE @FechaVigente DATE=DATEADD(DAY,180,@Fecha);
DECLARE @Entrada INT,@Repeticion INT,@Ya BIT,@Grupo INT,@Operacion INT,@Salida INT;
DECLARE @SaldoInicial DECIMAL(18,3)=ISNULL((SELECT SUM(CantidadRegistrada) FROM dbo.GruposExistencia WHERE IdExistencia=@Existencia),0);
DECLARE @D dbo.TipoDetalleEntrada;

INSERT @D VALUES (1,@Existencia,5,0,0,NULL,NULL,0,NULL);
EXEC dbo.usp_Entrada_RegistrarAtomica @Aux,8100,'COMPRA_PROVEEDOR',@Proveedor,NULL,N'QA',N'QA-001',NULL,@Fecha,@D,@Entrada OUTPUT,@Ya OUTPUT;
IF EXISTS(SELECT 1 FROM dbo.GruposExistencia g JOIN dbo.DetallesEntrada de ON de.IdDetalleEntrada=g.IdDetalleEntrada WHERE de.IdEntrada=@Entrada)
    OR NOT EXISTS(SELECT 1 FROM dbo.IncidenciasRecepcion i JOIN dbo.DetallesEntrada d ON d.IdDetalleEntrada=i.IdDetalleEntrada
        WHERE d.IdEntrada=@Entrada AND i.Tipo='FALTANTE' AND i.CantidadAfectada=5)
    THROW 50991, N'El faltante total alteró stock o se perdió su incidencia.', 1;
EXEC dbo.usp_Entrada_RegistrarAtomica @Aux,8100,'COMPRA_PROVEEDOR',@Proveedor,NULL,N'QA',N'QA-001',NULL,@Fecha,@D,@Repeticion OUTPUT,@Ya OUTPUT;
IF @Entrada<>@Repeticion OR @Ya<>1 THROW 50991, N'Entrada duplicada.', 1;
SELECT N'INT-01' Escenario, @Entrada Entrada, CAST(5 AS INT) Faltante, @Ya Reintento, @SaldoInicial SaldoSinCambio;

INSERT @D VALUES (1,@Existencia,5,0,0,NULL,NULL,0,NULL);
BEGIN TRY
    EXEC dbo.usp_Entrada_RegistrarAtomica @Aux,8101,'COMPRA_PROVEEDOR',@Proveedor,NULL,N'QA',N'QA-001',NULL,@Fecha,@D,@Entrada OUTPUT,@Ya OUTPUT;
    THROW 50991,N'El renglón repetido fue admitido.',1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() NOT BETWEEN 50001 AND 50028 AND ERROR_NUMBER() NOT IN (2601,2627) THROW;
END CATCH;
DELETE @D;
INSERT @D VALUES (1,2147483647,5,5,5,NULL,NULL,0,NULL);
BEGIN TRY
    EXEC dbo.usp_Entrada_RegistrarAtomica @Aux,8102,'COMPRA_PROVEEDOR',@Proveedor,NULL,N'QA',N'QA-001',NULL,@Fecha,@D,@Entrada OUTPUT,@Ya OUTPUT;
    THROW 50991,N'Una asociación inexistente fue admitida.',1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER()<>50021 THROW;
END CATCH;
IF EXISTS(SELECT 1 FROM dbo.Entradas WHERE IdUsuarioRegistro=@Aux AND NumeroConfirmacion IN (8101,8102))
    THROW 50991,N'Se guardó una entrada rechazada.',1;
SELECT N'INT-02' Escenario,N'Rechazados renglón duplicado y asociación no autorizada' Resultado;

DELETE @D;
INSERT @D VALUES (1,@Existencia,4,4,4,N'QA-LOTE-1',NULL,0,NULL),
                 (2,@Existencia,6,6,6,N'QA-LOTE-2',@FechaVigente,1,NULL);
EXEC dbo.usp_Entrada_RegistrarAtomica @Aux,8103,'COMPRA_PROVEEDOR',@Proveedor,NULL,N'QA',N'QA-001',NULL,@Fecha,@D,@Entrada OUTPUT,@Ya OUTPUT;
SELECT @Grupo=IdGrupo FROM dbo.GruposExistencia g JOIN dbo.DetallesEntrada d ON d.IdDetalleEntrada=g.IdDetalleEntrada
WHERE d.IdEntrada=@Entrada AND d.Renglon=1;
BEGIN TRY
    UPDATE dbo.GruposExistencia SET IdExistencia=@OtraExistencia WHERE IdGrupo=@Grupo;
    THROW 50991,N'Se aceptó un grupo con existencia distinta de su origen.',1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER()<>547 THROW;
END CATCH;
IF EXISTS(SELECT 1 FROM dbo.fn_GruposDespacho(@Fecha) WHERE IdGrupo=@Grupo AND HabilitadoParaSalida=1)
    THROW 50991,N'Se habilitó un grupo pendiente.',1;
BEGIN TRY
    EXEC dbo.usp_Revision_VerificarVencimiento @Aux,@Grupo,@FechaAnterior,N'Intento de auxiliar';
    THROW 50991,N'El auxiliar verificó el vencimiento.',1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER()<>50110 THROW;
END CATCH;
EXEC dbo.usp_Revision_VerificarVencimiento @Jefe,@Grupo,@FechaAnterior,N'Fecha comprobada; separar de mercadería apta.';
IF EXISTS(SELECT 1 FROM dbo.fn_GruposDespacho(@Fecha) WHERE IdGrupo=@Grupo AND HabilitadoParaSalida=1)
    THROW 50991,N'Se habilitó un grupo vencido.',1;
SELECT N'INT-03' Escenario,@Grupo Grupo,4 StockConservado,N'Bloqueado antes de verificar y después por vencido' Resultado;

DECLARE @GrupoSalida INT=(SELECT TOP 1 g.IdGrupo FROM dbo.GruposExistencia g
    JOIN dbo.fn_GruposDespacho(@Fecha) f ON f.IdGrupo=g.IdGrupo
    WHERE g.IdExistencia=@Existencia AND f.HabilitadoParaSalida=1
    ORDER BY g.Vencimiento,g.FechaRecepcion,g.IdGrupo);
DECLARE @SaldoGrupo DECIMAL(18,3)=(SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida);
EXEC dbo.usp_Revision_RegistrarPerdidaAtomico @Aux,8104,N'QA-ROTURA',1,@Existencia,@GrupoSalida,1,N'Rotura',NULL,@Operacion OUTPUT,@Ya OUTPUT;
IF EXISTS(SELECT 1 FROM dbo.fn_GruposDespacho(@Fecha) WHERE IdGrupo=@GrupoSalida AND HabilitadoParaSalida=1)
    OR @SaldoGrupo<>(SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida)
    THROW 50991,N'La pérdida pendiente debía bloquear sin descontar.',1;
EXEC dbo.usp_Revision_Decidir @Jefe,@Operacion,0,N'Se rechazó en comprobación.';
IF NOT EXISTS(SELECT 1 FROM dbo.fn_GruposDespacho(@Fecha) WHERE IdGrupo=@GrupoSalida AND HabilitadoParaSalida=1)
    THROW 50991,N'El rechazo debía liberar el grupo vigente.',1;

EXEC dbo.usp_Revision_RegistrarPerdidaAtomico @Aux,8105,N'QA-ROTURA-2',1,@Existencia,@GrupoSalida,1,N'Rotura',NULL,@Operacion OUTPUT,@Ya OUTPUT;
EXEC dbo.usp_Revision_Decidir @Jefe,@Operacion,1,N'Pérdida confirmada.';
EXEC dbo.usp_Revision_Decidir @Jefe,@Operacion,1,N'Reintento de la misma decisión.';
IF @SaldoGrupo-1<>(SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida)
    OR 1<>(SELECT COUNT(*) FROM dbo.HistorialOperaciones WHERE IdOperacion=@Operacion AND TipoOperacion='DECISION')
    THROW 50991,N'La pérdida no se aplicó exactamente una vez.',1;
SELECT N'INT-04' Escenario,@GrupoSalida Grupo,@SaldoGrupo Antes,
    (SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida) Despues;

DECLARE @DS dbo.TipoDetalleSalida, @AS dbo.TipoAsignacionSalidaGrupo;
INSERT @DS VALUES (@Existencia,1);
INSERT @AS VALUES (@Existencia,@Grupo,1);
BEGIN TRY
    EXEC dbo.usp_Salida_ConfirmarAtomica @Aux,8106,@Local,N'Receptor QA',N'Chofer QA',N'QA-001',@Fecha,@DS,@AS,@Salida OUTPUT,@Ya OUTPUT;
    THROW 50991,N'La propuesta inválida confirmó la salida.',1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() NOT BETWEEN 50033 AND 50036 THROW;
END CATCH;
DELETE @AS;
INSERT @AS VALUES (@Existencia,@GrupoSalida,1);
DECLARE @AntesSalida DECIMAL(18,3)=(SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida);
BEGIN TRY
    EXEC(N'CREATE TRIGGER dbo.trg_QA_FalloHistorial ON dbo.HistorialOperaciones AFTER INSERT AS
        BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE TipoOperacion=''SALIDA'')
            THROW 50993,N''Fallo de integración simulado al escribir el historial.'',1; END;');
    EXEC dbo.usp_Salida_ConfirmarAtomica @Aux,8107,@Local,N'Receptor QA',N'Chofer QA',N'QA-001',@Fecha,@DS,@AS,@Salida OUTPUT,@Ya OUTPUT;
    THROW 50991,N'El fallo simulado no impidió la salida.',1;
END TRY
BEGIN CATCH
    DROP TRIGGER IF EXISTS dbo.trg_QA_FalloHistorial;
    IF ERROR_NUMBER()<>50993 THROW;
END CATCH;
IF EXISTS(SELECT 1 FROM dbo.Salidas WHERE IdUsuarioRegistro=@Aux AND NumeroConfirmacion IN (8106,8107))
    OR @AntesSalida<>(SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida)
    THROW 50991,N'Una salida fallida cambió el saldo o dejó encabezado.',1;
SET @Salida=NULL;
EXEC dbo.usp_Salida_ConfirmarAtomica @Aux,8108,@Local,N'Receptor QA',N'Chofer QA',N'QA-001',@Fecha,@DS,@AS,@Salida OUTPUT,@Ya OUTPUT;
EXEC dbo.usp_Salida_ConfirmarAtomica @Aux,8108,@Local,N'Receptor QA',N'Chofer QA',N'QA-001',@Fecha,@DS,@AS,@Repeticion OUTPUT,@Ya OUTPUT;
IF @Salida<>@Repeticion OR @Ya<>1 OR @AntesSalida-1<>(SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida)
    THROW 50991,N'La salida no se registró exactamente una vez.',1;
SELECT N'INT-05' Escenario,@Salida Salida,@AntesSalida Antes,
    (SELECT CantidadRegistrada FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoSalida) Despues,
    N'Propuesta inválida y fallo parcial revertidos' Validacion;

DECLARE @Raiz INT,@Hija INT,@Clase INT,@Nombre NVARCHAR(80),@Descripcion NVARCHAR(250);
SELECT TOP 1 @Raiz=r.IdCategoria,@Hija=h.IdCategoria,@Clase=r.IdClasificacion,@Nombre=r.Nombre,@Descripcion=r.Descripcion
FROM dbo.Categorias h JOIN dbo.Categorias r ON r.IdCategoria=h.IdCategoriaSuperior
WHERE r.IdCategoriaSuperior IS NULL AND h.Estado=1 AND r.Estado=1;
BEGIN TRY
    EXEC dbo.usp_Categoria_ModificarAtomico @Jefe,@Raiz,@Nombre,@Descripcion,@Clase,@Hija;
    THROW 50991,N'El ciclo de categoría fue aceptado.',1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER()<>50079 THROW;
END CATCH;
SELECT N'INT-06' Escenario,N'Ciclo de categorías rechazado' Resultado;

DECLARE @Unidad INT=(SELECT IdUnidadMedida FROM dbo.Existencias WHERE IdExistencia=@Existencia);
INSERT dbo.Productos (Codigo,Nombre,Descripcion,PresentacionFisica,IdCategoria,IdTipoConservacion,ControlLote,ControlVencimiento)
SELECT CONCAT('QA-',n.value),CONCAT('QA producto ',n.value),N'Demostración',N'Unidad',p.IdCategoria,p.IdTipoConservacion,0,0
FROM GENERATE_SERIES(1,105) n
CROSS JOIN dbo.Productos p JOIN dbo.Existencias e ON e.IdProducto=p.IdProducto
WHERE e.IdExistencia=@Existencia;
INSERT dbo.Existencias (IdProducto,IdUnidadMedida,IdUbicacion)
SELECT IdProducto,@Unidad,@Ubicacion FROM dbo.Productos WHERE Codigo LIKE 'QA-%';

CREATE TABLE #Stock(TotalFilas INT, IdExistencia INT, IdProducto INT,CodigoProducto NVARCHAR(30),
    NombreProducto NVARCHAR(120),IdUnidadMedida INT,UnidadControl NVARCHAR(15),Dimension VARCHAR(15),
    FactorBase DECIMAL(18,9),DecimalesPermitidos TINYINT,IdUbicacion INT,CodigoUbicacion NVARCHAR(30),
    NombreUbicacion NVARCHAR(80),Registrada DECIMAL(38,3),Habilitada DECIMAL(38,3));
INSERT #Stock EXEC dbo.usp_Stock_ConsultarExistencias @Pagina=1,@TamanoPagina=100;
DECLARE @Total INT=(SELECT MAX(TotalFilas) FROM #Stock), @Pag1 INT=(SELECT COUNT(*) FROM #Stock);
INSERT #Stock EXEC dbo.usp_Stock_ConsultarExistencias @Pagina=2,@TamanoPagina=100;
IF @Pag1<>100 OR @Total<=100 OR @Total<>(SELECT COUNT(DISTINCT IdExistencia) FROM #Stock)
    THROW 50991,N'La paginación no cubrió todas las existencias.',1;
SELECT N'INT-07' Escenario,@Pag1 Pagina1,@Total-@Pag1 Pagina2,@Total Total;
EXEC dbo.usp_Revision_RegistrarAjusteAtomico @Aux,8109,N'QA-INVENTARIO',1,@Existencia,'AUMENTO',NULL,2,
    N'Conteo de integración',N'QA-AUMENTO',NULL,1,@Fecha,@Operacion OUTPUT,@Ya OUTPUT;
IF EXISTS (SELECT 1 FROM dbo.GruposExistencia WHERE IdOperacionAumento=@Operacion)
    THROW 50991,N'El ajuste de aumento impactó el saldo antes de autorizarse.',1;
EXEC dbo.usp_Revision_Decidir @Jefe,@Operacion,1,N'Aumento confirmado.';
SELECT @Grupo=IdGrupo FROM dbo.GruposExistencia WHERE IdOperacionAumento=@Operacion AND CantidadRegistrada=2;
IF @Grupo IS NULL OR EXISTS(SELECT 1 FROM dbo.fn_GruposDespacho(@Fecha) WHERE IdGrupo=@Grupo AND HabilitadoParaSalida=1)
    THROW 50991,N'El aumento debía crear un grupo pendiente de vencimiento.',1;
EXEC dbo.usp_Revision_VerificarVencimiento @Jefe,@Grupo,@FechaVigente,N'Fecha vigente verificada.';
IF NOT EXISTS (SELECT 1 FROM dbo.fn_GruposDespacho(@Fecha) WHERE IdGrupo=@Grupo AND HabilitadoParaSalida=1)
    THROW 50991,N'El grupo vigente debía quedar habilitado.',1;
DECLARE @SaldoFinal DECIMAL(18,3)=(SELECT SUM(CantidadRegistrada) FROM dbo.GruposExistencia WHERE IdExistencia=@Existencia);
IF @SaldoFinal <> @SaldoInicial+10-1-1+2
    THROW 50991,N'El saldo final no concilia con los movimientos.',1;
SELECT N'INT-08' Escenario,@Grupo Grupo,@SaldoInicial SaldoInicial,10 Recepcion,1 Perdida,1 Salida,
    2 Ajuste,@SaldoFinal SaldoFinal,N'Aumento autorizado y vencimiento vigente verificado' Resultado;

DECLARE @ExistenciaFifo INT=(SELECT a.IdExistencia FROM dbo.vw_ExistenciasActivas a
    JOIN dbo.Productos p ON p.IdProducto=a.IdProducto WHERE p.Codigo='QA-1');
DECLARE @RegistroFifo DATETIME=DATEADD(DAY,-2,GETDATE()), @GrupoFifo INT;
DELETE @D;
INSERT @D VALUES (1,@ExistenciaFifo,3,3,3,NULL,NULL,0,NULL),(2,@ExistenciaFifo,4,4,4,NULL,NULL,0,NULL);
EXEC dbo.usp_Entrada_RegistrarAtomica @Aux,8110,'COMPRA_PROVEEDOR',@Proveedor,NULL,N'QA',N'QA-001',NULL,@Fecha,@D,@Entrada OUTPUT,@Ya OUTPUT;
SELECT @GrupoFifo=g.IdGrupo FROM dbo.GruposExistencia g JOIN dbo.DetallesEntrada d ON d.IdDetalleEntrada=g.IdDetalleEntrada
WHERE d.IdEntrada=@Entrada AND d.Renglon=2;
UPDATE dbo.GruposExistencia SET FechaRecepcion=@RegistroFifo WHERE IdGrupo=@GrupoFifo;
DELETE @DS;
DELETE @AS;
INSERT @DS VALUES (@ExistenciaFifo,1);
INSERT @AS VALUES (@ExistenciaFifo,@GrupoFifo,1);
EXEC dbo.usp_Salida_ConfirmarAtomica @Aux,8111,@Local,N'Receptor QA',N'Chofer QA',N'QA-001',@Fecha,@DS,@AS,@Salida OUTPUT,@Ya OUTPUT;
IF NOT EXISTS (SELECT 1 FROM dbo.GruposExistencia WHERE IdGrupo=@GrupoFifo AND CantidadRegistrada=3)
    THROW 50991,N'FIFO no priorizó el grupo de recepción más antigua.',1;
SELECT N'INT-09' Escenario,@GrupoFifo Grupo,4 Antes,3 Despues,N'FIFO priorizó la recepción más antigua' Resultado;
GO
