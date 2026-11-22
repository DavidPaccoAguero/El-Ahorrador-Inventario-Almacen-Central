using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades.Dominio
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string PresentacionFisica { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public int IdClasificacion { get; set; }
        public string CodigoClasificacion { get; set; } = string.Empty;
        public string NombreClasificacion { get; set; } = string.Empty;
        public bool RequiereAislamiento { get; set; }
        public int IdTipoConservacion { get; set; }
        public string CodigoConservacion { get; set; } = string.Empty;
        public string NombreConservacion { get; set; } = string.Empty;
        public bool ControlLote { get; set; }
        public bool ControlVencimiento { get; set; }
        public bool Estado { get; set; }

        public string EstadoTexto => Estado ? "Activo" : "Inactivo";
        public string EtiquetaCombo => $"{Codigo} - {Nombre}";

        public (bool EsValida, string MensajeError) ValidarCompatibilidadUbicacion(Ubicacion ubicacion)
        {
            if (ubicacion == null || !ubicacion.Estado)
            {
                return (false, "Seleccione una ubicación física activa.");
            }

            if (IdTipoConservacion != ubicacion.IdTipoConservacion)
            {
                return (false, $"La conservación requerida ({NombreConservacion}) no es compatible con la ubicación {ubicacion.Codigo} ({ubicacion.NombreConservacion}).");
            }

            if (RequiereAislamiento != ubicacion.RequiereAislamientoZona)
            {
                return (false, "Los productos de limpieza del hogar deben ubicarse separados de los alimentos y productos de higiene personal.");
            }

            if (IdClasificacion != ubicacion.IdClasificacionZona)
            {
                return (false, $"La ubicación {ubicacion.Codigo} pertenece a la zona '{ubicacion.NombreZona}' ({ubicacion.NombreClasificacionZona}), incompatible con la categoría ({NombreClasificacion}).");
            }

            return (true, string.Empty);
        }
    }

    public class Existencia
    {
        public int IdExistencia { get; set; }
        public int IdProducto { get; set; }
        public int IdUnidadMedida { get; set; }
        public string NombreUnidad { get; set; } = string.Empty;
        public string UnidadControl { get; set; } = string.Empty;
        public byte DecimalesPermitidos { get; set; }
        public int IdUbicacion { get; set; }
        public string CodigoUbicacion { get; set; } = string.Empty;
        public string NombreUbicacion { get; set; } = string.Empty;
        public bool Estado { get; set; }

        public string EtiquetaCombo => $"{UnidadControl} | {CodigoUbicacion} - {NombreUbicacion}";
    }
}
