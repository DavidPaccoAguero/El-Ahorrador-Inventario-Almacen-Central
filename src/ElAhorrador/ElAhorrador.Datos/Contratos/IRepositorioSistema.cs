using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Intercambio;

namespace ElAhorrador.Datos.Contratos
{
    public interface IRepositorioSistema
    {
        ResultadoSaludSistema VerificarSalud();
    }
}
