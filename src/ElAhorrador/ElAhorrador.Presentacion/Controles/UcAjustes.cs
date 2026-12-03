using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class UcAjustes : UserControl, IVistaOperativa
    {
        private static readonly Color ColorEtiquetaNormal = Color.FromArgb(90, 105, 95);
        private static readonly Color ColorEtiquetaAviso = Color.FromArgb(180, 85, 20);

        private readonly IServiciosAplicacion _servicios = null!;
        private readonly Sesion _sesion = null!;

        private int _numeroConfirmacionActual;
        private bool _cargando = true;
        private bool _tieneGruposConSaldo;

        public bool TieneCambiosSinGuardar =>
            !string.IsNullOrWhiteSpace(txtReferenciaOrigen.Text) ||
            !string.IsNullOrWhiteSpace(txtMotivo.Text) ||
            !string.IsNullOrWhiteSpace(txtLoteNuevo.Text);

        public UcAjustes()
        {
            InitializeComponent();
        }

        public UcAjustes(IServiciosAplicacion servicios, Sesion sesion) : this()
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
                cboDireccion.SelectedIndex = 0;
                dtpFechaCorte.Value = DateTime.Today;
                dtpVencimientoNuevo.Value = DateTime.Today.AddMonths(3);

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
            ActualizarControlesPorDireccion();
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
            ActualizarEstadoVencimientoNuevo();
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
            bool esDisminucion = cboDireccion.SelectedIndex == 0;
            cboGrupoAfectado.Enabled = esDisminucion && _tieneGruposConSaldo;

            if (esDisminucion && !_tieneGruposConSaldo)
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

        private void ActualizarControlesPorDireccion()
        {
            bool esDisminucion = cboDireccion.SelectedIndex == 0;
            panelNuevoGrupo.Enabled = !esDisminucion;
            ActualizarEstadoGrupoAfectado();
            ActualizarEstadoVencimientoNuevo();
        }

        private void ActualizarEstadoVencimientoNuevo()
        {
            bool esAumento = cboDireccion.SelectedIndex == 1;
            bool controlaVencimiento = cboProducto.SelectedItem is Producto prod && prod.ControlVencimiento;

            chkVencimientoPendiente.Enabled = esAumento && controlaVencimiento;
            if (!controlaVencimiento)
            {
                chkVencimientoPendiente.Checked = false;
            }

            dtpVencimientoNuevo.Enabled = esAumento && controlaVencimiento && !chkVencimientoPendiente.Checked;
        }

        private void LimpiarCampos()
        {
            txtReferenciaOrigen.Clear();
            nudRenglonOrigen.Value = 1;
            txtMotivo.Clear();
            txtLoteNuevo.Clear();
            chkVencimientoPendiente.Checked = false;
            dtpFechaCorte.Value = DateTime.Today;
            dtpVencimientoNuevo.Value = DateTime.Today.AddMonths(3);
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

        private void cboDireccion_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                ActualizarControlesPorDireccion();
            }
        }

        private void chkVencimientoPendiente_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                ActualizarEstadoVencimientoNuevo();
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnConfirmar_Click(object? sender, EventArgs e)
        {
            if (cboProducto.SelectedItem is not Producto producto ||
                cboExistencia.SelectedItem is not Existencia existencia)
            {
                MessageBox.Show("Seleccione un producto y una combinación válida de unidad y ubicación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool esDisminucion = cboDireccion.SelectedIndex == 0;
            int? idGrupoAfectado = null;

            if (esDisminucion)
            {
                if (cboGrupoAfectado.SelectedItem is not FilaGrupoStock grupo)
                {
                    MessageBox.Show(
                        "No hay un grupo con saldo disponible para el ajuste de disminución en esta combinación.",
                        "Sin grupos con saldo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                idGrupoAfectado = grupo.IdGrupo;
            }

            DateOnly? vencimientoNuevo = null;
            bool vencimientoPendiente = false;
            if (!esDisminucion && producto.ControlVencimiento)
            {
                vencimientoPendiente = chkVencimientoPendiente.Checked;
                if (!vencimientoPendiente)
                {
                    vencimientoNuevo = DateOnly.FromDateTime(dtpVencimientoNuevo.Value.Date);
                }
            }

            var comando = new ComandoAjuste
            {
                NumeroConfirmacion = _numeroConfirmacionActual,
                ReferenciaOrigen = txtReferenciaOrigen.Text.Trim(),
                RenglonOrigen = (int)nudRenglonOrigen.Value,
                IdExistencia = existencia.IdExistencia,
                Direccion = esDisminucion ? DireccionAjuste.Disminucion : DireccionAjuste.Aumento,
                IdGrupoAfectado = idGrupoAfectado,
                Cantidad = nudCantidad.Value,
                Motivo = txtMotivo.Text.Trim(),
                LoteNuevoGrupo = !esDisminucion && !string.IsNullOrWhiteSpace(txtLoteNuevo.Text)
                    ? txtLoteNuevo.Text.Trim().ToUpperInvariant()
                    : null,
                VencimientoNuevoGrupo = vencimientoNuevo,
                VencimientoPendiente = vencimientoPendiente,
                FechaCorte = DateOnly.FromDateTime(dtpFechaCorte.Value.Date)
            };

            ResultadoRegistro resultado = _servicios.Revisiones.RegistrarAjuste(
                _sesion,
                comando,
                existencia.DecimalesPermitidos,
                producto.ControlVencimiento);

            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo registrar el ajuste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(resultado.Mensaje, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            ActualizarNumeroConfirmacion();
        }
    }
}
