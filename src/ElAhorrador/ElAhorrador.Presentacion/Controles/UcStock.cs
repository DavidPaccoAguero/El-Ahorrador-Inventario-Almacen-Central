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
    public partial class UcStock : UserControl, IVistaOperativa
    {
        private sealed class OpcionFiltro
        {
            public int? Id { get; set; }
            public string Texto { get; set; } = string.Empty;
        }

        private readonly IServiciosAplicacion _servicios = null!;
        private readonly Sesion _sesion = null!;
        private bool _cargando;
        private const int TamanoPagina = 100;
        private int _pagina = 1;
        private FiltroStock? _filtro;
        public bool TieneCambiosSinGuardar => false;

        public UcStock()
        {
            InitializeComponent();
        }

        public UcStock(IServiciosAplicacion servicios, Sesion sesion) : this()
        {
            _servicios = servicios;
            _sesion = sesion;
            CargarCatalogos();
            ConsultarExistencias();
        }

        private void CargarCatalogos()
        {
            _cargando = true;
            try
            {
                List<Producto> productos = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogos),
                    () => _servicios.Catalogos.ListarProductos(_sesion, string.Empty, true),
                    new List<Producto>());

                var opcionesProductos = new List<OpcionFiltro> { new() { Id = null, Texto = "Todos los productos" } };
                foreach (Producto prod in productos)
                {
                    opcionesProductos.Add(new OpcionFiltro { Id = prod.IdProducto, Texto = prod.EtiquetaCombo });
                }

                cboFiltroProducto.DisplayMember = nameof(OpcionFiltro.Texto);
                cboFiltroProducto.ValueMember = nameof(OpcionFiltro.Id);
                cboFiltroProducto.DataSource = opcionesProductos;

                List<Ubicacion> ubicaciones = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogos),
                    () => _servicios.Catalogos.ListarUbicaciones(_sesion, true),
                    new List<Ubicacion>());

                var opcionesUbicaciones = new List<OpcionFiltro> { new() { Id = null, Texto = "Todas las ubicaciones" } };
                foreach (Ubicacion ubi in ubicaciones)
                {
                    opcionesUbicaciones.Add(new OpcionFiltro { Id = ubi.IdUbicacion, Texto = ubi.EtiquetaCombo });
                }

                cboFiltroUbicacion.DisplayMember = nameof(OpcionFiltro.Texto);
                cboFiltroUbicacion.ValueMember = nameof(OpcionFiltro.Id);
                cboFiltroUbicacion.DataSource = opcionesUbicaciones;

                List<UnidadMedida> todasUnidades = UtilidadesUi.EjecutarLecturaSegura(
                    nameof(CargarCatalogos),
                    () => _servicios.Catalogos.ListarUnidadesMedida(_sesion, true),
                    new List<UnidadMedida>());

                var unidadesEq = new List<UnidadMedida>();
                foreach (UnidadMedida unidad in todasUnidades)
                {
                    if (unidad.AdmiteEquivalencia)
                    {
                        unidadesEq.Add(unidad);
                    }
                }

                cboUnidadOrigen.DisplayMember = nameof(UnidadMedida.EtiquetaCombo);
                cboUnidadOrigen.ValueMember = nameof(UnidadMedida.IdUnidadMedida);
                cboUnidadOrigen.DataSource = new List<UnidadMedida>(unidadesEq);

                cboUnidadDestino.DisplayMember = nameof(UnidadMedida.EtiquetaCombo);
                cboUnidadDestino.ValueMember = nameof(UnidadMedida.IdUnidadMedida);
                cboUnidadDestino.DataSource = new List<UnidadMedida>(unidadesEq);

                if (cboUnidadDestino.Items.Count > 1)
                {
                    cboUnidadDestino.SelectedIndex = 1;
                }

                dtpFechaCorte.Value = DateTime.Today;
            }
            finally
            {
                _cargando = false;
            }
        }

        private void ConsultarExistencias(int pagina = 1, bool aplicarFiltros = true)
        {
            if (aplicarFiltros || _filtro is null)
            {
                _filtro = new FiltroStock
                {
                    IdProducto = (cboFiltroProducto.SelectedItem as OpcionFiltro)?.Id,
                    IdUbicacion = (cboFiltroUbicacion.SelectedItem as OpcionFiltro)?.Id,
                    FechaCorte = DateOnly.FromDateTime(dtpFechaCorte.Value),
                    TamanoPagina = TamanoPagina
                };
            }
            _filtro.Pagina = pagina;

            List<FilaStock>? existencias = UtilidadesUi.EjecutarLecturaSegura<List<FilaStock>?>(
                nameof(ConsultarExistencias), () => _servicios.Inventario.ConsultarExistencias(_sesion, _filtro), null);
            if (existencias is null)
                return;
            if (existencias.Count == 0 && pagina > 1)
            {
                ConsultarExistencias();
                return;
            }

            _pagina = pagina;
            int total = existencias.FirstOrDefault()?.TotalFilas ?? 0;
            int paginas = Math.Max(1, (int)Math.Ceiling((double)total / TamanoPagina));
            lblPagina.Text = $"Página {pagina} de {paginas} · {total} existencias";
            btnAnterior.Enabled = pagina > 1;
            btnSiguiente.Enabled = pagina < paginas;
            _cargando = true;
            dgvExistencias.DataSource = existencias;
            _cargando = false;
            CargarGruposDeSeleccion();
        }

        private void CargarGruposDeSeleccion()
        {
            if (dgvExistencias.CurrentRow?.DataBoundItem is not FilaStock fila)
            {
                dgvGrupos.DataSource = null;
                lblGruposTitulo.Text = "Grupos";
                return;
            }

            DateOnly fechaCorte = _filtro?.FechaCorte ?? DateOnly.FromDateTime(dtpFechaCorte.Value);
            List<FilaGrupoStock> grupos = UtilidadesUi.EjecutarLecturaSegura(
                nameof(CargarGruposDeSeleccion),
                () => _servicios.Inventario.ConsultarGrupos(_sesion, fila.IdExistencia, fechaCorte, chkSoloConSaldo.Checked),
                new List<FilaGrupoStock>());

            lblGruposTitulo.Text = $"Grupos · {fila.UnidadControl} ({fila.CodigoUbicacion})";
            dgvGrupos.DataSource = null;
            dgvGrupos.DataSource = grupos;
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            ConsultarExistencias();
        }

        private void btnAnterior_Click(object? sender, EventArgs e) => ConsultarExistencias(_pagina - 1, false);

        private void btnSiguiente_Click(object? sender, EventArgs e) => ConsultarExistencias(_pagina + 1, false);

        private void dgvExistencias_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                CargarGruposDeSeleccion();
            }
        }

        private void chkSoloConSaldo_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_cargando)
            {
                CargarGruposDeSeleccion();
            }
        }

        private void btnVerEquivalencia_Click(object? sender, EventArgs e)
        {
            if (cboUnidadOrigen.SelectedItem is not UnidadMedida origen ||
                cboUnidadDestino.SelectedItem is not UnidadMedida destino)
            {
                lblResultadoEq.ForeColor = Color.Firebrick;
                lblResultadoEq.Text = "Seleccione las unidades de origen y destino.";
                return;
            }

            var solicitud = new SolicitudEquivalencia
            {
                Cantidad = nudCantidadEq.Value,
                IdUnidadOrigen = origen.IdUnidadMedida,
                IdUnidadDestino = destino.IdUnidadMedida
            };

            ResultadoEquivalencia resultado = UtilidadesUi.EjecutarLecturaSegura(
                nameof(btnVerEquivalencia_Click),
                () => _servicios.Inventario.CalcularEquivalenciaInformativa(_sesion, solicitud),
                new ResultadoEquivalencia
                {
                    Exito = false,
                    Mensaje = "No se pudo calcular la equivalencia por un problema de conexión."
                },
                mostrarAviso: false);

            lblResultadoEq.ForeColor = resultado.Exito ? Color.FromArgb(35, 107, 78) : Color.Firebrick;
            lblResultadoEq.Text = resultado.Mensaje;
        }
    }
}
