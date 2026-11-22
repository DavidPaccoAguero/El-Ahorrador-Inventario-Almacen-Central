using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades.Dominio
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public RolUsuario Rol { get; set; }
        public byte[] ContrasenaHash { get; set; } = Array.Empty<byte>();
        public byte[] SalContrasena { get; set; } = Array.Empty<byte>();
        public int Iteraciones { get; set; }
        public bool Estado { get; set; }

        public bool EsJefe => Rol == RolUsuario.JefeAlmacen;
        public string RolDescripcion => ConversorEnumeraciones.ATextoVisible(Rol);

        public bool ValidarEstado() => Estado;
    }
}
