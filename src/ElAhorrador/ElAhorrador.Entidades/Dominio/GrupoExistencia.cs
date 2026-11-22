using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades.Dominio
{
    public class GrupoExistencia
    {
        public int IdGrupo { get; set; }
        public int IdExistencia { get; set; }
        public bool ControlVencimiento { get; set; }
        public byte DecimalesPermitidos { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public string? Lote { get; set; }
        public OrigenLote? OrigenLote { get; set; }
        public DateOnly? Vencimiento { get; set; }
        public EstadoVerificacionVencimiento EstadoVerificacionVencimiento { get; set; }
        public int? IdUsuarioVerificacion { get; set; }
        public DateTime? FechaVerificacion { get; set; }
        public string? ObservacionVerificacion { get; set; }
        public decimal CantidadRegistrada { get; set; }
        public bool TieneRevisionPendiente { get; set; }

        public string LoteVisible => string.IsNullOrWhiteSpace(Lote) ? "Sin lote" : Lote;

        // Vigente hasta finalizar el día indicado; bloqueado a partir del día siguiente.
        public bool EstaVencido(DateOnly fechaCorte)
        {
            return Vencimiento.HasValue && Vencimiento.Value < fechaCorte;
        }

        public bool PuedeDespacharse(DateOnly fechaCorte)
        {
            if (CantidadRegistrada <= 0m) return false;
            if (TieneRevisionPendiente) return false;
            if (EstadoVerificacionVencimiento == EstadoVerificacionVencimiento.Pendiente) return false;
            if (EstaVencido(fechaCorte)) return false;
            return true;
        }

        public string ObtenerCondicionDespacho(DateOnly fechaCorte)
        {
            if (CantidadRegistrada <= 0m) return "Sin stock";
            if (TieneRevisionPendiente) return "Bloqueado (revisión pendiente)";
            if (EstadoVerificacionVencimiento == EstadoVerificacionVencimiento.Pendiente) return "Bloqueado (vencimiento pendiente)";
            if (EstaVencido(fechaCorte)) return "Bloqueado (vencido)";
            return "Habilitado";
        }

        public bool PuedeDescontar(decimal cantidad, DateOnly fechaCorte)
        {
            return cantidad > 0m && PuedeDespacharse(fechaCorte) && CantidadRegistrada >= cantidad;
        }
    }
}
