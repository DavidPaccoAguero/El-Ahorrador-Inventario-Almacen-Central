using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Dominio;

namespace ElAhorrador.Negocio.Rotacion
{
    public interface ISelectorRotacion
    {
        PropuestaSalida SeleccionarGrupos(
            int idExistencia,
            decimal cantidadSolicitada,
            IEnumerable<GrupoExistencia> grupos,
            DateOnly fechaCorte);
    }
}
