using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades.Dominio
{
    public class DetalleEntrada
    {
        public int Renglon { get; set; }
        public int IdExistencia { get; set; }
        public string DescripcionProducto { get; set; } = string.Empty;
        public string UnidadControl { get; set; } = string.Empty;
        public string CodigoUbicacion { get; set; } = string.Empty;
        public byte DecimalesPermitidos { get; set; }
        public decimal CantidadEsperada { get; set; }
        public decimal CantidadRecibida { get; set; }
        public decimal CantidadAceptada { get; set; }
        public string? Lote { get; set; }
        public DateOnly? Vencimiento { get; set; }
        public bool VencimientoComprobado { get; set; }
        public string? ObservacionIncidencia { get; set; }

        public string EsperadaTexto => UnidadMedida.FormatearCantidad(CantidadEsperada, DecimalesPermitidos);
        public string RecibidaTexto => UnidadMedida.FormatearCantidad(CantidadRecibida, DecimalesPermitidos);
        public string AceptadaTexto => UnidadMedida.FormatearCantidad(CantidadAceptada, DecimalesPermitidos);
        public string LoteTexto =>
            CantidadAceptada == 0m
                ? "No corresponde"
                : (string.IsNullOrWhiteSpace(Lote) ? "Interno (auto)" : Lote);
        public string VencimientoTexto =>
            CantidadAceptada == 0m
                ? "No corresponde"
                : (Vencimiento.HasValue
                    ? Vencimiento.Value.ToString("dd/MM/yyyy")
                    : (VencimientoComprobado ? "No aplica" : "Pendiente"));

        public decimal CalcularFaltante() =>
            CantidadEsperada > CantidadRecibida ? CantidadEsperada - CantidadRecibida : 0m;

        public decimal CalcularNoAceptada() =>
            CantidadRecibida > CantidadAceptada ? CantidadRecibida - CantidadAceptada : 0m;

        public ResultadoVerificacion DeterminarResultadoVerificacion()
        {
            bool tieneObs = !string.IsNullOrWhiteSpace(ObservacionIncidencia);
            return (CalcularFaltante() > 0m || CalcularNoAceptada() > 0m || tieneObs)
                ? ResultadoVerificacion.ConIncidencia
                : ResultadoVerificacion.Conforme;
        }

        public (bool EsValido, string MensajeError) ValidarCantidades(byte decimalesPermitidos)
        {
            if (CantidadEsperada <= 0m || CantidadRecibida < 0m)
            {
                return (false, "La cantidad esperada debe ser positiva y la recibida no puede ser negativa.");
            }

            if (CantidadAceptada < 0m || CantidadAceptada > CantidadRecibida)
            {
                return (false, "La cantidad aceptada debe estar entre cero y la cantidad recibida.");
            }

            if (!UnidadMedida.EsPrecisionValida(CantidadEsperada, decimalesPermitidos) ||
                !UnidadMedida.EsPrecisionValida(CantidadRecibida, decimalesPermitidos) ||
                !UnidadMedida.EsPrecisionValida(CantidadAceptada, decimalesPermitidos))
            {
                return (false, decimalesPermitidos == 0
                    ? "La unidad seleccionada solo admite cantidades enteras sin decimales."
                    : "La unidad seleccionada admite como máximo 3 decimales.");
            }

            return (true, string.Empty);
        }
    }
}
