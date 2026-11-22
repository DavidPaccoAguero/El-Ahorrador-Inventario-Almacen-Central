using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using ElAhorrador.Entidades.Dominio;

namespace ElAhorrador.Negocio.Rotacion
{
    public sealed class SelectorRotacion : ISelectorRotacion
    {
        public PropuestaSalida SeleccionarGrupos(
            int idExistencia,
            decimal cantidadSolicitada,
            IEnumerable<GrupoExistencia> grupos,
            DateOnly fechaCorte)
        {
            var propuesta = new PropuestaSalida
            {
                IdExistencia = idExistencia,
                CantidadSolicitada = cantidadSolicitada
            };

            if (idExistencia <= 0)
            {
                propuesta.Mensaje = "Seleccione una combinación válida de producto, unidad y ubicación.";
                return propuesta;
            }

            if (cantidadSolicitada <= 0m)
            {
                propuesta.Mensaje = "La cantidad solicitada debe ser mayor a cero.";
                return propuesta;
            }

            if (grupos == null)
            {
                propuesta.Mensaje = "No se encontraron grupos disponibles para evaluar.";
                return propuesta;
            }

            var elegibles = new List<GrupoExistencia>();
            foreach (GrupoExistencia grupo in grupos)
            {
                if (grupo.IdExistencia == idExistencia && grupo.PuedeDespacharse(fechaCorte))
                {
                    elegibles.Add(grupo);
                }
            }

            if (elegibles.Count == 0)
            {
                propuesta.Mensaje = "No existen grupos habilitados para despacho en la combinación seleccionada.";
                return propuesta;
            }

            byte decimales = elegibles[0].DecimalesPermitidos;
            if (!UnidadMedida.EsPrecisionValida(cantidadSolicitada, decimales))
            {
                propuesta.Mensaje = decimales == 0
                    ? "La unidad seleccionada solo admite cantidades enteras sin decimales."
                    : "La unidad seleccionada admite como máximo 3 decimales.";
                return propuesta;
            }

            bool usaFefo = elegibles[0].ControlVencimiento;
            propuesta.CriterioRotacion = usaFefo ? "FEFO" : "FIFO";

            if (usaFefo)
            {
                elegibles.Sort(CompararPorFefo);
            }
            else
            {
                elegibles.Sort(CompararPorFifo);
            }

            decimal totalHabilitado = 0m;
            foreach (GrupoExistencia grupo in elegibles)
            {
                totalHabilitado += grupo.CantidadRegistrada;
            }

            propuesta.CantidadHabilitadaTotal = totalHabilitado;

            if (totalHabilitado < cantidadSolicitada)
            {
                string dispTexto = UnidadMedida.FormatearCantidad(totalHabilitado, decimales);
                string solTexto = UnidadMedida.FormatearCantidad(cantidadSolicitada, decimales);
                propuesta.Mensaje = $"Stock habilitado insuficiente. Disponible: {dispTexto}, solicitado: {solTexto}.";
                return propuesta;
            }

            decimal restante = cantidadSolicitada;
            foreach (GrupoExistencia grupo in elegibles)
            {
                if (restante <= 0m)
                {
                    break;
                }

                decimal asignada = Math.Min(grupo.CantidadRegistrada, restante);
                propuesta.Asignaciones.Add(new AsignacionGrupoSalida
                {
                    IdExistencia = grupo.IdExistencia,
                    IdGrupo = grupo.IdGrupo,
                    Lote = grupo.LoteVisible,
                    FechaRecepcion = grupo.FechaRecepcion,
                    Vencimiento = grupo.Vencimiento,
                    CantidadHabilitada = grupo.CantidadRegistrada,
                    CantidadAsignada = asignada,
                    DecimalesPermitidos = grupo.DecimalesPermitidos
                });

                restante -= asignada;
            }

            propuesta.Exito = true;
            propuesta.Mensaje = $"Propuesta generada bajo criterio {propuesta.CriterioRotacion} ({propuesta.Asignaciones.Count} grupo/s).";
            return propuesta;
        }

        private static int CompararPorFefo(GrupoExistencia a, GrupoExistencia b)
        {
            DateOnly vencA = a.Vencimiento ?? DateOnly.MaxValue;
            DateOnly vencB = b.Vencimiento ?? DateOnly.MaxValue;

            int cmpVenc = vencA.CompareTo(vencB);
            if (cmpVenc != 0)
            {
                return cmpVenc;
            }

            return CompararPorFifo(a, b);
        }

        private static int CompararPorFifo(GrupoExistencia a, GrupoExistencia b)
        {
            int cmpFecha = a.FechaRecepcion.CompareTo(b.FechaRecepcion);
            if (cmpFecha != 0)
            {
                return cmpFecha;
            }

            return a.IdGrupo.CompareTo(b.IdGrupo);
        }
    }
}
