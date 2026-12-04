using System;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio.Servicios;
using ElAhorrador.PruebasUnitarias.Dobles;

namespace ElAhorrador.PruebasUnitarias
{
    internal static class AccesoDatosPruebas
    {
        public static void CP29_ServicioSistema_VerificaSaludConectadaYConFallo()
        {
            var repoDoble = new RepositorioSistemaDoble();
            var servicio = new ServicioSistema(repoDoble);

            ResultadoSaludSistema ok = servicio.VerificarSalud();
            Verificador.EsVerdadero(ok.Exito, "VerificarSalud debe retornar Exito = true cuando la base responde.");
            Verificador.SonIguales("ElAhorrador", ok.BaseDatos, "Debe conservar el nombre de la base de datos.");

            repoDoble.Respuesta = new ResultadoSaludSistema
            {
                Exito = false,
                Mensaje = "No se pudo conectar con SQL Server."
            };

            ResultadoSaludSistema fallo = servicio.VerificarSalud();
            Verificador.EsFalso(fallo.Exito, "VerificarSalud debe propagar Exito = false ante error de conexión.");
            Verificador.Contiene(fallo.Mensaje, "SQL Server", "Debe conservar el mensaje controlado de error.");
        }

        public static void CP30_Infraestructura_TraduceErroresSinFugaYConservaCadena()
        {
            const string cadenaPrueba = @"Server=(localdb)\MSSQLLocalDB;Database=ElAhorrador_Test;Integrated Security=True;";
            var conexion = new ConexionSql(cadenaPrueba);

            string mensajeUsuario = ManejadorErroresSql.TraducirMensaje(
                new InvalidOperationException("Detalle interno secreto: SELECT * FROM Usuarios"),
                "PruebaUnitaria");

            Verificador.SonIguales(cadenaPrueba, conexion.CadenaConexion, "ConexionSql debe conservar la cadena configurada.");
            Verificador.NoContiene(mensajeUsuario, "SELECT", "El mensaje traducido no debe exponer sentencias SQL.");
            Verificador.NoContiene(mensajeUsuario, "secreto", "El mensaje traducido no debe exponer detalles técnicos internos.");
        }
    }
}
