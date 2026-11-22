using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class UcSalidas : UserControl, IVistaOperativa
    {
        private readonly IServiciosAplicacion _servicios;
        private readonly Sesion _sesion;
        private readonly List<ItemDetalleSalida> _detalles = new();
        private readonly List<AsignacionGrupoSalida> _asignaciones = new();

        private PropuestaSalida? _propuestaActual;
        private int _numeroConfirmacionActual;
        private bool _cargando;

        public bool TieneCambiosSinGuardar =>
            _detalles.Count > 0 ||
            !string.IsNullOrWhiteSpace(txtResponsable.Text) ||
            !string.IsNullOrWhiteSpace(txtConductor.Text) ||
            !string.IsNullOrWhiteSpace(txtPlaca.Text);

        public UcSalidas(IServiciosAplicacion servicios, Sesion sesion)
        {
            _servicios = servicios;
            _sesion = sesion;
            InitializeComponent();

            ConfigurarGrillas();
            CargarCatalogos();
            ActualizarNumeroConfirmacion();
        }

        private void ConfigurarGrillas()
        {
            UtilidadesUi.AplicarEstiloGrilla(dgvDetallesSalida);
            dgvDetallesSalida.Columns.Clear();
            dgvDetallesSalida.Columns.AddRange(new DataGridViewColumn[]
            {
                UtilidadesUi.ColumnaTexto(nameof(ItemDetalleSalida.DescripcionProducto), "Producto", 220),
                UtilidadesUi.ColumnaTexto(nameof(ItemDetalleSalida.UnidadControl), "Unidad", 80, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(ItemDetalleSalida.CodigoUbicacion), "Ubicación", 85, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(ItemDetalleSalida.CantidadTexto), "Cantidad", 80, DataGridViewContentAlignment.MiddleRight),
                UtilidadesUi.ColumnaTexto(nameof(ItemDetalleSalida.CriterioRotacion), "Rotación", 75, DataGridViewContentAlignment.MiddleCenter)
            });

            UtilidadesUi.AplicarEstiloGrilla(dgvAsignaciones);
            dgvAsignaciones.Columns.Clear();
            dgvAsignaciones.Columns.AddRange(new DataGridViewColumn[]
            {
                UtilidadesUi.ColumnaTexto(nameof(AsignacionGrupoSalida.GrupoLote), "Grupo / lote", 170),
                UtilidadesUi.ColumnaTexto(nameof(AsignacionGrupoSalida.VencimientoTexto), "Vencimiento", 110, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(AsignacionGrupoSalida.HabilitadaTexto), "Habilitada", 95, DataGridViewContentAlignment.MiddleRight),
                UtilidadesUi.ColumnaTexto(nameof(AsignacionGrupoSalida.AsignadaTexto), "Asignada", 95, DataGridViewContentAlignment.MiddleRight)
            });
        }

        private void CargarCatalogos()
        {
            _cargando = true;
            try
            {
                List<Local> locales = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogos),
                    () => _servicios.Catalogos.ListarLocales(_sesion, true),
                    new List<Local>());

                cboLocalDestino.DisplayMember = nameof(Local.EtiquetaCombo);
                cboLocalDestino.ValueMember = nameof(Local.IdLocal);
                cboLocalDestino.DataSource = locales;

                List<Producto> productos = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogos),
                    () => _servicios.Catalogos.ListarProductos(_sesion, string.Empty, true),
                    new List<Producto>());

                cboProducto.DisplayMember = nameof(Producto.EtiquetaCombo);
                cboProducto.ValueMember = nameof(Producto.IdProducto);
                cboProducto.DataSource = productos;

                dtpFechaCorte.Value = DateTime.Today;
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
                () => _servicios.Inventario.ObtenerSiguienteConfirmacionSalida(_sesion),
                _numeroConfirmacionActual > 0 ? _numeroConfirmacionActual : 1);

            lblConfirmacion.Text = $"Confirmación N° {_numeroConfirmacionActual}";
        }

        private void CargarExistenciasProducto()
        {
            if (cboProducto.SelectedItem is not Producto producto)
            {
                cboExistencia.DataSource = null;
                InvalidarPropuestaActual();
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
            InvalidarPropuestaActual();
        }

        private void ActualizarDecimales()
        {
            byte decimales = cboExistencia.SelectedItem is Existencia ex ? ex.DecimalesPermitidos : (byte)0;
            decimal minimo = decimales == 0 ? 1m : 0.001m;
            UtilidadesUi.ConfigurarNumericoPorDecimales(nudCantidad, decimales, minimo, 999999m);
        }

        private void InvalidarPropuestaActual()
        {
            _propuestaActual = null;
            btnAgregarProducto.Enabled = false;
            lblInfoPropuesta.ForeColor = Color.FromArgb(90, 105, 95);
            lblInfoPropuesta.Text = "Seleccione un producto, indique la cantidad solicitada y presione 'Generar propuesta'.";
            RefrescarGrillas();
        }

        private void RefrescarGrillas()
        {
            dgvDetallesSalida.DataSource = null;
            dgvDetallesSalida.DataSource = new List<ItemDetalleSalida>(_detalles);

            dgvAsignaciones.DataSource = null;
            if (_propuestaActual != null && _propuestaActual.Exito)
            {
                lblPropuestaTitulo.Text = $"Propuesta {_propuestaActual.CriterioRotacion}";
                dgvAsignaciones.DataSource = new List<AsignacionGrupoSalida>(_propuestaActual.Asignaciones);
            }
            else
            {
                lblPropuestaTitulo.Text = "Grupos asignados a la salida";
                dgvAsignaciones.DataSource = new List<AsignacionGrupoSalida>(_asignaciones);
            }
        }

        private void LimpiarTodo()
        {
            _detalles.Clear();
            _asignaciones.Clear();
            txtResponsable.Clear();
            txtConductor.Clear();
            txtPlaca.Clear();
            dtpFechaCorte.Value = DateTime.Today;
            InvalidarPropuestaActual();
        }

        private string ConstruirMensajeConfirmacion(
            ResultadoRegistro resultado,
            List<ItemDetalleSalida> detallesEnviados,
            DateOnly fechaCorte)
        {
            if (resultado.YaExistia || detallesEnviados.Count == 0)
            {
                return resultado.Mensaje;
            }

            var sb = new StringBuilder();
            if (detallesEnviados.Count == 1)
            {
                ItemDetalleSalida unico = detallesEnviados[0];
                sb.AppendLine($"Salida {resultado.CodigoFormateado} registrada: {unico.CantidadTexto} {unico.UnidadControl} entregadas.");
            }
            else
            {
                var partesResumen = new List<string>();
                foreach (ItemDetalleSalida item in detallesEnviados)
                {
                    partesResumen.Add($"{item.CantidadTexto} {item.UnidadControl} ({item.DescripcionProducto})");
                }

                sb.AppendLine($"Salida {resultado.CodigoFormateado} registrada: {string.Join(", ", partesResumen)}.");
            }

            var productosUnicos = new List<(int IdProducto, string Descripcion)>();
            var idsVistos = new HashSet<int>();
            foreach (ItemDetalleSalida item in detallesEnviados)
            {
                if (item.IdProducto > 0 && idsVistos.Add(item.IdProducto))
                {
                    productosUnicos.Add((item.IdProducto, item.DescripcionProducto));
                }
            }

            foreach ((int idProducto, string descripcionProducto) in productosUnicos)
            {
                var filtro = new FiltroStock
                {
                    IdProducto = idProducto,
                    FechaCorte = fechaCorte,
                    Pagina = 1,
                    TamanoPagina = 50
                };

                List<FilaStock> saldos = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(ConstruirMensajeConfirmacion),
                    () => _servicios.Inventario.ConsultarExistencias(_sesion, filtro),
                    new List<FilaStock>(),
                    mostrarAviso: false);

                if (saldos.Count == 0)
                {
                    continue;
                }

                var partesSaldos = new List<string>();
                foreach (FilaStock f in saldos)
                {
                    string textoSaldo = f.Habilitada == f.Registrada
                        ? $"{f.RegistradaTexto} {f.UnidadControl} ({f.CodigoUbicacion})"
                        : $"{f.RegistradaTexto} {f.UnidadControl} ({f.CodigoUbicacion}, habilitada: {f.HabilitadaTexto})";
                    partesSaldos.Add(textoSaldo);
                }

                string detalleSaldos = string.Join("; ", partesSaldos);
                if (productosUnicos.Count == 1)
                {
                    sb.Append($"Stock restante: {detalleSaldos}.");
                }
                else
                {
                    sb.AppendLine($"Stock restante [{descripcionProducto}]: {detalleSaldos}.");
                }
            }

            return sb.ToString().TrimEnd();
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
                InvalidarPropuestaActual();
            }
        }

        private void nudCantidad_ValueChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                InvalidarPropuestaActual();
            }
        }

        private void dtpFechaCorte_ValueChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                InvalidarPropuestaActual();
            }
        }

        private void btnGenerarPropuesta_Click(object? sender, EventArgs e)
        {
            if (cboExistencia.SelectedItem is not Existencia existencia)
            {
                MessageBox.Show("Seleccione una combinación válida de unidad y ubicación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (ItemDetalleSalida itemExistente in _detalles)
            {
                if (itemExistente.IdExistencia == existencia.IdExistencia)
                {
                    MessageBox.Show(
                        "Esta combinación de producto, unidad y ubicación ya está en la salida. Quítela primero si desea cambiar la cantidad.",
                        "Ítem duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            DateOnly fechaCorte = DateOnly.FromDateTime(dtpFechaCorte.Value.Date);
            bool errorConexion = false;

            PropuestaSalida propuesta = UtilidadesUi.EjecutarLecturaSegura(
                nameof(btnGenerarPropuesta_Click),
                () => _servicios.Inventario.PrepararSalida(_sesion, existencia.IdExistencia, nudCantidad.Value, fechaCorte),
                new PropuestaSalida
                {
                    Exito = false,
                    Mensaje = "No se pudo consultar la disponibilidad actual desde la base de datos."
                },
                mostrarAviso: false);

            if (!propuesta.Exito && propuesta.Mensaje.StartsWith("No se pudo consultar la disponibilidad", StringComparison.Ordinal))
            {
                errorConexion = true;
            }

            _propuestaActual = propuesta;

            if (!propuesta.Exito)
            {
                btnAgregarProducto.Enabled = false;
                lblInfoPropuesta.ForeColor = Color.Firebrick;
                lblInfoPropuesta.Text = propuesta.Mensaje;
                MessageBox.Show(
                    propuesta.Mensaje,
                    errorConexion ? "Error de conexión" : "Stock insuficiente",
                    MessageBoxButtons.OK,
                    errorConexion ? MessageBoxIcon.Error : MessageBoxIcon.Warning);
                RefrescarGrillas();
                return;
            }

            btnAgregarProducto.Enabled = true;
            lblInfoPropuesta.ForeColor = Color.FromArgb(35, 107, 78);
            lblInfoPropuesta.Text = $"{propuesta.Mensaje} Presione '+ Agregar producto' para incluirlo en la salida.";
            RefrescarGrillas();
        }

        private void btnAgregarProducto_Click(object? sender, EventArgs e)
        {
            if (_propuestaActual == null || !_propuestaActual.Exito ||
                cboProducto.SelectedItem is not Producto producto ||
                cboExistencia.SelectedItem is not Existencia existencia)
            {
                return;
            }

            _detalles.Add(new ItemDetalleSalida
            {
                IdProducto = producto.IdProducto,
                IdExistencia = existencia.IdExistencia,
                DescripcionProducto = producto.EtiquetaCombo,
                UnidadControl = existencia.UnidadControl,
                CodigoUbicacion = existencia.CodigoUbicacion,
                DecimalesPermitidos = existencia.DecimalesPermitidos,
                CantidadEntregada = _propuestaActual.CantidadSolicitada,
                CriterioRotacion = _propuestaActual.CriterioRotacion
            });

            _asignaciones.AddRange(_propuestaActual.Asignaciones);
            InvalidarPropuestaActual();
        }

        private void btnQuitarItem_Click(object? sender, EventArgs e)
        {
            if (dgvDetallesSalida.CurrentRow?.DataBoundItem is not ItemDetalleSalida seleccionado)
            {
                MessageBox.Show("Seleccione el ítem que desea quitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _detalles.Remove(seleccionado);
            for (int i = _asignaciones.Count - 1; i >= 0; i--)
            {
                if (_asignaciones[i].IdExistencia == seleccionado.IdExistencia)
                {
                    _asignaciones.RemoveAt(i);
                }
            }

            InvalidarPropuestaActual();
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private void btnConfirmar_Click(object? sender, EventArgs e)
        {
            if (cboLocalDestino.SelectedItem is not Local localDestino)
            {
                MessageBox.Show("Seleccione un local de destino activo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateOnly fechaCorte = DateOnly.FromDateTime(dtpFechaCorte.Value.Date);
            var detallesEnviados = new List<ItemDetalleSalida>(_detalles);

            var comando = new ComandoSalida
            {
                NumeroConfirmacion = _numeroConfirmacionActual,
                IdLocalDestino = localDestino.IdLocal,
                ResponsableRecepcion = txtResponsable.Text.Trim(),
                Conductor = txtConductor.Text.Trim(),
                Placa = txtPlaca.Text.Trim().ToUpperInvariant(),
                FechaCorte = fechaCorte,
                Detalles = detallesEnviados,
                Asignaciones = new List<AsignacionGrupoSalida>(_asignaciones)
            };

            ResultadoRegistro resultado = _servicios.Inventario.ConfirmarSalida(_sesion, comando);
            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo registrar la salida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mensajeFinal = ConstruirMensajeConfirmacion(resultado, detallesEnviados, fechaCorte);
            MessageBox.Show(mensajeFinal, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarTodo();
            ActualizarNumeroConfirmacion();
        }
    }
}
