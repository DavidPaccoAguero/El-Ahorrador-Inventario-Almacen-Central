using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Negocio.Servicios
{
    public sealed class ServicioUsuarios
    {
        private readonly IRepositorioUsuarios _repositorio;

        public ServicioUsuarios(IRepositorioUsuarios repositorio)
        {
            _repositorio = repositorio;
        }

        public ResultadoSesion IniciarSesion(string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(contrasena))
            {
                return new ResultadoSesion
                {
                    Exito = false,
                    Mensaje = "Ingrese su nombre de usuario y contraseña."
                };
            }

            string usuarioLimpio = nombreUsuario.Trim();
            if (usuarioLimpio.Length > 40)
            {
                return new ResultadoSesion
                {
                    Exito = false,
                    Mensaje = "El nombre de usuario supera la longitud máxima permitida."
                };
            }

            try
            {
                Usuario? usuario = _repositorio.ObtenerPorNombreUsuario(usuarioLimpio);
                if (usuario == null)
                {
                    return new ResultadoSesion
                    {
                        Exito = false,
                        Mensaje = "Usuario o contraseña incorrectos."
                    };
                }

                if (!usuario.ValidarEstado())
                {
                    return new ResultadoSesion
                    {
                        Exito = false,
                        Mensaje = "La cuenta de usuario se encuentra inactiva."
                    };
                }

                bool valida = CriptografiaContrasena.Verificar(
                    contrasena,
                    usuario.ContrasenaHash,
                    usuario.SalContrasena,
                    usuario.Iteraciones);

                // Limpia los bytes del hash y la sal en memoria tras la verificación.
                Array.Clear(usuario.ContrasenaHash);
                Array.Clear(usuario.SalContrasena);

                if (!valida)
                {
                    return new ResultadoSesion
                    {
                        Exito = false,
                        Mensaje = "Usuario o contraseña incorrectos."
                    };
                }

                return new ResultadoSesion
                {
                    Exito = true,
                    Usuario = usuario,
                    Mensaje = $"Bienvenido, {usuario.NombreCompleto}."
                };
            }
            catch (Exception ex)
            {
                return new ResultadoSesion
                {
                    Exito = false,
                    Mensaje = ManejadorErroresSql.TraducirMensaje(ex, nameof(IniciarSesion))
                };
            }
        }
    }
}
