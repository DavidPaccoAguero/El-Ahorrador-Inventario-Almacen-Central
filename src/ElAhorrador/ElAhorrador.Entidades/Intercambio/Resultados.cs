using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Dominio;

namespace ElAhorrador.Entidades.Intercambio
{
    public class ResultadoSaludSistema
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string BaseDatos { get; set; } = string.Empty;
        public int UsuariosActivos { get; set; }
        public int ProductosActivos { get; set; }
        public int GruposConStock { get; set; }
    }

    public class ResultadoSesion
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public Usuario? Usuario { get; set; }
    }

    public class ResultadoRegistro
    {
        public bool Exito { get; set; }
        public bool YaExistia { get; set; }
        public int IdGenerado { get; set; }
        public string CodigoFormateado { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;

        public static ResultadoRegistro Ok(int id, string codigo, string mensaje, bool yaExistia = false) =>
            new()
            {
                Exito = true,
                YaExistia = yaExistia,
                IdGenerado = id,
                CodigoFormateado = codigo,
                Mensaje = mensaje
            };

        public static ResultadoRegistro Fallo(string mensaje) =>
            new()
            {
                Exito = false,
                Mensaje = mensaje
            };
    }

    public class ResultadoEquivalencia
    {
        public bool Exito { get; set; }
        public decimal CantidadOrigen { get; set; }
        public string SimboloOrigen { get; set; } = string.Empty;
        public decimal CantidadConvertida { get; set; }
        public string SimboloDestino { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
    }
}
