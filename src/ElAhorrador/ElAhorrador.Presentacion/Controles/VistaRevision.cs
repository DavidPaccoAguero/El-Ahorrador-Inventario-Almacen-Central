using System.ComponentModel;
using System.Data;
using ElAhorrador.Negocio.Servicios;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class VistaRevision : VistaRegistros
    {
        private (ServicioAdministracion Servicio, Sesion Sesion)? _contexto;
        private bool _soloVencimientos;

        public VistaRevision()
        {
            InitializeComponent();
        }

        public VistaRevision(ServicioAdministracion servicio, Sesion sesion, bool vencimientos) : this()
        {
            SoloVencimientos = vencimientos;
            Vincular(servicio, sesion);
        }

        [Category("Comportamiento")]
        [DefaultValue(false)]
        [Description("Muestra la verificación de vencimientos en lugar de las decisiones sobre ajustes y pérdidas.")]
        public bool SoloVencimientos
        {
            get => _soloVencimientos;
            set
            {
                _soloVencimientos = value;
                btnVerificarFecha.Visible = value;
                btnAutorizar.Visible = !value;
                btnRechazar.Visible = !value;
            }
        }

        internal void Vincular(ServicioAdministracion servicio, Sesion sesion)
        {
            _contexto = (servicio, sesion);
        }

        private void VistaRevision_Load(object? sender, EventArgs e) => Ejecutar(Cargar);
        private void btnActualizar_Click(object? sender, EventArgs e) => Ejecutar(Cargar);
        private void btnAutorizar_Click(object? sender, EventArgs e) => Ejecutar(() => Revisar(true));
        private void btnRechazar_Click(object? sender, EventArgs e) => Ejecutar(() => Revisar(false));
        private void btnVerificarFecha_Click(object? sender, EventArgs e) => Ejecutar(() => Revisar(true));

        private void Cargar()
        {
            if (_contexto is { } contexto)
            {
                Mostrar(contexto.Servicio.Pendientes(contexto.Sesion, SoloVencimientos));
            }
        }

        private void Revisar(bool autoriza)
        {
            if (_contexto is not { } contexto)
            {
                return;
            }

            int id = Seleccion?.Field<int>("Código") ?? 0;
            if (id == 0)
            {
                throw new InvalidOperationException("Seleccione un registro pendiente.");
            }

            string titulo = SoloVencimientos ? "Verificar vencimiento" : autoriza ? "Autorizar solicitud" : "Rechazar solicitud";
            using var dialogo = new DialogoRegistro($"{titulo} {id}");
            var motivo = dialogo.Texto("Observación", "", 300, multilinea: true);
            DateTimePicker? fecha = null;
            if (SoloVencimientos)
            {
                fecha = new DateTimePicker { Format = DateTimePickerFormat.Short };
                dialogo.Campo("Fecha comprobada", fecha);
            }

            dialogo.Abrir(this, () =>
            {
                if (fecha is not null)
                {
                    contexto.Servicio.Verificar(contexto.Sesion, id, fecha.Value, motivo.Text);
                }
                else
                {
                    contexto.Servicio.Decidir(contexto.Sesion, id, autoriza, motivo.Text);
                }
            }, Cargar);
        }
    }
}
