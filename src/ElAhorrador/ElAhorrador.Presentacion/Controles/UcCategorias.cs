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
    public partial class UcCategorias : UserControl, IVistaOperativa
    {
        private sealed class OpcionPadre
        {
            public int? IdCategoria { get; set; }
            public int? IdClasificacion { get; set; }
            public string Texto { get; set; } = string.Empty;
        }

        private readonly IServiciosAplicacion _servicios;
        private readonly Sesion _sesion;
        private readonly Action<string>? _actualizarTitulo;

        private bool _cargandoCombos;
        private bool _cargandoGrilla;
        private Categoria? _categoriaEnEdicion;

        public bool TieneCambiosSinGuardar
        {
            get
            {
                if (!panelVistaFormularioCat.Visible)
                {
                    return false;
                }

                int? idPadreActual = cboCategoriaSuperiorCat.SelectedItem is OpcionPadre op ? op.IdCategoria : null;
                int idClasifActual = cboClasificacionCat.SelectedItem is Clasificacion cl ? cl.IdClasificacion : 0;

                if (_categoriaEnEdicion == null)
                {
                    return !string.IsNullOrWhiteSpace(txtNombreCat.Text) ||
                           !string.IsNullOrWhiteSpace(txtDescripcionCat.Text) ||
                           idPadreActual.HasValue;
                }

                return !string.Equals(txtNombreCat.Text.Trim(), _categoriaEnEdicion.Nombre, StringComparison.Ordinal) ||
                       !string.Equals(txtDescripcionCat.Text.Trim(), _categoriaEnEdicion.Descripcion, StringComparison.Ordinal) ||
                       idPadreActual != _categoriaEnEdicion.IdCategoriaSuperior ||
                       idClasifActual != _categoriaEnEdicion.IdClasificacion;
            }
        }

        public UcCategorias(
            IServiciosAplicacion servicios,
            Sesion sesion,
            Action<string>? actualizarTitulo = null)
        {
            _servicios = servicios;
            _sesion = sesion;
            _actualizarTitulo = actualizarTitulo;
            InitializeComponent();

            ConfigurarGrilla();
            btnNuevaCategoria.Visible = _sesion.EsJefe;
            btnModificarCat.Visible = _sesion.EsJefe;
            btnCambiarEstadoCat.Visible = _sesion.EsJefe;

            panelVistaFormularioCat.Visible = false;
            panelVistaListaCat.Visible = true;
            _actualizarTitulo?.Invoke("Gestionar categorías");

            CargarCategorias();
        }

        private void ConfigurarGrilla()
        {
            UtilidadesUi.AplicarEstiloGrilla(dgvCategorias);
            dgvCategorias.Columns.Clear();
            dgvCategorias.Columns.AddRange(new DataGridViewColumn[]
            {
                UtilidadesUi.ColumnaTexto(nameof(Categoria.Nombre), "Categoría", 170),
                UtilidadesUi.ColumnaTexto(nameof(Categoria.CategoriaSuperiorTexto), "Categoría superior", 145),
                UtilidadesUi.ColumnaTexto(nameof(Categoria.NombreClasificacion), "Clasificación", 140),
                UtilidadesUi.ColumnaTexto(nameof(Categoria.Descripcion), "Descripción", 230),
                UtilidadesUi.ColumnaTexto(nameof(Categoria.EstadoTexto), "Estado", 75, DataGridViewContentAlignment.MiddleCenter)
            });
        }

        private void CargarCategorias(int? idCategoriaSeleccionar = null)
        {
            _cargandoGrilla = true;
            try
            {
                string filtro = txtBuscarCategoria.Text.Trim();
                List<Categoria> categorias = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCategorias),
                    () => _servicios.Catalogos.ListarCategorias(_sesion, false, filtro),
                    new List<Categoria>());

                dgvCategorias.DataSource = null;
                dgvCategorias.DataSource = categorias;

                if (idCategoriaSeleccionar.HasValue)
                {
                    foreach (DataGridViewRow fila in dgvCategorias.Rows)
                    {
                        if (fila.DataBoundItem is Categoria cat && cat.IdCategoria == idCategoriaSeleccionar.Value)
                        {
                            fila.Selected = true;
                            dgvCategorias.CurrentCell = fila.Cells[0];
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
            if (!_sesion.EsJefe || dgvCategorias.CurrentRow?.DataBoundItem is not Categoria seleccionada)
            {
                btnModificarCat.Enabled = false;
                btnCambiarEstadoCat.Enabled = false;
                btnCambiarEstadoCat.Text = "Desactivar";
                return;
            }

            btnModificarCat.Enabled = seleccionada.Estado;
            btnCambiarEstadoCat.Enabled = true;
            btnCambiarEstadoCat.Text = seleccionada.Estado ? "Desactivar" : "Reactivar";
        }

        private void CargarCombosFormulario(int? idCategoriaExcluida)
        {
            _cargandoCombos = true;
            try
            {
                List<Clasificacion> clasificaciones = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCombosFormulario),
                    () => _servicios.Catalogos.ListarClasificaciones(_sesion, true),
                    new List<Clasificacion>());

                cboClasificacionCat.DataSource = null;
                cboClasificacionCat.DisplayMember = nameof(Clasificacion.EtiquetaCombo);
                cboClasificacionCat.ValueMember = nameof(Clasificacion.IdClasificacion);
                cboClasificacionCat.DataSource = clasificaciones;

                List<Categoria> categoriasActivas = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCombosFormulario),
                    () => _servicios.Catalogos.ListarCategorias(_sesion, true, string.Empty),
                    new List<Categoria>());

                HashSet<int> excluidas = ObtenerSubarbolExcluido(categoriasActivas, idCategoriaExcluida);

                var opcionesPadre = new List<OpcionPadre>
                {
                    new() { IdCategoria = null, IdClasificacion = null, Texto = "— Ninguna (categoría raíz) —" }
                };

                foreach (Categoria cat in categoriasActivas)
                {
                    if (excluidas.Contains(cat.IdCategoria))
                    {
                        continue;
                    }

                    opcionesPadre.Add(new OpcionPadre
                    {
                        IdCategoria = cat.IdCategoria,
                        IdClasificacion = cat.IdClasificacion,
                        Texto = cat.EtiquetaCombo
                    });
                }

                cboCategoriaSuperiorCat.DataSource = null;
                cboCategoriaSuperiorCat.DisplayMember = nameof(OpcionPadre.Texto);
                cboCategoriaSuperiorCat.DataSource = opcionesPadre;
            }
            finally
            {
                _cargandoCombos = false;
            }

            ActualizarHerenciaClasificacion();
        }

        private static HashSet<int> ObtenerSubarbolExcluido(List<Categoria> categorias, int? idRaiz)
        {
            var excluidas = new HashSet<int>();
            if (!idRaiz.HasValue)
            {
                return excluidas;
            }

            excluidas.Add(idRaiz.Value);
            bool huboCambios = true;
            while (huboCambios)
            {
                huboCambios = false;
                foreach (Categoria cat in categorias)
                {
                    if (cat.IdCategoriaSuperior.HasValue &&
                        excluidas.Contains(cat.IdCategoriaSuperior.Value) &&
                        excluidas.Add(cat.IdCategoria))
                    {
                        huboCambios = true;
                    }
                }
            }

            return excluidas;
        }

        private void SeleccionarClasificacionPorId(int idClasificacion)
        {
            for (int i = 0; i < cboClasificacionCat.Items.Count; i++)
            {
                if (cboClasificacionCat.Items[i] is Clasificacion cl && cl.IdClasificacion == idClasificacion)
                {
                    cboClasificacionCat.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SeleccionarPadrePorId(int? idCategoriaSuperior)
        {
            for (int i = 0; i < cboCategoriaSuperiorCat.Items.Count; i++)
            {
                if (cboCategoriaSuperiorCat.Items[i] is OpcionPadre op && op.IdCategoria == idCategoriaSuperior)
                {
                    cboCategoriaSuperiorCat.SelectedIndex = i;
                    return;
                }
            }

            if (cboCategoriaSuperiorCat.Items.Count > 0)
            {
                cboCategoriaSuperiorCat.SelectedIndex = 0;
            }
        }

        private void ActualizarHerenciaClasificacion()
        {
            if (cboCategoriaSuperiorCat.SelectedItem is OpcionPadre padre && padre.IdCategoria.HasValue)
            {
                cboClasificacionCat.Enabled = false;
                if (padre.IdClasificacion.HasValue)
                {
                    SeleccionarClasificacionPorId(padre.IdClasificacion.Value);
                }

                lblReglaJerarquiaCat.ForeColor = Color.FromArgb(35, 107, 78);
                lblReglaJerarquiaCat.Text = "Subcategoría: la clasificación se hereda automáticamente de la categoría superior.";
            }
            else
            {
                cboClasificacionCat.Enabled = true;
                lblReglaJerarquiaCat.ForeColor = Color.FromArgb(80, 95, 85);
                lblReglaJerarquiaCat.Text = "Categoría raíz: seleccione la clasificación que heredará esta categoría y sus subcategorías.";
            }
        }

        private void LimpiarCamposFormulario()
        {
            _categoriaEnEdicion = null;
            txtNombreCat.Clear();
            txtDescripcionCat.Clear();
            lblReglaJerarquiaCat.Text = string.Empty;
        }

        private void MostrarListaCategorias(int? idCategoriaSeleccionar = null)
        {
            LimpiarCamposFormulario();
            panelVistaFormularioCat.Visible = false;
            panelVistaListaCat.Visible = true;
            _actualizarTitulo?.Invoke("Gestionar categorías");
            CargarCategorias(idCategoriaSeleccionar);
        }

        private void txtBuscarCategoria_TextChanged(object? sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void dgvCategorias_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_cargandoGrilla)
            {
                ActualizarBotonesAccion();
            }
        }

        private void cboCategoriaSuperiorCat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_cargandoCombos)
            {
                ActualizarHerenciaClasificacion();
            }
        }

        private void btnNuevaCategoria_Click(object? sender, EventArgs e)
        {
            LimpiarCamposFormulario();
            CargarCombosFormulario(idCategoriaExcluida: null);
            panelVistaListaCat.Visible = false;
            panelVistaFormularioCat.Visible = true;
            _actualizarTitulo?.Invoke("Agregar · Gestionar categorías");
            txtNombreCat.Focus();
        }

        private void btnModificarCat_Click(object? sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow?.DataBoundItem is not Categoria seleccionada)
            {
                MessageBox.Show("Seleccione una categoría de la lista para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!seleccionada.Estado)
            {
                MessageBox.Show("No se puede modificar una categoría inactiva. Reactívela primero si desea editarla.", "Categoría inactiva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LimpiarCamposFormulario();
            _categoriaEnEdicion = seleccionada;
            CargarCombosFormulario(idCategoriaExcluida: seleccionada.IdCategoria);

            _cargandoCombos = true;
            try
            {
                txtNombreCat.Text = seleccionada.Nombre;
                txtDescripcionCat.Text = seleccionada.Descripcion;
                SeleccionarPadrePorId(seleccionada.IdCategoriaSuperior);
                SeleccionarClasificacionPorId(seleccionada.IdClasificacion);
            }
            finally
            {
                _cargandoCombos = false;
            }

            ActualizarHerenciaClasificacion();
            panelVistaListaCat.Visible = false;
            panelVistaFormularioCat.Visible = true;
            _actualizarTitulo?.Invoke("Modificar · Gestionar categorías");
            txtNombreCat.Focus();
        }

        private void btnCambiarEstadoCat_Click(object? sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow?.DataBoundItem is not Categoria seleccionada)
            {
                MessageBox.Show("Seleccione una categoría de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool nuevoEstado = !seleccionada.Estado;
            string accion = nuevoEstado ? "reactivar" : "desactivar";
            string titulo = nuevoEstado ? "Reactivar categoría" : "Desactivar categoría";

            DialogResult confirmacion = MessageBox.Show(
                $"¿Desea {accion} la categoría '{seleccionada.Nombre}'?",
                titulo,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            ResultadoRegistro resultado = _servicios.Catalogos.CambiarEstadoCategoria(_sesion, seleccionada.IdCategoria, nuevoEstado);
            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo cambiar el estado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(resultado.Mensaje, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarCategorias(seleccionada.IdCategoria);
        }

        private void btnGuardarCat_Click(object? sender, EventArgs e)
        {
            if (cboClasificacionCat.SelectedItem is not Clasificacion clasificacion)
            {
                MessageBox.Show("Seleccione una clasificación activa válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? idPadre = cboCategoriaSuperiorCat.SelectedItem is OpcionPadre op ? op.IdCategoria : null;
            ResultadoRegistro resultado;
            int? idSeleccionar = null;

            if (_categoriaEnEdicion == null)
            {
                var datosNuevo = new DatosNuevaCategoria
                {
                    Nombre = txtNombreCat.Text.Trim(),
                    Descripcion = txtDescripcionCat.Text.Trim(),
                    IdClasificacion = clasificacion.IdClasificacion,
                    IdCategoriaSuperior = idPadre
                };

                resultado = _servicios.Catalogos.RegistrarCategoria(_sesion, datosNuevo);
                idSeleccionar = resultado.Exito ? resultado.IdGenerado : null;
            }
            else
            {
                var datosMod = new DatosModificarCategoria
                {
                    IdCategoria = _categoriaEnEdicion.IdCategoria,
                    Nombre = txtNombreCat.Text.Trim(),
                    Descripcion = txtDescripcionCat.Text.Trim(),
                    IdClasificacion = clasificacion.IdClasificacion,
                    IdCategoriaSuperior = idPadre
                };

                resultado = _servicios.Catalogos.ModificarCategoria(_sesion, datosMod);
                idSeleccionar = _categoriaEnEdicion.IdCategoria;
            }

            if (!resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(resultado.Mensaje, "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MostrarListaCategorias(idSeleccionar);
        }

        private void btnCancelarCat_Click(object? sender, EventArgs e)
        {
            MostrarListaCategorias(_categoriaEnEdicion?.IdCategoria);
        }
    }
}
