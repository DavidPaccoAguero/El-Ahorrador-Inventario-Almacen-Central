using System;

namespace ElAhorrador.PruebasUnitarias
{
    internal static class Program
    {
        private static int Main()
        {
            Console.Title = "Pruebas El Ahorrador";
            Console.WriteLine("======================================================================");
            Console.WriteLine("  PRUEBAS EL AHORRADOR");
            Console.WriteLine("  Pruebas unitarias · 30 casos (CP-01 a CP-30)");
            Console.WriteLine("======================================================================");

            var ejecutor = new EjecutorPruebas();

            ejecutor.ImprimirSeccion("1. Seguridad (CP-01 a CP-04)");
            ejecutor.Ejecutar("CP-01", "CriptografiaContrasena crea y verifica PBKDF2 (600 000 iteraciones)", SeguridadPruebas.CP01_Criptografia_CrearYVerificarContrasenaValida);
            ejecutor.Ejecutar("CP-02", "CriptografiaContrasena rechaza clave errónea e iteraciones bajas", SeguridadPruebas.CP02_Criptografia_RechazaClaveIncorrectaEIteracionesInsuficientes);
            ejecutor.Ejecutar("CP-03", "Sesion.IniciarDesde permite cuenta activa y rechaza inactiva", SeguridadPruebas.CP03_Sesion_IniciarDesdeValidaEstadoYRol);
            ejecutor.Ejecutar("CP-04", "Sesion.Cerrar revoca permisos operativos y de Jefe", SeguridadPruebas.CP04_Sesion_CerrarRevocaPermisos);

            ejecutor.ImprimirSeccion("2. Dominio y Reglas de Negocio (CP-05 a CP-12)");
            ejecutor.Ejecutar("CP-05", "UnidadMedida valida precisión entera (0) y masa/volumen (3)", DominioPruebas.CP05_UnidadMedida_ValidaPrecisionYFormato);
            ejecutor.Ejecutar("CP-06", "Producto valida aislamiento sanitario y conservación (RN-07)", DominioPruebas.CP06_Producto_ValidaCompatibilidadUbicacion);
            ejecutor.Ejecutar("CP-07", "DetalleEntrada admite faltante total (RN-08: Recibida = 0)", DominioPruebas.CP07_DetalleEntrada_AdmiteFaltanteTotal);
            ejecutor.Ejecutar("CP-08", "DetalleEntrada calcula faltantes, no aceptadas y límites", DominioPruebas.CP08_DetalleEntrada_CalculaIncidenciasYValidaLimites);
            ejecutor.Ejecutar("CP-09", "GrupoExistencia evalúa vigencia y bloqueos de despacho", DominioPruebas.CP09_GrupoExistencia_EvaluaCondicionesDespacho);
            ejecutor.Ejecutar("CP-10", "OperacionRevisable normaliza ReferenciaOrigen (RN-10)", DominioPruebas.CP10_OperacionRevisable_NormalizaReferenciaOrigen);
            ejecutor.Ejecutar("CP-11", "AjusteInventario valida grupo en disminución y fecha en aumento", DominioPruebas.CP11_AjusteInventario_ValidaDireccionYVencimiento);
            ejecutor.Ejecutar("CP-12", "Perdida valida tipo obligatorio y ConversorEnumeraciones", DominioPruebas.CP12_PerdidaYConversorEnumeraciones_ValidanCorrectamente);

            ejecutor.ImprimirSeccion("3. Motor de Rotación FEFO / FIFO (CP-13 a CP-16)");
            ejecutor.Ejecutar("CP-13", "SelectorRotacion aplica FEFO por vencimiento más próximo", SelectorRotacionPruebas.CP13_SelectorRotacion_AplicaFefo);
            ejecutor.Ejecutar("CP-14", "SelectorRotacion aplica FIFO y desempata por menor IdGrupo", SelectorRotacionPruebas.CP14_SelectorRotacion_AplicaFifoConDesempate);
            ejecutor.Ejecutar("CP-15", "SelectorRotacion excluye grupos vencidos o en revisión", SelectorRotacionPruebas.CP15_SelectorRotacion_ExcluyeGruposNoHabilitados);
            ejecutor.Ejecutar("CP-16", "SelectorRotacion rechaza stock insuficiente y exceso de decimales", SelectorRotacionPruebas.CP16_SelectorRotacion_RechazaStockInsuficienteYExcesoDecimales);

            ejecutor.ImprimirSeccion("4. Servicios de Negocio (CP-17 a CP-28)");
            ejecutor.Ejecutar("CP-17", "ServicioUsuarios autentica cuenta activa y limpia hash/sal", ServiciosPruebas.CP17_ServicioUsuarios_InicioExitosoYLimpiaMemoria);
            ejecutor.Ejecutar("CP-18", "ServicioUsuarios rechaza inexistente, inactiva y clave errónea", ServiciosPruebas.CP18_ServicioUsuarios_RechazaAccesosInvalidos);
            ejecutor.Ejecutar("CP-19", "ServicioCatalogos valida rol Jefe y compatibilidad física", ServiciosPruebas.CP19_ServicioCatalogos_ValidaPermisoYCompatibilidadProducto);
            ejecutor.Ejecutar("CP-20", "ServicioCatalogos impide ciclos directos, indirectos y distinta clasificación", ServiciosPruebas.CP20_ServicioCatalogos_ImpideCiclosDirectosEIndirectosYHerenciaInvalida);
            ejecutor.Ejecutar("CP-21", "ServicioInventario valida entradas y equivalencias informativas", ServiciosPruebas.CP21_ServicioInventario_ValidaEntradasYEquivalencias);
            ejecutor.Ejecutar("CP-22", "ServicioInventario.ConfirmarSalida rechaza asignaciones inválidas", ServiciosPruebas.CP22_ServicioInventario_ConfirmarSalidaRechazaAsignacionesInvalidas);
            ejecutor.Ejecutar("CP-23", "ServicioRevisionInventario normaliza referencia y exige sesión", ServiciosPruebas.CP23_ServicioRevisionInventario_NormalizaReferenciaYValidaSesion);
            ejecutor.Ejecutar("CP-24", "ServicioAdministracion valida rol y observación en Decidir/Verificar", ServiciosPruebas.CP24_ServicioAdministracion_ValidaDecisionYVerificacion);
            ejecutor.Ejecutar("CP-25", "ServicioAdministracion.Historial rechaza rango de fechas invertido", ServiciosPruebas.CP25_ServicioAdministracion_HistorialValidaRangoFechas);
            ejecutor.Ejecutar("CP-26", "ServicioAdministracion.GuardarCuenta valida rol antes de campos y deriva hash", ServiciosPruebas.CP26_ServicioAdministracion_GuardarCuentaValidaRolPrimeroYDerivaHash);
            ejecutor.Ejecutar("CP-27", "ServicioAdministracion.GuardarZona exige conservación en zona activa", ServiciosPruebas.CP27_ServicioAdministracion_GuardarZonaExigeConservacionEnZonaActiva);
            ejecutor.Ejecutar("CP-28", "ServicioAdministracion.GuardarUnidad valida dimensión y factor", ServiciosPruebas.CP28_ServicioAdministracion_GuardarUnidadValidaDimensionYFactor);

            ejecutor.ImprimirSeccion("5. Acceso a Datos y Sistema (CP-29 a CP-30)");
            ejecutor.Ejecutar("CP-29", "ServicioSistema verifica salud conectada y propaga fallo de conexión", AccesoDatosPruebas.CP29_ServicioSistema_VerificaSaludConectadaYConFallo);
            ejecutor.Ejecutar("CP-30", "ManejadorErroresSql oculta fallos internos y ConexionSql conserva cadena", AccesoDatosPruebas.CP30_Infraestructura_TraduceErroresSinFugaYConservaCadena);

            ejecutor.ImprimirResumen();

            if (!Console.IsInputRedirected)
            {
                Console.WriteLine();
                Console.Write("Presione una tecla para cerrar esta ventana...");
                Console.ReadKey(true);
            }

            return ejecutor.CodigosFallidos.Count == 0 ? 0 : 1;
        }
    }
}
