using ElAhorrador.Negocio.Servicios;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class UcAdministracion : UserControl
    {
        public UcAdministracion()
        {
            InitializeComponent();
        }

        public UcAdministracion(ServicioAdministracion servicio, Sesion sesion) : this()
        {
            vistaAjustesPerdidas.Vincular(servicio, sesion);
            vistaVencimientos.Vincular(servicio, sesion);
            vistaHistorial.Vincular(servicio, sesion);
            vistaCuentas.Vincular(servicio, sesion);
        }
    }
}
