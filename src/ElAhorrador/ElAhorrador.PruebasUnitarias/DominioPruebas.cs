using System;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;

namespace ElAhorrador.PruebasUnitarias
{
    internal static class DominioPruebas
    {
        public static void CP05_UnidadMedida_ValidaPrecisionYFormato()
        {
            Verificador.EsVerdadero(UnidadMedida.EsPrecisionValida(5m, 0), "La unidad entera debe aceptar 5.");
            Verificador.EsFalso(UnidadMedida.EsPrecisionValida(5.25m, 0), "La unidad entera debe rechazar 5.25.");
            Verificador.EsVerdadero(UnidadMedida.EsPrecisionValida(2.125m, 3), "Masa/volumen debe aceptar hasta 3 decimales.");
            Verificador.EsFalso(UnidadMedida.EsPrecisionValida(2.1254m, 3), "Masa/volumen debe rechazar 4 decimales.");
            Verificador.SonIguales("5", UnidadMedida.FormatearCantidad(5.000m, 0), "Formato entero incorrecto.");
            Verificador.SonIguales("2.125", UnidadMedida.FormatearCantidad(2.125m, 3), "Formato decimal incorrecto.");
        }

        public static void CP06_Producto_ValidaCompatibilidadUbicacion()
        {
            var lejia = new Producto
            {
                IdClasificacion = 4,
                NombreClasificacion = "Limpieza del hogar",
                RequiereAislamiento = true,
                IdTipoConservacion = 1,
                NombreConservacion = "Seco"
            };

            var secAlimentos = new Ubicacion
            {
                Codigo = "SEC-01",
                NombreZona = "Productos secos",
                IdClasificacionZona = 1,
                NombreClasificacionZona = "Alimentos",
                RequiereAislamientoZona = false,
                IdTipoConservacion = 1,
                NombreConservacion = "Seco",
                Estado = true
            };

            var limAislada = new Ubicacion
            {
                Codigo = "LIM-01",
                NombreZona = "Limpieza del hogar",
                IdClasificacionZona = 4,
                NombreClasificacionZona = "Limpieza del hogar",
                RequiereAislamientoZona = true,
                IdTipoConservacion = 1,
                NombreConservacion = "Seco",
                Estado = true
            };

            Verificador.EsFalso(lejia.ValidarCompatibilidadUbicacion(secAlimentos).EsValida, "Un producto de limpieza no debe admitirse en ubicación de alimentos.");
            Verificador.EsVerdadero(lejia.ValidarCompatibilidadUbicacion(limAislada).EsValida, "El producto de limpieza debe admitirse en LIM-01.");
        }

        public static void CP07_DetalleEntrada_AdmiteFaltanteTotal()
        {
            var detalle = new DetalleEntrada
            {
                Renglon = 1,
                IdExistencia = 1,
                CantidadEsperada = 5m,
                CantidadRecibida = 0m,
                CantidadAceptada = 0m
            };

            Verificador.EsVerdadero(detalle.ValidarCantidades(0).EsValido, "RN-08 debe admitir faltante total (Recibida = 0).");
            Verificador.SonIguales(5m, detalle.CalcularFaltante(), "El faltante debe ser igual a la cantidad esperada.");
            Verificador.SonIguales(0m, detalle.CalcularNoAceptada(), "No debe haber cantidad no aceptada cuando Recibida = 0.");
            Verificador.SonIguales(ResultadoVerificacion.ConIncidencia, detalle.DeterminarResultadoVerificacion(), "El resultado debe ser ConIncidencia.");
        }

        public static void CP08_DetalleEntrada_CalculaIncidenciasYValidaLimites()
        {
            var valido = new DetalleEntrada
            {
                CantidadEsperada = 10m,
                CantidadRecibida = 8m,
                CantidadAceptada = 6m
            };

            var invalido = new DetalleEntrada
            {
                CantidadEsperada = 5m,
                CantidadRecibida = 5m,
                CantidadAceptada = 6m
            };

            Verificador.EsVerdadero(valido.ValidarCantidades(0).EsValido, "Las cantidades 10/8/6 deben ser válidas.");
            Verificador.SonIguales(2m, valido.CalcularFaltante(), "Faltante esperado: 2.");
            Verificador.SonIguales(2m, valido.CalcularNoAceptada(), "No aceptada esperada: 2.");
            Verificador.EsFalso(invalido.ValidarCantidades(0).EsValido, "Aceptada mayor que recibida debe rechazarse.");
        }

        public static void CP09_GrupoExistencia_EvaluaCondicionesDespacho()
        {
            var corte = new DateOnly(2026, 12, 4);

            var vigenteHoy = new GrupoExistencia
            {
                CantidadRegistrada = 10m,
                Vencimiento = corte,
                EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado,
                TieneRevisionPendiente = false
            };

            var vencido = new GrupoExistencia
            {
                CantidadRegistrada = 10m,
                Vencimiento = new DateOnly(2026, 12, 3),
                EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado
            };

            var vencPendiente = new GrupoExistencia
            {
                CantidadRegistrada = 10m,
                EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Pendiente
            };

            var enRevision = new GrupoExistencia
            {
                CantidadRegistrada = 10m,
                Vencimiento = new DateOnly(2027, 1, 10),
                EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado,
                TieneRevisionPendiente = true
            };

            Verificador.EsVerdadero(vigenteHoy.PuedeDespacharse(corte), "El grupo vigente hasta el día de corte debe poder despacharse.");
            Verificador.EsFalso(vencido.PuedeDespacharse(corte), "Un grupo vencido no debe despacharse.");
            Verificador.EsVerdadero(vencido.EstaVencido(corte), "EstaVencido debe retornar true para fecha anterior.");
            Verificador.EsFalso(vencPendiente.PuedeDespacharse(corte), "Un grupo con vencimiento pendiente no debe despacharse.");
            Verificador.EsFalso(enRevision.PuedeDespacharse(corte), "Un grupo en revisión pendiente no debe despacharse.");
            Verificador.Contiene(enRevision.ObtenerCondicionDespacho(corte), "revisión", "La condición debe indicar revisión pendiente.");
        }

        public static void CP10_OperacionRevisable_NormalizaReferenciaOrigen()
        {
            string norm1 = OperacionRevisable.NormalizarReferenciaOrigen(" ver-2026 - 014 ");
            string norm2 = OperacionRevisable.NormalizarReferenciaOrigen("VER2026014");

            Verificador.SonIguales("VER2026014", norm1, "La normalización debe quitar espacios, guiones y pasar a mayúsculas.");
            Verificador.SonIguales(norm1, norm2, "Ambas referencias deben normalizar al mismo valor.");
        }

        public static void CP11_AjusteInventario_ValidaDireccionYVencimiento()
        {
            var corte = new DateOnly(2026, 12, 4);

            var disminucionSinGrupo = new AjusteInventario
            {
                ReferenciaOrigen = "VER-01",
                RenglonOrigen = 1,
                IdExistencia = 1,
                Direccion = DireccionAjuste.Disminucion,
                IdGrupoAfectado = null,
                Cantidad = 2m,
                Motivo = "Diferencia en verificación"
            };

            var aumentoVencido = new AjusteInventario
            {
                ReferenciaOrigen = "VER-02",
                RenglonOrigen = 1,
                IdExistencia = 1,
                Direccion = DireccionAjuste.Aumento,
                Cantidad = 2m,
                Motivo = "Sobrante",
                VencimientoNuevoGrupo = new DateOnly(2026, 12, 1),
                VencimientoPendiente = false
            };

            var aumentoPendiente = new AjusteInventario
            {
                ReferenciaOrigen = "VER-03",
                RenglonOrigen = 1,
                IdExistencia = 1,
                Direccion = DireccionAjuste.Aumento,
                Cantidad = 2m,
                Motivo = "Sobrante por verificar",
                VencimientoPendiente = true
            };

            Verificador.EsFalso(disminucionSinGrupo.ValidarRegistro(0, true, corte).EsValida, "Una disminución sin grupo debe ser rechazada.");
            Verificador.EsFalso(aumentoVencido.ValidarRegistro(0, true, corte).EsValida, "Un aumento con fecha vencida debe ser rechazado.");
            Verificador.EsVerdadero(aumentoPendiente.ValidarRegistro(0, true, corte).EsValida, "Un aumento con vencimiento pendiente debe admitirse.");
        }

        public static void CP12_PerdidaYConversorEnumeraciones_ValidanCorrectamente()
        {
            var perdidaInvalida = new Perdida
            {
                ReferenciaOrigen = "PER-01",
                RenglonOrigen = 1,
                IdExistencia = 1,
                IdGrupoAfectado = 501,
                Cantidad = 1m,
                TipoPerdida = "   "
            };

            var perdidaValida = new Perdida
            {
                ReferenciaOrigen = "PER-02",
                RenglonOrigen = 1,
                IdExistencia = 1,
                IdGrupoAfectado = 501,
                Cantidad = 2m,
                TipoPerdida = "Deterioro"
            };

            Verificador.EsFalso(perdidaInvalida.ValidarRegistro(0).EsValida, "Una pérdida sin tipo debe ser rechazada.");
            Verificador.EsVerdadero(perdidaValida.ValidarRegistro(0).EsValida, "Una pérdida completa debe ser aceptada.");
            Verificador.SonIguales("JEFE_ALMACEN", ConversorEnumeraciones.ASql(RolUsuario.JefeAlmacen), "Conversión de Jefe a SQL incorrecta.");
            Verificador.SonIguales(RolUsuario.AuxiliarAlmacen, ConversorEnumeraciones.ARolUsuario("AUXILIAR_ALMACEN"), "Conversión de SQL a Auxiliar incorrecta.");
        }
    }
}
