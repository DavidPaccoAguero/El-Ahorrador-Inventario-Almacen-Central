using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades.Dominio
{
    public abstract class OperacionRevisable
    {
        public int IdOperacion { get; set; }
        public abstract TipoOperacionRevisable TipoOperacion { get; }
        public int NumeroConfirmacion { get; set; }
        public string ReferenciaOrigen { get; set; } = string.Empty;
        public int RenglonOrigen { get; set; }
        public int IdExistencia { get; set; }
        public int? IdGrupoAfectado { get; set; }
        public decimal Cantidad { get; set; }
        public EstadoRevision Estado { get; set; } = EstadoRevision.Pendiente;
        public DateTime FechaRegistro { get; set; }
        public int IdUsuarioRegistro { get; set; }
        public DateTime? FechaDecision { get; set; }
        public int? IdUsuarioDecision { get; set; }
        public string? ObservacionDecision { get; set; }

        // RN-10: Normaliza la referencia en mayúsculas, sin espacios ni guiones para evitar duplicados.
        public static string NormalizarReferenciaOrigen(string? referencia)
        {
            if (string.IsNullOrWhiteSpace(referencia))
            {
                return string.Empty;
            }

            return referencia.Trim().ToUpperInvariant().Replace(" ", string.Empty).Replace("-", string.Empty);
        }

        protected (bool EsValida, string MensajeError) ValidarBase(byte decimalesPermitidos)
        {
            string refNorm = NormalizarReferenciaOrigen(ReferenciaOrigen);
            if (string.IsNullOrEmpty(refNorm))
            {
                return (false, "Ingrese la referencia de origen del hecho.");
            }

            if (refNorm.Length > 80)
            {
                return (false, "La referencia de origen no puede superar los 80 caracteres.");
            }

            if (RenglonOrigen <= 0)
            {
                return (false, "El renglón de origen debe ser un número entero mayor a cero.");
            }

            if (IdExistencia <= 0)
            {
                return (false, "Seleccione una combinación válida de producto, unidad y ubicación.");
            }

            if (Cantidad <= 0m)
            {
                return (false, "La cantidad debe ser mayor a cero.");
            }

            if (!UnidadMedida.EsPrecisionValida(Cantidad, decimalesPermitidos))
            {
                return (false, decimalesPermitidos == 0
                    ? "La unidad seleccionada solo admite cantidades enteras sin decimales."
                    : "La unidad seleccionada admite como máximo 3 decimales.");
            }

            return (true, string.Empty);
        }
    }

    public sealed class AjusteInventario : OperacionRevisable
    {
        public override TipoOperacionRevisable TipoOperacion => TipoOperacionRevisable.Ajuste;
        public DireccionAjuste Direccion { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string? LoteNuevoGrupo { get; set; }
        public OrigenLote? OrigenLoteNuevoGrupo { get; set; }
        public DateOnly? VencimientoNuevoGrupo { get; set; }
        public bool VencimientoPendiente { get; set; }

        public (bool EsValida, string MensajeError) ValidarRegistro(
            byte decimalesPermitidos,
            bool productoControlaVencimiento,
            DateOnly fechaCorte)
        {
            var baseCheck = ValidarBase(decimalesPermitidos);
            if (!baseCheck.EsValida)
            {
                return baseCheck;
            }

            if (string.IsNullOrWhiteSpace(Motivo))
            {
                return (false, "El motivo del ajuste es obligatorio.");
            }

            if (Motivo.Trim().Length > 300)
            {
                return (false, "El motivo del ajuste no puede superar los 300 caracteres.");
            }

            if (Direccion == DireccionAjuste.Disminucion)
            {
                if (!IdGrupoAfectado.HasValue || IdGrupoAfectado.Value <= 0)
                {
                    return (false, "Seleccione el grupo afectado para el ajuste de disminución.");
                }
            }
            else if (productoControlaVencimiento && !VencimientoPendiente)
            {
                if (!VencimientoNuevoGrupo.HasValue)
                {
                    return (false, "Ingrese la fecha de vencimiento del nuevo grupo o márquela como pendiente.");
                }

                if (VencimientoNuevoGrupo.Value < fechaCorte)
                {
                    return (false, "No se puede registrar un aumento con una fecha de vencimiento ya vencida.");
                }
            }

            return (true, string.Empty);
        }
    }

    public sealed class Perdida : OperacionRevisable
    {
        public override TipoOperacionRevisable TipoOperacion => TipoOperacionRevisable.Perdida;
        public string TipoPerdida { get; set; } = string.Empty;
        public string? Motivo { get; set; }

        public (bool EsValida, string MensajeError) ValidarRegistro(byte decimalesPermitidos)
        {
            var baseCheck = ValidarBase(decimalesPermitidos);
            if (!baseCheck.EsValida)
            {
                return baseCheck;
            }

            if (!IdGrupoAfectado.HasValue || IdGrupoAfectado.Value <= 0)
            {
                return (false, "Seleccione el grupo incorporado que presenta la pérdida.");
            }

            if (string.IsNullOrWhiteSpace(TipoPerdida))
            {
                return (false, "Ingrese el tipo de pérdida.");
            }

            if (TipoPerdida.Trim().Length > 80)
            {
                return (false, "El tipo de pérdida no puede superar los 80 caracteres.");
            }

            if (!string.IsNullOrWhiteSpace(Motivo) && Motivo.Trim().Length > 300)
            {
                return (false, "El motivo opcional no puede superar los 300 caracteres.");
            }

            return (true, string.Empty);
        }
    }
}
