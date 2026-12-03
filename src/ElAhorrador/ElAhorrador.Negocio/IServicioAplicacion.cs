using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Negocio.Servicios;

namespace ElAhorrador.Negocio
{
    public interface IServiciosAplicacion
    {
        ServicioAdministracion Administracion { get; }
        ServicioSistema Sistema { get; }
        ServicioUsuarios Usuarios { get; }
        ServicioCatalogos Catalogos { get; }
        ServicioInventario Inventario { get; }
        ServicioRevisionInventario Revisiones { get; }
    }
}
