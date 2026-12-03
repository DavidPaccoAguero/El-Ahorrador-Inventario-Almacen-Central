using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class UcCatalogos : UserControl, IVistaOperativa
    {
        private static readonly Color ColorTabActivoFondo = Color.FromArgb(232, 240, 235);
        private static readonly Color ColorTabActivoBorde = Color.FromArgb(196, 214, 204);
        private static readonly Color ColorTabActivoTexto = Color.FromArgb(24, 77, 59);
        private static readonly Color ColorTabInactivoFondo = Color.White;
        private static readonly Color ColorTabInactivoBorde = Color.FromArgb(215, 222, 218);
        private static readonly Color ColorTabInactivoTexto = Color.FromArgb(60, 75, 68);

        private readonly IServiciosAplicacion _servicios = null!;
        private readonly Sesion _sesion = null!;
        private readonly Dictionary<string, Button> _botonesPestana;

        private Control? _subVistaActual;
        private string _pestanaActual = string.Empty;

        public bool TieneCambiosSinGuardar =>
            _subVistaActual is IVistaOperativa vista && vista.TieneCambiosSinGuardar;

        public UcCatalogos()
        {
            InitializeComponent();

            _botonesPestana = new Dictionary<string, Button>(StringComparer.OrdinalIgnoreCase)
            {
                ["productos"] = btnTabProductos,
                ["categorias"] = btnTabCategorias,
                ["ubicaciones"] = btnTabZonasUbicaciones,
                ["unidades"] = btnTabUnidades
            };
        }

        public UcCatalogos(IServiciosAplicacion servicios, Sesion sesion) : this()
        {
            _servicios = servicios;
            _sesion = sesion;

            AbrirPestana("productos");
        }

        private void ActualizarTitulo(string titulo)
        {
            lblTituloCatalogo.Text = titulo;
        }

        private void AbrirPestana(string clave)
        {
            if (_servicios is null || string.Equals(_pestanaActual, clave, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!ConfirmarDescarteCambios())
            {
                return;
            }

            Control? nuevaVista = clave.ToLowerInvariant() switch
            {
                "productos" => new UcProductos(_servicios, _sesion, ActualizarTitulo),
                "categorias" => new UcCategorias(_servicios, _sesion, ActualizarTitulo),
                "ubicaciones" => new UcMantenimiento(_servicios.Administracion, _sesion, true),
                "unidades" => new UcMantenimiento(_servicios.Administracion, _sesion, false),
                _ => null
            };

            if (nuevaVista == null)
            {
                return;
            }

            if (clave is "ubicaciones" or "unidades")
                ActualizarTitulo("Catálogos del almacén");

            panelSubContenido.SuspendLayout();
            try
            {
                panelSubContenido.Controls.Clear();
                _subVistaActual?.Dispose();

                nuevaVista.Dock = DockStyle.Fill;
                panelSubContenido.Controls.Add(nuevaVista);
                _subVistaActual = nuevaVista;
                _pestanaActual = clave;
            }
            finally
            {
                panelSubContenido.ResumeLayout();
            }

            ActualizarEstiloPestanas(clave);
        }

        private void ActualizarEstiloPestanas(string claveActiva)
        {
            foreach (KeyValuePair<string, Button> par in _botonesPestana)
            {
                bool activa = string.Equals(par.Key, claveActiva, StringComparison.OrdinalIgnoreCase);
                par.Value.BackColor = activa ? ColorTabActivoFondo : ColorTabInactivoFondo;
                par.Value.ForeColor = activa ? ColorTabActivoTexto : ColorTabInactivoTexto;
                par.Value.FlatAppearance.BorderColor = activa ? ColorTabActivoBorde : ColorTabInactivoBorde;
                par.Value.Font = new Font("Segoe UI", 9.5F, activa ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private bool ConfirmarDescarteCambios()
        {
            if (TieneCambiosSinGuardar)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Hay cambios sin guardar en esta pestaña. ¿Desea descartarlos y continuar?",
                    "Cambios sin guardar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                return respuesta == DialogResult.Yes;
            }

            return true;
        }

        private void btnTabProductos_Click(object? sender, EventArgs e) => AbrirPestana("productos");
        private void btnTabCategorias_Click(object? sender, EventArgs e) => AbrirPestana("categorias");
        private void btnTabZonasUbicaciones_Click(object? sender, EventArgs e) => AbrirPestana("ubicaciones");
        private void btnTabUnidades_Click(object? sender, EventArgs e) => AbrirPestana("unidades");
    }
}
