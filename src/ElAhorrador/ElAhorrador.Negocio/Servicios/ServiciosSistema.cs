using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Entidades.Intercambio;

namespace ElAhorrador.Negocio.Servicios
{
    public sealed class ServicioSistema
    {
        private readonly IRepositorioSistema _repositorio;

        public ServicioSistema(IRepositorioSistema repositorio)
        {
            _repositorio = repositorio;
        }

        public ResultadoSaludSistema VerificarSalud()
        {
            return _repositorio.VerificarSalud();
        }
    }
}
