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

        private readonly IServiciosAplicacion _servicios;
        private readonly Sesion _sesion;
        private bool _cargando;

        public bool TieneCambiosSinGuardar => false;

        public UcStock(IServiciosAplicacion servicios, Sesion sesion)
        {
            _servicios = servicios;
            _sesion = sesion;
            InitializeComponent();

            ConfigurarGrillas();
            CargarCatalogos();
            ConsultarExistencias();
        }

        private void ConfigurarGrillas()
        {
            UtilidadesUi.AplicarEstiloGrilla(dgvExistencias);
            dgvExistencias.Columns.Clear();
            dgvExistencias.Columns.AddRange(new DataGridViewColumn[]
            {
                UtilidadesUi.ColumnaTexto(nameof(FilaStock.NombreProducto), "Producto", 210),
                UtilidadesUi.ColumnaTexto(nameof(FilaStock.UnidadControl), "Unidad", 85, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(FilaStock.CodigoUbicacion), "Ubicación", 90, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(FilaStock.RegistradaTexto), "Registrada", 90, DataGridViewContentAlignment.MiddleRight),
                UtilidadesUi.ColumnaTexto(nameof(FilaStock.HabilitadaTexto), "Habilitada", 90, DataGridViewContentAlignment.MiddleRight)
            });

            UtilidadesUi.AplicarEstiloGrilla(dgvGrupos);
            dgvGrupos.Columns.Clear();
            dgvGrupos.Columns.AddRange(new DataGridViewColumn[]
            {
                UtilidadesUi.ColumnaTexto(nameof(FilaGrupoStock.GrupoLote), "Grupo / lote", 130),
                UtilidadesUi.ColumnaTexto(nameof(FilaGrupoStock.RecepcionTexto), "Recepción", 90, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(FilaGrupoStock.VencimientoTexto), "Vencimiento", 95, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(FilaGrupoStock.VerificacionTexto), "Verificación", 95, DataGridViewContentAlignment.MiddleCenter),
                UtilidadesUi.ColumnaTexto(nameof(FilaGrupoStock.CantidadTexto), "Cantidad", 80, DataGridViewContentAlignment.MiddleRight),
                UtilidadesUi.ColumnaTexto(nameof(FilaGrupoStock.CondicionDespacho), "Condición", 155)
            });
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

        private void ConsultarExistencias()
        {
            int? idProducto = cboFiltroProducto.SelectedItem is OpcionFiltro fp ? fp.Id : null;
            int? idUbicacion = cboFiltroUbicacion.SelectedItem is OpcionFiltro fu ? fu.Id : null;

            var filtro = new FiltroStock
            {
                IdProducto = idProducto,
                IdUbicacion = idUbicacion,
                FechaCorte = DateOnly.FromDateTime(dtpFechaCorte.Value.Date),
                Pagina = 1,
                TamanoPagina = 200
            };

            List<FilaStock> existencias = UtilidadesUi.EjecutarLecturaSegura(
                nameof(ConsultarExistencias),
                () => _servicios.Inventario.ConsultarExistencias(_sesion, filtro),
                new List<FilaStock>());

            dgvExistencias.DataSource = null;
            dgvExistencias.DataSource = existencias;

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

            DateOnly fechaCorte = DateOnly.FromDateTime(dtpFechaCorte.Value.Date);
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
