using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades.Dominio
{
    public class Clasificacion
    {
        public int IdClasificacion { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public bool RequiereAislamiento { get; set; }
        public bool Estado { get; set; }

        public string EtiquetaCombo => RequiereAislamiento ? $"{Nombre} (aislada)" : Nombre;
    }

    public class TipoConservacion
    {
        public int IdTipoConservacion { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public bool Estado { get; set; }

        public string EtiquetaCombo => Nombre;
    }

    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int IdClasificacion { get; set; }
        public string CodigoClasificacion { get; set; } = string.Empty;
        public string NombreClasificacion { get; set; } = string.Empty;
        public bool RequiereAislamiento { get; set; }
        public int? IdCategoriaSuperior { get; set; }
        public string? NombreCategoriaSuperior { get; set; }
        public bool Estado { get; set; }

        public string EtiquetaCombo =>
            string.IsNullOrWhiteSpace(NombreCategoriaSuperior)
                ? Nombre
                : $"{NombreCategoriaSuperior} > {Nombre}";

        public string CategoriaSuperiorTexto =>
            string.IsNullOrWhiteSpace(NombreCategoriaSuperior)
                ? "—"
                : NombreCategoriaSuperior;

        public string EstadoTexto => Estado ? "Activo" : "Inactivo";
    }

    public class UnidadMedida
    {
        public int IdUnidadMedida { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Simbolo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DimensionMedida Dimension { get; set; }
        public decimal? FactorBase { get; set; }
        public bool HabilitadaControlStock { get; set; }
        public byte? DecimalesPermitidos { get; set; }
        public bool Estado { get; set; }

        public bool AdmiteEquivalencia =>
            (Dimension == DimensionMedida.Masa || Dimension == DimensionMedida.Volumen)
            && FactorBase.HasValue
            && FactorBase.Value > 0m;

        public string EtiquetaCombo => $"{Nombre} ({Simbolo})";

        public bool EsPrecisionValida(decimal cantidad)
        {
            byte decimales = DecimalesPermitidos ?? 0;
            return EsPrecisionValida(cantidad, decimales);
        }

        public static bool EsPrecisionValida(decimal cantidad, byte decimalesPermitidos)
        {
            if (decimalesPermitidos == 0)
            {
                return cantidad == decimal.Truncate(cantidad);
            }

            return decimal.Round(cantidad, decimalesPermitidos) == cantidad;
        }

        public static string FormatearCantidad(decimal cantidad, byte decimalesPermitidos)
        {
            if (decimalesPermitidos == 0)
            {
                return decimal.Truncate(cantidad).ToString("0");
            }

            return cantidad.ToString("0.###");
        }
    }

    public class Ubicacion
    {
        public int IdUbicacion { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int IdZona { get; set; }
        public string NombreZona { get; set; } = string.Empty;
        public int IdClasificacionZona { get; set; }
        public string CodigoClasificacionZona { get; set; } = string.Empty;
        public string NombreClasificacionZona { get; set; } = string.Empty;
        public bool RequiereAislamientoZona { get; set; }
        public int IdTipoConservacion { get; set; }
        public string CodigoConservacion { get; set; } = string.Empty;
        public string NombreConservacion { get; set; } = string.Empty;
        public bool Estado { get; set; }

        public string EtiquetaCombo => $"{Codigo} - {Nombre} ({NombreConservacion})";
    }

    public class Local
    {
        public int IdLocal { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public bool Estado { get; set; }

        public string EtiquetaCombo => $"{Codigo} - {Nombre}";
    }

    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Estado { get; set; }
    }
}
