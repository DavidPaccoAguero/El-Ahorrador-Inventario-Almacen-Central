using System.Data;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class VistaRegistros : UserControl
    {
        public VistaRegistros()
        {
            InitializeComponent();
        }

        protected DataRow? Seleccion => (Tabla.CurrentRow?.DataBoundItem as DataRowView)?.Row;

        protected void Ejecutar(Action evento)
        {
            try
            {
                evento();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected void Mostrar(DataTable datos, params string[] columnasOcultas)
        {
            Tabla.DataSource = datos;
            foreach (string nombre in columnasOcultas)
            {
                if (Tabla.Columns[nombre] is DataGridViewColumn columna)
                {
                    columna.Visible = false;
                }
            }
        }
    }
}
