using System;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Seguridad;

namespace ElAhorrador.PruebasUnitarias
{
    internal static class SeguridadPruebas
    {
        public static void CP01_Criptografia_CrearYVerificarContrasenaValida()
        {
            (byte[] hash, byte[] sal, int iteraciones) = CriptografiaContrasena.CrearVerificador("Admin123*");

            Verificador.SonIguales(32, hash.Length, "El hash PBKDF2 debe tener 32 bytes.");
            Verificador.SonIguales(32, sal.Length, "La sal aleatoria debe tener 32 bytes.");
            Verificador.EsVerdadero(iteraciones >= CriptografiaContrasena.IteracionesMinimas, "Las iteraciones deben ser al menos 600 000.");
            Verificador.EsVerdadero(CriptografiaContrasena.Verificar("Admin123*", hash, sal, iteraciones), "La verificación con la clave correcta debe retornar true.");
        }

        public static void CP02_Criptografia_RechazaClaveIncorrectaEIteracionesInsuficientes()
        {
            (byte[] hash, byte[] sal, int iteraciones) = CriptografiaContrasena.CrearVerificador("Admin123*");

            Verificador.EsFalso(CriptografiaContrasena.Verificar("OtraClave1*", hash, sal, iteraciones), "Una clave incorrecta debe retornar false.");

            bool lanzoExcepcion = false;
            try
            {
                CriptografiaContrasena.CrearVerificador("Admin123*", 100_000);
            }
            catch (ArgumentOutOfRangeException)
            {
                lanzoExcepcion = true;
            }

            Verificador.EsVerdadero(lanzoExcepcion, "Iteraciones menores a 600 000 deben lanzar ArgumentOutOfRangeException.");
        }

        public static void CP03_Sesion_IniciarDesdeValidaEstadoYRol()
        {
            var jefe = new Usuario
            {
                IdUsuario = 1,
                NombreUsuario = "d.pacco",
                NombreCompleto = "David Pacco",
                Rol = RolUsuario.JefeAlmacen,
                Estado = true
            };

            var inactivo = new Usuario
            {
                IdUsuario = 2,
                NombreUsuario = "aux.inactivo",
                NombreCompleto = "Usuario Inactivo",
                Rol = RolUsuario.AuxiliarAlmacen,
                Estado = false
            };

            Sesion sesion = Sesion.IniciarDesde(jefe);

            Verificador.EsVerdadero(sesion.EstaActiva, "La sesión iniciada debe estar activa.");
            Verificador.EsVerdadero(sesion.EsJefe, "La sesión debe reconocer el rol Jefe.");
            Verificador.EsVerdadero(sesion.TienePermisoJefe(), "El Jefe debe tener permiso administrativo.");
            Verificador.EsVerdadero(sesion.TienePermisoOperativo(), "El Jefe debe conservar permiso operativo.");

            bool rechazoInactivo = false;
            try
            {
                Sesion.IniciarDesde(inactivo);
            }
            catch (InvalidOperationException)
            {
                rechazoInactivo = true;
            }

            Verificador.EsVerdadero(rechazoInactivo, "Una cuenta inactiva no debe poder abrir sesión.");
        }

        public static void CP04_Sesion_CerrarRevocaPermisos()
        {
            var auxiliar = new Usuario
            {
                IdUsuario = 2,
                NombreUsuario = "e.buendia",
                NombreCompleto = "Erick Buendia",
                Rol = RolUsuario.AuxiliarAlmacen,
                Estado = true
            };

            Sesion sesion = Sesion.IniciarDesde(auxiliar);
            Verificador.EsVerdadero(sesion.TienePermisoOperativo(), "El auxiliar activo debe tener permiso operativo.");
            Verificador.EsFalso(sesion.TienePermisoJefe(), "El auxiliar no debe tener permiso de Jefe.");

            sesion.Cerrar();

            Verificador.EsFalso(sesion.EstaActiva, "Al cerrar sesión EstaActiva debe pasar a false.");
            Verificador.EsFalso(sesion.TienePermisoOperativo(), "Tras cerrar sesión no debe tener permiso operativo.");
            Verificador.EsFalso(sesion.TienePermisoJefe(), "Tras cerrar sesión no debe tener permiso de Jefe.");
        }
    }
}
