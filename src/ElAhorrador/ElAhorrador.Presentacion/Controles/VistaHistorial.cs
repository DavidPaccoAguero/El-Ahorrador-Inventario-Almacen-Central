using System.Data;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio.Servicios;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class VistaHistorial : VistaRegistros
    {
        private (ServicioAdministracion Servicio, Sesion Sesion)? _contexto;

        public VistaHistorial()
        {
            InitializeComponent();
            cboTipo.SelectedIndex = 0;
        }

        public VistaHistorial(ServicioAdministracion servicio, Sesion sesion) : this()
        {
            Vincular(servicio, sesion);
        }

        internal void Vincular(ServicioAdministracion servicio, Sesion sesion)
        {
            _contexto = (servicio, sesion);
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
        }

        private void VistaHistorial_Load(object? sender, EventArgs e) => Ejecutar(Cargar);
        private void btnConsultar_Click(object? sender, EventArgs e) => Ejecutar(Cargar);
        private void btnDetalle_Click(object? sender, EventArgs e) => Ejecutar(MostrarDetalle);

        private void Cargar()
        {
            if (_contexto is not { } contexto)
            {
                return;
            }

            var filtro = new FiltroHistorial(dtpDesde.Value, dtpHasta.Value,
                cboTipo.SelectedIndex == 0 ? "" : cboTipo.Text, txtProducto.Text, txtAutor.Text, txtLocal.Text);
            Mostrar(contexto.Servicio.Historial(contexto.Sesion, filtro));
        }

        private void MostrarDetalle()
        {
            var fila = Seleccion ?? throw new InvalidOperationException("Seleccione un evento.");
            string detalle = string.Join(Environment.NewLine, fila.Table.Columns.Cast<DataColumn>()
                .Select(columna => $"{columna.ColumnName}  {fila[columna]}"));
            MessageBox.Show(this, detalle, "Detalle del evento");
        }
    }
}
