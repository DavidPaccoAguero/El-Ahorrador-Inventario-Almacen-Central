using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio.Servicios;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles;

public partial class UcMantenimiento : UserControl
{
    public UcMantenimiento()
    {
        InitializeComponent();
    }

    public UcMantenimiento(ServicioAdministracion servicio, Sesion sesion, bool ubicaciones)
        : this()
    {
        if (ubicaciones)
        {
            vistaZonas.Configurar(servicio, sesion, CatalogoAdministrable.Zonas);
            vistaUbicaciones.Configurar(servicio, sesion, CatalogoAdministrable.Ubicaciones);
            paginaUnidades.Dispose();
            paginaExistencias.Dispose();
        }
        else
        {
            vistaUnidades.Configurar(servicio, sesion, CatalogoAdministrable.Unidades);
            vistaExistencias.Configurar(servicio, sesion, CatalogoAdministrable.Existencias);
            paginaZonas.Dispose();
            paginaUbicaciones.Dispose();
        }
    }
}
