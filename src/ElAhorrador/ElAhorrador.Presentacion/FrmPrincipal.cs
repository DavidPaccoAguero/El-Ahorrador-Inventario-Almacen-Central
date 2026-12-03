using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Controles;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        private static readonly Color ColorMenuNormal = Color.FromArgb(24, 77, 59);
        private static readonly Color ColorMenuActivo = Color.FromArgb(35, 107, 78);

        private readonly IServiciosAplicacion _servicios = null!;
        private readonly Sesion _sesion = null!;
        private readonly Dictionary<string, Button> _botonesMenu;

        private Control? _vistaActual;
        private string _claveVistaActual = string.Empty;

        public bool CerroSesionManualmente { get; private set; }

        public FrmPrincipal()
        {
            InitializeComponent();
            _botonesMenu = new Dictionary<string, Button>(StringComparer.OrdinalIgnoreCase)
            {
                ["inicio"] = btnInicio,
                ["entradas"] = btnEntradas,
                ["stock"] = btnStock,
                ["salidas"] = btnSalidas,
                ["ajustes"] = btnAjustes,
                ["perdidas"] = btnPerdidas,
                ["productos"] = btnCatalogos,
                ["administracion"] = btnAdministracion
            };
        }

        public FrmPrincipal(IServiciosAplicacion servicios, Sesion sesion) : this()
        {
            _servicios = servicios;
            _sesion = sesion;
            btnCatalogos.Visible = _sesion.EsJefe;
            btnAdministracion.Visible = _sesion.EsJefe;

            lblUsuario.Text = $"{_sesion.NombreCompleto}\r\n{_sesion.RolDescripcion}";
            lblEncabezado.Text = $"Almacén Central  |  Sesión activa: {_sesion.NombreUsuario} ({_sesion.RolDescripcion})";
            lblFechaHora.Text = DateTime.Now.ToString("dd MMM yyyy · HH:mm");

            NavegarA("inicio");
        }

        public void FinalizarSesion()
        {
            _sesion.Cerrar();
        }

        public void NavegarA(string clave)
        {
            if (string.Equals(_claveVistaActual, clave, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if ((string.Equals(clave, "productos", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(clave, "administracion", StringComparison.OrdinalIgnoreCase)) && !_sesion.EsJefe)
            {
                MessageBox.Show(
                    "Solo el Jefe de Almacén tiene acceso a este módulo.",
                    "Acceso restringido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!ConfirmarDescarteCambios())
            {
                return;
            }

            Control nuevaVista = clave.ToLowerInvariant() switch
            {
                "inicio" => new UcInicio(_servicios, _sesion, NavegarA),
                "productos" => new UcCatalogos(_servicios, _sesion),
                "administracion" => new UcAdministracion(_servicios.Administracion, _sesion),
                "entradas" => new UcEntradas(_servicios, _sesion),
                "stock" => new UcStock(_servicios, _sesion),
                "salidas" => new UcSalidas(_servicios, _sesion),
                "ajustes" => new UcAjustes(_servicios, _sesion),
                "perdidas" => new UcPerdidas(_servicios, _sesion),
                _ => new UcInicio(_servicios, _sesion, NavegarA)
            };

            panelContenido.SuspendLayout();
            try
            {
                panelContenido.Controls.Clear();
                _vistaActual?.Dispose();

                nuevaVista.Dock = DockStyle.Fill;
                panelContenido.Controls.Add(nuevaVista);
                _vistaActual = nuevaVista;
                _claveVistaActual = clave;
            }
            finally
            {
                panelContenido.ResumeLayout();
            }

            lblFechaHora.Text = DateTime.Now.ToString("dd MMM yyyy · HH:mm");
            ActualizarResaltadoMenu(clave);
        }

        private void ActualizarResaltadoMenu(string claveActiva)
        {
            foreach (KeyValuePair<string, Button> par in _botonesMenu)
            {
                bool esActivo = string.Equals(par.Key, claveActiva, StringComparison.OrdinalIgnoreCase);
                par.Value.BackColor = esActivo ? ColorMenuActivo : ColorMenuNormal;
            }
        }

        private bool ConfirmarDescarteCambios()
        {
            if (_vistaActual is IVistaOperativa vista && vista.TieneCambiosSinGuardar)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Hay datos sin guardar en la pantalla actual. ¿Desea descartarlos y continuar?",
                    "Cambios sin guardar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                return respuesta == DialogResult.Yes;
            }

            return true;
        }

        private void btnInicio_Click(object? sender, EventArgs e) => NavegarA("inicio");
        private void btnEntradas_Click(object? sender, EventArgs e) => NavegarA("entradas");
        private void btnStock_Click(object? sender, EventArgs e) => NavegarA("stock");
        private void btnSalidas_Click(object? sender, EventArgs e) => NavegarA("salidas");
        private void btnAjustes_Click(object? sender, EventArgs e) => NavegarA("ajustes");
        private void btnPerdidas_Click(object? sender, EventArgs e) => NavegarA("perdidas");
        private void btnCatalogos_Click(object? sender, EventArgs e) => NavegarA("productos");
        private void btnAdministracion_Click(object? sender, EventArgs e) => NavegarA("administracion");

        private void btnCerrarSesion_Click(object? sender, EventArgs e)
        {
            if (!ConfirmarDescarteCambios())
            {
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea cerrar su sesión actual?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                CerroSesionManualmente = true;
                Close();
            }
        }

        private void FrmPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!CerroSesionManualmente && !ConfirmarDescarteCambios())
            {
                e.Cancel = true;
            }
        }
    }
}
