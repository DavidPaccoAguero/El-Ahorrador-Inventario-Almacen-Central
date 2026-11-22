using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ElAhorrador.Entidades.Dominio
{
    public class AsignacionGrupoSalida
    {
        public int IdExistencia { get; set; }
        public int IdGrupo { get; set; }
        public string Lote { get; set; } = string.Empty;
        public DateTime FechaRecepcion { get; set; }
        public DateOnly? Vencimiento { get; set; }
        public decimal CantidadHabilitada { get; set; }
        public decimal CantidadAsignada { get; set; }
        public byte DecimalesPermitidos { get; set; }

        public string GrupoLote => $"{IdGrupo} - {(string.IsNullOrWhiteSpace(Lote) ? "Sin lote" : Lote)}";
        public string VencimientoTexto => Vencimiento.HasValue ? Vencimiento.Value.ToString("dd/MM/yyyy") : "No aplica";
        public string HabilitadaTexto => UnidadMedida.FormatearCantidad(CantidadHabilitada, DecimalesPermitidos);
        public string AsignadaTexto => UnidadMedida.FormatearCantidad(CantidadAsignada, DecimalesPermitidos);
    }

    public class PropuestaSalida
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int IdExistencia { get; set; }
        public string CriterioRotacion { get; set; } = "FIFO";
        public decimal CantidadSolicitada { get; set; }
        public decimal CantidadHabilitadaTotal { get; set; }
        public List<AsignacionGrupoSalida> Asignaciones { get; set; } = new();

        public decimal TotalAsignado
        {
            get
            {
                decimal total = 0m;
                foreach (AsignacionGrupoSalida asignacion in Asignaciones)
                {
                    total += asignacion.CantidadAsignada;
                }

                return total;
            }
        }
    }
}
