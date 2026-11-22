using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;

namespace ElAhorrador.Seguridad
{
    public sealed class Sesion
    {
        public int IdUsuario { get; }
        public string NombreUsuario { get; }
        public string NombreCompleto { get; }
        public RolUsuario Rol { get; }
        public DateTime IniciadaEn { get; }
        public bool EstaActiva { get; private set; }

        public bool EsJefe => EstaActiva && Rol == RolUsuario.JefeAlmacen;
        public string RolDescripcion => ConversorEnumeraciones.ATextoVisible(Rol);

        private Sesion(Usuario usuario)
        {
            IdUsuario = usuario.IdUsuario;
            NombreUsuario = usuario.NombreUsuario;
            NombreCompleto = usuario.NombreCompleto;
            Rol = usuario.Rol;
            IniciadaEn = DateTime.Now;
            EstaActiva = true;
        }

        public static Sesion IniciarDesde(Usuario usuario)
        {
            if (usuario == null || !usuario.ValidarEstado())
            {
                throw new InvalidOperationException("No se puede iniciar sesión con una cuenta inactiva o inválida.");
            }

            return new Sesion(usuario);
        }

        public void Cerrar()
        {
            EstaActiva = false;
        }

        public bool TienePermisoOperativo() => EstaActiva && IdUsuario > 0;

        public bool TienePermisoJefe() => EstaActiva && IdUsuario > 0 && Rol == RolUsuario.JefeAlmacen;
    }
}
