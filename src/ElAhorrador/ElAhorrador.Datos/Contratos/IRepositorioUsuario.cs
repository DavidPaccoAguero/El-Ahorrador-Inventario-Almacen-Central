using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Dominio;

namespace ElAhorrador.Datos.Contratos
{
    public interface IRepositorioUsuarios
    {
        Usuario? ObtenerPorNombreUsuario(string nombreUsuario);
    }
}
