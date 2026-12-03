using System.Data;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio.Servicios;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class VistaCuentas : VistaRegistros
    {
        private (ServicioAdministracion Servicio, Sesion Sesion)? _contexto;

        public VistaCuentas()
        {
            InitializeComponent();
        }

        public VistaCuentas(ServicioAdministracion servicio, Sesion sesion) : this()
        {
            Vincular(servicio, sesion);
        }

        internal void Vincular(ServicioAdministracion servicio, Sesion sesion)
        {
            _contexto = (servicio, sesion);
        }

        private void VistaCuentas_Load(object? sender, EventArgs e) => Ejecutar(Cargar);
        private void btnNuevaCuenta_Click(object? sender, EventArgs e) => Ejecutar(() => Editar(null));
        private void btnEditarCuenta_Click(object? sender, EventArgs e) =>
            Ejecutar(() => Editar(Seleccion ?? throw new InvalidOperationException("Seleccione una cuenta.")));
        private void btnActualizar_Click(object? sender, EventArgs e) => Ejecutar(Cargar);

        private void Cargar()
        {
            if (_contexto is { } contexto)
            {
                Mostrar(contexto.Servicio.Cuentas(contexto.Sesion), "IdUsuario");
            }
        }

        private void Editar(DataRow? fila)
        {
            if (_contexto is not { } contexto)
            {
                return;
            }

            using var dialogo = new DialogoRegistro(fila is null ? "Nueva cuenta" : "Editar cuenta");
            var usuario = dialogo.Texto("Usuario", fila?.Field<string>("NombreUsuario"), 40);
            var nombre = dialogo.Texto("Nombre completo", fila?.Field<string>("NombreCompleto"), 120);
            var jefe = dialogo.Casilla("Rol de jefe de almacén", fila?.Field<string>("Rol") == "JEFE_ALMACEN");
            var activa = dialogo.Casilla("Cuenta activa", fila?.Field<bool>("Estado") ?? true);
            var clave = dialogo.Texto(fila is null ? "Contraseña" : "Nueva contraseña (opcional)", "", 128);
            clave.UseSystemPasswordChar = true;
            dialogo.Abrir(this, () => contexto.Servicio.GuardarCuenta(contexto.Sesion, new DatosCuenta(
                fila?.Field<int>("IdUsuario") ?? 0, usuario.Text, nombre.Text,
                jefe.Checked, activa.Checked, clave.Text)), Cargar);
        }
    }
}
