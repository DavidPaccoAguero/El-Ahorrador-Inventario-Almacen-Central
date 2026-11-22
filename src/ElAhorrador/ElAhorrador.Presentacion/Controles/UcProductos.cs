using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class UcProductos : UserControl, IVistaOperativa
    {
        private readonly IServiciosAplicacion _servicios;
        private readonly Sesion _sesion;
        private readonly Action<string>? _actualizarTitulo;

        private bool _cargandoCombos;
        private bool _cargandoGrilla;
        private Producto? _productoEnEdicion;
        private List<Existencia> _existenciasEnEdicion = new();
        private List<Ubicacion> _ubicacionesActivas = new();

        public bool TieneCambiosSinGuardar
        {
            get
            {
                if (!panelVistaNuevoProducto.Visible)
                {
                    return false;
                }

                if (_productoEnEdicion == null)
                {
                    return !string.IsNullOrWhiteSpace(txtProdCodigo.Text) ||
                           !string.IsNullOrWhiteSpace(txtProdNombre.Text) ||
                           !string.IsNullOrWhiteSpace(txtProdPresentacion.Text) ||
                           !string.IsNullOrWhiteSpace(txtProdDescripcion.Text);
                }

                int idCatActual = cboProdCategoria.SelectedItem is Categoria cat ? cat.IdCategoria : -1;
                int idConsActual = cboProdConservacion.SelectedItem is TipoConservacion cons ? cons.IdTipoConservacion : -1;

                return !string.Equals(txtProdCodigo.Text.Trim(), _productoEnEdicion.Codigo, StringComparison.OrdinalIgnoreCase) ||
                       !string.Equals(txtProdNombre.Text.Trim(), _productoEnEdicion.Nombre, StringComparison.Ordinal) ||
                       !string.Equals(txtProdPresentacion.Text.Trim(), _productoEnEdicion.PresentacionFisica, StringComparison.Ordinal) ||
                       !string.Equals(txtProdDescripcion.Text.Trim(), _productoEnEdicion.Descripcion, StringComparison.Ordinal) ||
                       idCatActual != _productoEnEdicion.IdCategoria ||
                       idConsActual != _productoEnEdicion.IdTipoConservacion ||
                       chkProdLote.Checked != _productoEnEdicion.ControlLote ||
                       chkProdVencimiento.Checked != _productoEnEdicion.ControlVencimiento;
            }
        }

        public UcProductos(
            IServiciosAplicacion servicios,
            Sesion sesion,
            Action<string>? actualizarTitulo = null)
        {
            _servicios = servicios;
            _sesion = sesion;
            _actualizarTitulo = actualizarTitulo;
            InitializeComponent();

            ConfigurarGrilla();
            btnNuevoProducto.Visible = _sesion.EsJefe;
            btnModificarProducto.Visible = _sesion.EsJefe;
            btnCambiarEstadoProducto.Visible = _sesion.EsJefe;

            panelVistaNuevoProducto.Visible = false;
            panelVistaProductos.Visible = true;
            _actualizarTitulo?.Invoke("Gestionar productos");

            CargarProductos();
        }

        private void ConfigurarGrilla()
        {
            UtilidadesUi.AplicarEstiloGrilla(dgvProductos);
            dgvProductos.Columns.Clear();
            dgvProductos.Columns.AddRange(new DataGridViewColumn[]
            {
                UtilidadesUi.ColumnaTexto(nameof(Producto.Codigo), "Código", 75),
                UtilidadesUi.ColumnaTexto(nameof(Producto.Nombre), "Producto", 170),
                UtilidadesUi.ColumnaTexto(nameof(Producto.NombreCategoria), "Categoría", 110),
                UtilidadesUi.ColumnaTexto(nameof(Producto.NombreClasificacion), "Clasificación", 115),
                UtilidadesUi.ColumnaTexto(nameof(Producto.NombreConservacion), "Conservación", 95),
                UtilidadesUi.ColumnaTexto(nameof(Producto.EstadoTexto), "Estado", 70, DataGridViewContentAlignment.MiddleCenter)
            });
        }

        private void CargarProductos(int? idProductoSeleccionar = null)
        {
            _cargandoGrilla = true;
            try
            {
                string filtro = txtBuscarProducto.Text.Trim();
                List<Producto> productos = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarProductos),
                    () => _servicios.Catalogos.ListarProductos(_sesion, filtro, false),
                    new List<Producto>());

                dgvProductos.DataSource = null;
                dgvProductos.DataSource = productos;

                if (idProductoSeleccionar.HasValue)
                {
                    foreach (DataGridViewRow fila in dgvProductos.Rows)
                    {
                        if (fila.DataBoundItem is Producto prod && prod.IdProducto == idProductoSeleccionar.Value)
                        {
                            fila.Selected = true;
                            dgvProductos.CurrentCell = fila.Cells[0];
                            break;
                        }
                    }
                }
            }
            finally
            {
                _cargandoGrilla = false;
            }

            ActualizarBotonesAccion();
        }

        private void ActualizarBotonesAccion()
        {
            if (!_sesion.EsJefe || dgvProductos.CurrentRow?.DataBoundItem is not Producto seleccionado)
            {
                btnModificarProducto.Enabled = false;
                btnCambiarEstadoProducto.Enabled = false;
                btnCambiarEstadoProducto.Text = "Desactivar";
                return;
            }

            btnModificarProducto.Enabled = seleccionado.Estado;
            btnCambiarEstadoProducto.Enabled = true;
            btnCambiarEstadoProducto.Text = seleccionado.Estado ? "Desactivar" : "Reactivar";
        }

        private void CargarCombosFormulario(bool esEdicion)
        {
            _cargandoCombos = true;
            try
            {
                List<Categoria> categorias = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCombosFormulario),
                    () => _servicios.Catalogos.ListarCategorias(_sesion, true),
                    new List<Categoria>());

                cboProdCategoria.DisplayMember = nameof(Categoria.EtiquetaCombo);
                cboProdCategoria.ValueMember = nameof(Categoria.IdCategoria);
                cboProdCategoria.DataSource = categorias;

                List<TipoConservacion> conservaciones = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCombosFormulario),
                    () => _servicios.Catalogos.ListarTiposConservacion(_sesion, true),
                    new List<TipoConservacion>());

                cboProdConservacion.DisplayMember = nameof(TipoConservacion.EtiquetaCombo);
                cboProdConservacion.ValueMember = nameof(TipoConservacion.IdTipoConservacion);
                cboProdConservacion.DataSource = conservaciones;

                if (!esEdicion)
                {
                    List<UnidadMedida> unidades = UtilidadesUi.EjecutarLecturaSegura(
                        nameof(CargarCombosFormulario),
                        () => _servicios.Catalogos.ListarUnidadesStock(_sesion, true),
                        new List<UnidadMedida>());

                    cboProdUnidadInicial.DisplayMember = nameof(UnidadMedida.EtiquetaCombo);
                    cboProdUnidadInicial.ValueMember = nameof(UnidadMedida.IdUnidadMedida);
                    cboProdUnidadInicial.DataSource = unidades;
                }
                else
                {
                    _ubicacionesActivas = UtilidadesUi.EjecutarLecturaSegura(
                        nameof(CargarCombosFormulario),
                        () => _servicios.Catalogos.ListarUbicaciones(_sesion, true),
                        new List<Ubicacion>());
                }
            }
            finally
            {
                _cargandoCombos = false;
            }
        }

        private void ConfigurarModoFormulario(bool esEdicion)
        {
            lblProdUnidad.Visible = !esEdicion;
            cboProdUnidadInicial.Visible = !esEdicion;
            lblProdUbicacion.Visible = !esEdicion;
            cboProdUbicacionInicial.Visible = !esEdicion;

            lblAsociacionesTitulo.Visible = esEdicion;
            lblAsociacionesDetalle.Visible = esEdicion;
        }

        private void ActualizarCompatibilidadSegunModo()
        {
            if (cboProdCategoria.SelectedItem is not Categoria categoria ||
                cboProdConservacion.SelectedItem is not TipoConservacion conservacion)
            {
                txtProdClasificacion.Clear();
                cboProdUbicacionInicial.DataSource = null;
                lblCompatibilidad.Text = string.Empty;
                return;
            }

            txtProdClasificacion.Text = categoria.RequiereAislamiento
                ? $"{categoria.NombreClasificacion} (aislada)"
                : categoria.NombreClasificacion;

            if (_productoEnEdicion == null)
            {
                List<Ubicacion> compatibles = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(ActualizarCompatibilidadSegunModo),
                    () => _servicios.Catalogos.ListarUbicacionesCompatibles(
                        _sesion,
                        categoria.IdCategoria,
                        conservacion.IdTipoConservacion),
                    new List<Ubicacion>());

                cboProdUbicacionInicial.DataSource = null;
                cboProdUbicacionInicial.DisplayMember = nameof(Ubicacion.EtiquetaCombo);
                cboProdUbicacionInicial.ValueMember = nameof(Ubicacion.IdUbicacion);
                cboProdUbicacionInicial.DataSource = compatibles;

                if (compatibles.Count == 0)
                {
                    lblCompatibilidad.ForeColor = Color.Firebrick;
                    lblCompatibilidad.Text = "No hay ubicaciones activas compatibles para la categoría y conservación elegidas.";
                }
                else
                {
                    lblCompatibilidad.ForeColor = Color.FromArgb(35, 107, 78);
                    lblCompatibilidad.Text = $"{compatibles.Count} ubicación(es) física(s) compatible(s) disponible(s).";
                }

                return;
            }

            var productoEvaluado = new Producto
            {
                IdCategoria = categoria.IdCategoria,
                IdClasificacion = categoria.IdClasificacion,
                NombreClasificacion = categoria.NombreClasificacion,
                RequiereAislamiento = categoria.RequiereAislamiento,
                IdTipoConservacion = conservacion.IdTipoConservacion,
                NombreConservacion = conservacion.Nombre
            };

            foreach (Existencia ex in _existenciasEnEdicion)
            {
                Ubicacion? ubi = BuscarUbicacionPorId(_ubicacionesActivas, ex.IdUbicacion);
                if (ubi != null)
                {
                    var validacion = productoEvaluado.ValidarCompatibilidadUbicacion(ubi);
                    if (!validacion.EsValida)
                    {
                        lblCompatibilidad.ForeColor = Color.Firebrick;
                        lblCompatibilidad.Text = validacion.MensajeError;
                        return;
                    }
                }
            }

            lblCompatibilidad.ForeColor = Color.FromArgb(35, 107, 78);
            lblCompatibilidad.Text = "La categoría y conservación seleccionadas son compatibles con las ubicaciones asociadas del producto.";
        }

        private static Ubicacion? BuscarUbicacionPorId(List<Ubicacion> ubicaciones, int idUbicacion)
        {
            foreach (Ubicacion ubicacion in ubicaciones)
            {
                if (ubicacion.IdUbicacion == idUbicacion)
                {
                    return ubicacion;
                }
            }

            return null;
        }

        private static string ConstruirResumenAsociaciones(List<Existencia> existencias)
        {
            if (existencias.Count == 0)
            {
                return "Sin unidades ni ubicaciones activas asociadas.";
            }

            var unidades = new List<string>();
            var ubicaciones = new List<string>();

            foreach (Existencia ex in existencias)
            {
                if (!unidades.Contains(ex.UnidadControl))
                {
                    unidades.Add(ex.UnidadControl);
                }

                string etiquetaUbicacion = $"{ex.CodigoUbicacion} - {ex.NombreUbicacion}";
                if (!ubicaciones.Contains(etiquetaUbicacion))
                {
                    ubicaciones.Add(etiquetaUbicacion);
                }
            }

            return $"Unidades: {string.Join(" · ", unidades)}\r\nUbicaciones: {string.Join(" · ", ubicaciones)}";
        }

        private void LimpiarCamposFormulario()
        {
            _productoEnEdicion = null;
            _existenciasEnEdicion = new List<Existencia>();
            txtProdCodigo.Clear();
            txtProdNombre.Clear();
            txtProdPresentacion.Clear();
            txtProdDescripcion.Clear();
            lblAsociacionesDetalle.Text = string.Empty;
            lblCompatibilidad.Text = string.Empty;
            chkProdLote.Checked = true;
            chkProdVencimiento.Checked = true;
        }

        private void MostrarListaProductos(int? idProductoSeleccionar = null)
        {
            LimpiarCamposFormulario();
            panelVistaNuevoProducto.Visible = false;
            panelVistaProductos.Visible = true;
            _actualizarTitulo?.Invoke("Gestionar productos");
            CargarProductos(idProductoSeleccionar);
        }

        private void txtBuscarProducto_TextChanged(object? sender, EventArgs e)
        {
            CargarProductos();
        }

        private void dgvProductos_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_cargandoGrilla)
            {
                ActualizarBotonesAccion();
            }
        }

        private void btnNuevoProducto_Click(object? sender, EventArgs e)
        {
            LimpiarCamposFormulario();
            ConfigurarModoFormulario(esEdicion: false);
            CargarCombosFormulario(esEdicion: false);
            ActualizarCompatibilidadSegunModo();

            panelVistaProductos.Visible = false;
            panelVistaNuevoProducto.Visible = true;
            _actualizarTitulo?.Invoke("Agregar · Gestionar productos");
            txtProdCodigo.Focus();
        }

        private void btnModificarProducto_Click(object? sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is not Producto seleccionado)
            {
                MessageBox.Show("Seleccione un producto de la lista para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!seleccionado.Estado)
            {
                MessageBox.Show("No se puede modificar un producto inactivo. Reactívelo primero si desea editarlo.", "Producto inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LimpiarCamposFormulario();
            _productoEnEdicion = seleccionado;
            ConfigurarModoFormulario(esEdicion: true);
            CargarCombosFormulario(esEdicion: true);

            _existenciasEnEdicion = UtilidadesUi.EjecutarLecturaSegura(
                nameof(btnModificarProducto_Click),
                () => _servicios.Catalogos.ListarExistenciasPorProducto(_sesion, seleccionado.IdProducto, true),
                new List<Existencia>());

            _cargandoCombos = true;
            try
            {
                txtProdCodigo.Text = seleccionado.Codigo;
                txtProdNombre.Text = seleccionado.Nombre;
                txtProdPresentacion.Text = seleccionado.PresentacionFisica;
                txtProdDescripcion.Text = seleccionado.Descripcion;
                chkProdLote.Checked = seleccionado.ControlLote;
                chkProdVencimiento.Checked = seleccionado.ControlVencimiento;

                cboProdCategoria.SelectedValue = seleccionado.IdCategoria;
                cboProdConservacion.SelectedValue = seleccionado.IdTipoConservacion;
            }
            finally
            {
                _cargandoCombos = false;
            }

            lblAsociacionesDetalle.Text = ConstruirResumenAsociaciones(_existenciasEnEdicion);
            ActualizarCompatibilidadSegunModo();

            panelVistaProductos.Visible = false;
            panelVistaNuevoProducto.Visible = true;
            _actualizarTitulo?.Invoke("Modificar · Gestionar productos");
            txtProdNombre.Focus();
        }

        private void btnCambiarEstadoProducto_Click(object? sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is not Producto seleccionado)
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool nuevoEstado = !seleccionado.Estado;
            string accion = nuevoEstado ? "reactivar" : "desactivar";
            string tituloConfirm = nuevoEstado ? "Reactivar producto" : "Desactivar producto";

            DialogResult confirmacion = MessageBox.Show(
                $"¿Desea {accion} el producto '{seleccionado.Codigo} - {seleccionado.Nombre}'?",
                tituloConfirm,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            ResultadoRegistro resultado = _servicios.Catalogos.CambiarEstadoProducto(_sesion, seleccionado.IdProducto, nuevoEstado);
            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo cambiar el estado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(resultado.Mensaje, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarProductos(seleccionado.IdProducto);
        }

        private void cboProdCategoria_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargandoCombos)
            {
                ActualizarCompatibilidadSegunModo();
            }
        }

        private void cboProdConservacion_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargandoCombos)
            {
                ActualizarCompatibilidadSegunModo();
            }
        }

        private void btnGuardarProducto_Click(object? sender, EventArgs e)
        {
            if (cboProdCategoria.SelectedItem is not Categoria categoria ||
                cboProdConservacion.SelectedItem is not TipoConservacion conservacion)
            {
                MessageBox.Show("Complete los datos obligatorios del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultadoRegistro resultado;
            int? idSeleccionar = null;

            if (_productoEnEdicion == null)
            {
                if (cboProdUnidadInicial.SelectedItem is not UnidadMedida unidad)
                {
                    MessageBox.Show("Seleccione una unidad de control de stock activa.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboProdUbicacionInicial.SelectedItem is not Ubicacion ubicacion)
                {
                    MessageBox.Show(
                        "No existe una ubicación física compatible seleccionada para esta categoría y conservación.",
                        "Compatibilidad física",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var datosNuevo = new DatosNuevoProducto
                {
                    Codigo = txtProdCodigo.Text.Trim(),
                    Nombre = txtProdNombre.Text.Trim(),
                    PresentacionFisica = txtProdPresentacion.Text.Trim(),
                    Descripcion = txtProdDescripcion.Text.Trim(),
                    IdCategoria = categoria.IdCategoria,
                    IdTipoConservacion = conservacion.IdTipoConservacion,
                    ControlLote = chkProdLote.Checked,
                    ControlVencimiento = chkProdVencimiento.Checked,
                    IdUnidadMedidaInicial = unidad.IdUnidadMedida,
                    IdUbicacionInicial = ubicacion.IdUbicacion
                };

                resultado = _servicios.Catalogos.RegistrarProducto(_sesion, datosNuevo);
                idSeleccionar = resultado.Exito ? resultado.IdGenerado : null;
            }
            else
            {
                var datosMod = new DatosModificarProducto
                {
                    IdProducto = _productoEnEdicion.IdProducto,
                    Codigo = txtProdCodigo.Text.Trim(),
                    Nombre = txtProdNombre.Text.Trim(),
                    PresentacionFisica = txtProdPresentacion.Text.Trim(),
                    Descripcion = txtProdDescripcion.Text.Trim(),
                    IdCategoria = categoria.IdCategoria,
                    IdTipoConservacion = conservacion.IdTipoConservacion,
                    ControlLote = chkProdLote.Checked,
                    ControlVencimiento = chkProdVencimiento.Checked
                };

                resultado = _servicios.Catalogos.ModificarProducto(_sesion, datosMod);
                idSeleccionar = _productoEnEdicion.IdProducto;
            }

            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(resultado.Mensaje, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MostrarListaProductos(idSeleccionar);
        }

        private void btnCancelarProducto_Click(object? sender, EventArgs e)
        {
            MostrarListaProductos(_productoEnEdicion?.IdProducto);
        }
    }
}
