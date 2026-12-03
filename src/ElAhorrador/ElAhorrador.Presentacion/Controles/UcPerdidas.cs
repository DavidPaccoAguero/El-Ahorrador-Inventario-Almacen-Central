using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class UcPerdidas : UserControl, IVistaOperativa
    {
        private static readonly Color ColorEtiquetaNormal = Color.FromArgb(90, 105, 95);
        private static readonly Color ColorEtiquetaAviso = Color.FromArgb(180, 85, 20);

        private readonly IServiciosAplicacion _servicios = null!;
        private readonly Sesion _sesion = null!;

        private int _numeroConfirmacionActual;
        private bool _cargando = true;
        private bool _tieneGruposConSaldo;

        public bool TieneCambiosSinGuardar =>
            !string.IsNullOrWhiteSpace(cboTipoPerdida.Text) ||
            !string.IsNullOrWhiteSpace(txtReferenciaOrigen.Text) ||
            !string.IsNullOrWhiteSpace(txtMotivo.Text);

        public UcPerdidas()
        {
            InitializeComponent();
        }

        public UcPerdidas(IServiciosAplicacion servicios, Sesion sesion) : this()
        {
            _servicios = servicios;
            _sesion = sesion;
            _cargando = false;

            CargarCatalogos();
            ActualizarNumeroConfirmacion();
        }

        private void CargarCatalogos()
        {
            _cargando = true;
            try
            {
                dtpFechaCorte.Value = DateTime.Today;

                List<Producto> productos = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogos),
                    () => _servicios.Catalogos.ListarProductos(_sesion, string.Empty, true),
                    new List<Producto>());

                cboProducto.DisplayMember = nameof(Producto.EtiquetaCombo);
                cboProducto.ValueMember = nameof(Producto.IdProducto);
                cboProducto.DataSource = productos;
            }
            finally
            {
                _cargando = false;
            }

            CargarExistenciasProducto();
        }

        private void ActualizarNumeroConfirmacion()
        {
            _numeroConfirmacionActual = UtilidadesUi.EjecutarLecturaSegura(
                nameof(ActualizarNumeroConfirmacion),
                () => _servicios.Revisiones.ObtenerSiguienteConfirmacion(_sesion),
                _numeroConfirmacionActual > 0 ? _numeroConfirmacionActual : 1);

            lblConfirmacion.Text = $"Confirmación N° {_numeroConfirmacionActual}";
        }

        private void CargarExistenciasProducto()
        {
            if (cboProducto.SelectedItem is not Producto producto)
            {
                cboExistencia.DataSource = null;
                MostrarComboGruposVacio();
                return;
            }

            List<Existencia> existencias = UtilidadesUi.EjecutarLecturaSegura(
                nameof(CargarExistenciasProducto),
                () => _servicios.Catalogos.ListarExistenciasPorProducto(_sesion, producto.IdProducto, true),
                new List<Existencia>());

            cboExistencia.DataSource = null;
            cboExistencia.DisplayMember = nameof(Existencia.EtiquetaCombo);
            cboExistencia.ValueMember = nameof(Existencia.IdExistencia);
            cboExistencia.DataSource = existencias;

            ActualizarDecimales();
            CargarGruposExistencia();
        }

        private void ActualizarDecimales()
        {
            byte decimales = cboExistencia.SelectedItem is Existencia ex ? ex.DecimalesPermitidos : (byte)0;
            decimal minimo = decimales == 0 ? 1m : 0.001m;
            UtilidadesUi.ConfigurarNumericoPorDecimales(nudCantidad, decimales, minimo, 999999m);
        }

        private void CargarGruposExistencia()
        {
            if (cboExistencia.SelectedItem is not Existencia existencia)
            {
                MostrarComboGruposVacio();
                return;
            }

            DateOnly fechaCorte = DateOnly.FromDateTime(dtpFechaCorte.Value.Date);
            List<FilaGrupoStock> grupos = UtilidadesUi.EjecutarLecturaSegura(
                nameof(CargarGruposExistencia),
                () => _servicios.Inventario.ConsultarGrupos(_sesion, existencia.IdExistencia, fechaCorte, true),
                new List<FilaGrupoStock>());

            _tieneGruposConSaldo = grupos.Count > 0;
            if (_tieneGruposConSaldo)
            {
                cboGrupoAfectado.DataSource = null;
                cboGrupoAfectado.DisplayMember = nameof(FilaGrupoStock.EtiquetaCombo);
                cboGrupoAfectado.ValueMember = nameof(FilaGrupoStock.IdGrupo);
                cboGrupoAfectado.DataSource = grupos;
            }
            else
            {
                MostrarComboGruposVacio();
            }

            ActualizarEstadoGrupoAfectado();
        }

        private void MostrarComboGruposVacio()
        {
            _tieneGruposConSaldo = false;
            cboGrupoAfectado.DataSource = null;
            cboGrupoAfectado.DisplayMember = string.Empty;
            cboGrupoAfectado.ValueMember = string.Empty;
            cboGrupoAfectado.DataSource = new List<string> { "Sin grupos con saldo disponible" };
            ActualizarEstadoGrupoAfectado();
        }

        private void ActualizarEstadoGrupoAfectado()
        {
            cboGrupoAfectado.Enabled = _tieneGruposConSaldo;

            if (!_tieneGruposConSaldo)
            {
                lblGrupoAfectado.ForeColor = ColorEtiquetaAviso;
                lblGrupoAfectado.Text = "Grupo afectado (sin saldo disponible)";
            }
            else
            {
                lblGrupoAfectado.ForeColor = ColorEtiquetaNormal;
                lblGrupoAfectado.Text = "Grupo afectado";
            }
        }

        private void LimpiarCampos()
        {
            cboTipoPerdida.SelectedIndex = -1;
            cboTipoPerdida.Text = string.Empty;
            txtReferenciaOrigen.Clear();
            nudRenglonOrigen.Value = 1;
            txtMotivo.Clear();
            dtpFechaCorte.Value = DateTime.Today;
            CargarGruposExistencia();
        }

        private void cboProducto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                CargarExistenciasProducto();
            }
        }

        private void cboExistencia_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                ActualizarDecimales();
                CargarGruposExistencia();
            }
        }

        private void dtpFechaCorte_ValueChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                CargarGruposExistencia();
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnConfirmar_Click(object? sender, EventArgs e)
        {
            if (cboExistencia.SelectedItem is not Existencia existencia)
            {
                MessageBox.Show("Seleccione un producto y una combinación válida de unidad y ubicación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboGrupoAfectado.SelectedItem is not FilaGrupoStock grupo)
            {
                MessageBox.Show(
                    "No hay un grupo con saldo disponible para registrar la pérdida en esta combinación.",
                    "Sin grupos con saldo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var comando = new ComandoPerdida
            {
                NumeroConfirmacion = _numeroConfirmacionActual,
                ReferenciaOrigen = txtReferenciaOrigen.Text.Trim(),
                RenglonOrigen = (int)nudRenglonOrigen.Value,
                IdExistencia = existencia.IdExistencia,
                IdGrupoAfectado = grupo.IdGrupo,
                Cantidad = nudCantidad.Value,
                TipoPerdida = cboTipoPerdida.Text.Trim(),
                Motivo = string.IsNullOrWhiteSpace(txtMotivo.Text) ? null : txtMotivo.Text.Trim()
            };

            ResultadoRegistro resultado = _servicios.Revisiones.RegistrarPerdida(
                _sesion,
                comando,
                existencia.DecimalesPermitidos);

            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo registrar la pérdida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(resultado.Mensaje, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            ActualizarNumeroConfirmacion();
        }
    }
}
