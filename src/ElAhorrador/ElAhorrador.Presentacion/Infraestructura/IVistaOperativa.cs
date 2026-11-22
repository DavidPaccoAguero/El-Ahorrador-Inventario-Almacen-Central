using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Presentacion.Infraestructura
{
    public interface IVistaOperativa
    {
        bool TieneCambiosSinGuardar { get; }
    }
}
