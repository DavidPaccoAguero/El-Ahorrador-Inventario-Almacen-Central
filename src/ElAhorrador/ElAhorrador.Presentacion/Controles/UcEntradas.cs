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
    public partial class UcEntradas : UserControl, IVistaOperativa
    {
        private const string TextoNoCorresponde = "No corresponde";
        private static readonly Color ColorSoloLectura = Color.FromArgb(232, 240, 235);

        private readonly IServiciosAplicacion _servicios = null!;
        private readonly Sesion _sesion = null!;
        private readonly List<DetalleEntrada> _detalles = new();

        private int _numeroConfirmacionActual;
        private bool _cargando = true;

        public bool TieneCambiosSinGuardar =>
            _detalles.Count > 0 ||
            !string.IsNullOrWhiteSpace(txtConductor.Text) ||
            !string.IsNullOrWhiteSpace(txtPlaca.Text) ||
            !string.IsNullOrWhiteSpace(txtObservaciones.Text);

        public UcEntradas()
        {
            InitializeComponent();
        }

        public UcEntradas(IServiciosAplicacion servicios, Sesion sesion) : this()
        {
            _servicios = servicios;
            _sesion = sesion;
            _cargando = false;

            CargarCatalogosIniciales();
            ActualizarNumeroConfirmacion();
            ActualizarEstadoCamposAceptacion();
            ActualizarResumenIncidencia();
        }

        private void CargarCatalogosIniciales()
        {
            _cargando = true;
            try
            {
                cboTipoEntrada.SelectedIndex = 0;

                List<Proveedor> proveedores = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogosIniciales),
                    () => _servicios.Catalogos.ListarProveedores(_sesion, true),
                    new List<Proveedor>());

                cboProveedor.DisplayMember = nameof(Proveedor.Nombre);
                cboProveedor.ValueMember = nameof(Proveedor.IdProveedor);
                cboProveedor.DataSource = proveedores;

                List<Local> locales = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogosIniciales),
                    () => _servicios.Catalogos.ListarLocales(_sesion, true),
                    new List<Local>());

                cboLocalOrigen.DisplayMember = nameof(Local.EtiquetaCombo);
                cboLocalOrigen.ValueMember = nameof(Local.IdLocal);
                cboLocalOrigen.DataSource = locales;

                List<Producto> productos = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogosIniciales),
                    () => _servicios.Catalogos.ListarProductos(_sesion, string.Empty, true),
                    new List<Producto>());

                cboProducto.DisplayMember = nameof(Producto.EtiquetaCombo);
                cboProducto.ValueMember = nameof(Producto.IdProducto);
                cboProducto.DataSource = productos;

                dtpFechaCorte.Value = DateTime.Today;
                dtpVencimiento.Value = DateTime.Today.AddMonths(3);
            }
            finally
            {
                _cargando = false;
            }

            ActualizarControlesTipoEntrada();
            CargarExistenciasProducto();
        }

        private void ActualizarNumeroConfirmacion()
        {
            _numeroConfirmacionActual = UtilidadesUi.EjecutarLecturaSegura(
                nameof(ActualizarNumeroConfirmacion),
                () => _servicios.Inventario.ObtenerSiguienteConfirmacionEntrada(_sesion),
                _numeroConfirmacionActual > 0 ? _numeroConfirmacionActual : 1);

            lblConfirmacion.Text = $"Confirmación N° {_numeroConfirmacionActual}";
        }

        private void ActualizarControlesTipoEntrada()
        {
            bool esCompra = cboTipoEntrada.SelectedIndex == 0;
            cboProveedor.Enabled = esCompra;
            cboLocalOrigen.Enabled = !esCompra;
        }

        private void CargarExistenciasProducto()
        {
            if (cboProducto.SelectedItem is not Producto producto)
            {
                cboExistencia.DataSource = null;
                ActualizarEstadoCamposAceptacion();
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

            chkVencimientoComprobado.Checked = producto.ControlVencimiento;
            ActualizarDecimalesPorExistencia();
            ActualizarEstadoCamposAceptacion();
        }

        private void ActualizarEstadoCamposAceptacion()
        {
            bool sinAceptacion = nudAceptada.Value == 0m;
            bool controlaVencimiento = cboProducto.SelectedItem is Producto prod && prod.ControlVencimiento;

            if (sinAceptacion)
            {
                txtLote.ReadOnly = true;
                txtLote.BackColor = ColorSoloLectura;
                txtLote.Text = TextoNoCorresponde;

                chkVencimientoComprobado.Enabled = false;
                dtpVencimiento.Enabled = false;
            }
            else
            {
                if (txtLote.ReadOnly)
                {
                    txtLote.ReadOnly = false;
                    txtLote.BackColor = SystemColors.Window;
                    if (string.Equals(txtLote.Text, TextoNoCorresponde, StringComparison.Ordinal))
                    {
                        txtLote.Clear();
                    }
                }

                chkVencimientoComprobado.Enabled = controlaVencimiento;
                dtpVencimiento.Enabled = controlaVencimiento && chkVencimientoComprobado.Checked;
            }
        }

        private void ActualizarDecimalesPorExistencia()
        {
            byte decimales = cboExistencia.SelectedItem is Existencia ex ? ex.DecimalesPermitidos : (byte)0;
            decimal minPositivo = decimales == 0 ? 1m : 0.001m;

            UtilidadesUi.ConfigurarNumericoPorDecimales(nudEsperada, decimales, minPositivo, 999999m);
            UtilidadesUi.ConfigurarNumericoPorDecimales(nudRecibida, decimales, 0m, 999999m);
            UtilidadesUi.ConfigurarNumericoPorDecimales(nudAceptada, decimales, 0m, 999999m);
            ActualizarEstadoCamposAceptacion();
            ActualizarResumenIncidencia();
        }

        private void ActualizarResumenIncidencia()
        {
            byte decimales = cboExistencia.SelectedItem is Existencia ex ? ex.DecimalesPermitidos : (byte)0;
            string unidad = cboExistencia.SelectedItem is Existencia ex2 ? ex2.UnidadControl : "unidades";

            decimal faltante = nudEsperada.Value > nudRecibida.Value ? nudEsperada.Value - nudRecibida.Value : 0m;
            decimal noAceptada = nudRecibida.Value > nudAceptada.Value ? nudRecibida.Value - nudAceptada.Value : 0m;

            if (nudAceptada.Value > nudRecibida.Value)
            {
                lblResumenIncidencia.ForeColor = Color.Firebrick;
                lblResumenIncidencia.Text = "La cantidad aceptada no puede superar la recibida.";
                return;
            }

            if (faltante == 0m && noAceptada == 0m)
            {
                lblResumenIncidencia.ForeColor = Color.FromArgb(35, 107, 78);
                lblResumenIncidencia.Text = "Verificación física: conforme.";
                return;
            }

            var partes = new List<string>();
            if (noAceptada > 0m)
            {
                partes.Add($"{UnidadMedida.FormatearCantidad(noAceptada, decimales)} {unidad} no aceptada(s)");
            }

            if (faltante > 0m)
            {
                partes.Add($"faltante de {UnidadMedida.FormatearCantidad(faltante, decimales)} {unidad}");
            }

            lblResumenIncidencia.ForeColor = Color.FromArgb(180, 85, 20);
            lblResumenIncidencia.Text = "Incidencia: " + string.Join("; ", partes) + ".";
        }

        private void RefrescarGrillaDetalles()
        {
            for (int i = 0; i < _detalles.Count; i++)
            {
                _detalles[i].Renglon = i + 1;
            }

            dgvDetalles.DataSource = null;
            dgvDetalles.DataSource = new List<DetalleEntrada>(_detalles);
        }

        private void LimpiarFormulario()
        {
            _detalles.Clear();
            RefrescarGrillaDetalles();
            txtConductor.Clear();
            txtPlaca.Clear();
            txtObservaciones.Clear();
            txtObservacionIncidencia.Clear();
            dtpFechaCorte.Value = DateTime.Today;

            if (nudAceptada.Value == 0m)
            {
                nudAceptada.Value = nudRecibida.Value;
            }

            txtLote.Clear();
            ActualizarEstadoCamposAceptacion();
            ActualizarResumenIncidencia();
        }

        private static (string Titulo, string Mensaje) ConstruirMensajeConfirmacion(
            ResultadoRegistro resultado,
            List<DetalleEntrada> detalles)
        {
            if (resultado.YaExistia || detalles.Count == 0)
            {
                return ("Operación completada", resultado.Mensaje);
            }

            int aceptados = detalles.Count(detalle => detalle.CantidadAceptada > 0);
            int conIncidencia = detalles.Count(detalle =>
                detalle.CalcularFaltante() > 0 || detalle.CalcularNoAceptada() > 0 ||
                !string.IsNullOrWhiteSpace(detalle.ObservacionIncidencia));
            string resumen = $"Entrada {resultado.CodigoFormateado} registrada. " +
                $"Renglones con aceptación: {aceptados} de {detalles.Count}. Con incidencias: {conIncidencia}.";
            return ("Recepción registrada", resumen);
        }

        private void cboTipoEntrada_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                ActualizarControlesTipoEntrada();
            }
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
                ActualizarDecimalesPorExistencia();
            }
        }

        private void Cantidades_ValueChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                ActualizarEstadoCamposAceptacion();
                ActualizarResumenIncidencia();
            }
        }

        private void chkVencimientoComprobado_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                ActualizarEstadoCamposAceptacion();
            }
        }

        private void btnAgregarProducto_Click(object? sender, EventArgs e)
        {
            if (cboProducto.SelectedItem is not Producto producto)
            {
                MessageBox.Show("Seleccione un producto activo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboExistencia.SelectedItem is not Existencia existencia)
            {
                MessageBox.Show(
                    "El producto seleccionado no tiene una unidad y ubicación autorizada disponible.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool sinAceptacion = nudAceptada.Value == 0m;
            DateOnly fechaCorte = DateOnly.FromDateTime(DateTime.Today);
            DateOnly? vencimiento = null;
            bool vencimientoComprobado = false;
            string? lote = null;

            if (!sinAceptacion)
            {
                lote = string.IsNullOrWhiteSpace(txtLote.Text) ? null : txtLote.Text.Trim().ToUpperInvariant();

                if (producto.ControlVencimiento)
                {
                    vencimientoComprobado = chkVencimientoComprobado.Checked;
                    if (vencimientoComprobado)
                    {
                        vencimiento = DateOnly.FromDateTime(dtpVencimiento.Value.Date);
                    }
                }
                else
                {
                    vencimientoComprobado = true;
                }
            }

            var detalle = new DetalleEntrada
            {
                Renglon = _detalles.Count + 1,
                IdExistencia = existencia.IdExistencia,
                DescripcionProducto = producto.EtiquetaCombo,
                UnidadControl = existencia.UnidadControl,
                CodigoUbicacion = existencia.CodigoUbicacion,
                DecimalesPermitidos = existencia.DecimalesPermitidos,
                CantidadEsperada = nudEsperada.Value,
                CantidadRecibida = nudRecibida.Value,
                CantidadAceptada = nudAceptada.Value,
                Lote = lote,
                Vencimiento = vencimiento,
                VencimientoComprobado = vencimientoComprobado,
                ObservacionIncidencia = string.IsNullOrWhiteSpace(txtObservacionIncidencia.Text) ? null : txtObservacionIncidencia.Text.Trim()
            };

            var validacion = detalle.ValidarCantidades(existencia.DecimalesPermitidos);
            if (!validacion.EsValido)
            {
                MessageBox.Show(validacion.MensajeError, "Validación de cantidades", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (producto.ControlVencimiento &&
                detalle.CantidadAceptada > 0m &&
                detalle.VencimientoComprobado &&
                detalle.Vencimiento.HasValue &&
                detalle.Vencimiento.Value < fechaCorte)
            {
                MessageBox.Show(
                    "No se permite aceptar mercadería vencida. Registre cantidad aceptada en 0 y documente la incidencia.",
                    "Mercadería vencida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _detalles.Add(detalle);
            RefrescarGrillaDetalles();

            if (!sinAceptacion)
            {
                txtLote.Clear();
            }

            txtObservacionIncidencia.Clear();
        }

        private void btnQuitarRenglon_Click(object? sender, EventArgs e)
        {
            if (dgvDetalles.CurrentRow?.DataBoundItem is not DetalleEntrada seleccionado)
            {
                MessageBox.Show("Seleccione el renglón que desea quitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _detalles.Remove(seleccionado);
            RefrescarGrillaDetalles();
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnConfirmar_Click(object? sender, EventArgs e)
        {
            bool esCompra = cboTipoEntrada.SelectedIndex == 0;
            var detallesEnviados = new List<DetalleEntrada>(_detalles);

            var comando = new ComandoEntrada
            {
                NumeroConfirmacion = _numeroConfirmacionActual,
                Tipo = esCompra ? TipoEntrada.CompraProveedor : TipoEntrada.DevolucionLocal,
                NombreProveedor = esCompra ? cboProveedor.Text.Trim() : null,
                IdLocalOrigen = !esCompra && cboLocalOrigen.SelectedItem is Local loc ? loc.IdLocal : null,
                Conductor = txtConductor.Text.Trim(),
                Placa = txtPlaca.Text.Trim().ToUpperInvariant(),
                Observaciones = string.IsNullOrWhiteSpace(txtObservaciones.Text) ? null : txtObservaciones.Text.Trim(),
                FechaCorte = DateOnly.FromDateTime(DateTime.Today),
                Detalles = detallesEnviados
            };

            ResultadoRegistro resultado = _servicios.Inventario.RegistrarEntrada(_sesion, comando);
            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo registrar la entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            (string titulo, string mensaje) = ConstruirMensajeConfirmacion(resultado, detallesEnviados);
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarFormulario();
            CargarCatalogosIniciales();
            ActualizarNumeroConfirmacion();
        }
    }
}
