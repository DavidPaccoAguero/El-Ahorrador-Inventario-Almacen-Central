using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades.Intercambio
{
    public class ComandoAjuste
    {
        public int NumeroConfirmacion { get; set; }
        public string ReferenciaOrigen { get; set; } = string.Empty;
        public int RenglonOrigen { get; set; } = 1;
        public int IdExistencia { get; set; }
        public DireccionAjuste Direccion { get; set; } = DireccionAjuste.Disminucion;
        public int? IdGrupoAfectado { get; set; }
        public decimal Cantidad { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string? LoteNuevoGrupo { get; set; }
        public DateOnly? VencimientoNuevoGrupo { get; set; }
        public bool VencimientoPendiente { get; set; }
        public DateOnly FechaCorte { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    }

    public class ComandoPerdida
    {
        public int NumeroConfirmacion { get; set; }
        public string ReferenciaOrigen { get; set; } = string.Empty;
        public int RenglonOrigen { get; set; } = 1;
        public int IdExistencia { get; set; }
        public int IdGrupoAfectado { get; set; }
        public decimal Cantidad { get; set; }
        public string TipoPerdida { get; set; } = string.Empty;
        public string? Motivo { get; set; }
    }
}
