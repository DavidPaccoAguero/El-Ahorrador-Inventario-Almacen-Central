using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion
{
    public partial class FrmLogin : Form
    {
        private readonly IServiciosAplicacion _servicios = null!;
        private bool _baseDatosLista;

        public Sesion? SesionIniciada { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        public FrmLogin(IServiciosAplicacion servicios) : this()
        {
            _servicios = servicios;
        }

        private async void FrmLogin_Shown(object? sender, EventArgs e)
        {
            await VerificarBaseDatosAsync();
        }

        private async void btnReintentar_Click(object? sender, EventArgs e)
        {
            await VerificarBaseDatosAsync();
        }

        private async Task VerificarBaseDatosAsync()
        {
            if (_servicios is null)
            {
                return;
            }

            _baseDatosLista = false;
            btnIngresar.Enabled = false;
            btnReintentar.Visible = false;
            lblEstadoBd.ForeColor = Color.FromArgb(90, 105, 95);
            lblEstadoBd.Text = "Verificando e inicializando base de datos...";
            Cursor = Cursors.WaitCursor;

            try
            {
                ResultadoSaludSistema salud = await Task.Run(() => _servicios.Sistema.VerificarSalud());

                if (IsDisposed)
                {
                    return;
                }

                if (salud.Exito)
                {
                    _baseDatosLista = true;
                    btnIngresar.Enabled = true;
                    lblEstadoBd.ForeColor = Color.FromArgb(35, 107, 78);
                    lblEstadoBd.Text = salud.Mensaje;
                    txtUsuario.Focus();
                }
                else
                {
                    lblEstadoBd.ForeColor = Color.Firebrick;
                    lblEstadoBd.Text = salud.Mensaje;
                    btnReintentar.Visible = true;
                }
            }
            catch (Exception ex)
            {
                UtilidadesUi.RegistrarErrorUi(nameof(VerificarBaseDatosAsync), ex);
                if (!IsDisposed)
                {
                    lblEstadoBd.ForeColor = Color.Firebrick;
                    lblEstadoBd.Text = "No se pudo verificar la conexión con la base de datos.";
                    btnReintentar.Visible = true;
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private async void btnIngresar_Click(object? sender, EventArgs e)
        {
            if (!_baseDatosLista)
            {
                return;
            }

            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show(
                    "Ingrese su usuario y contraseña.",
                    "No se pudo iniciar sesión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            btnIngresar.Enabled = false;
            txtUsuario.Enabled = false;
            txtContrasena.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                ResultadoSesion resultado = await Task.Run(() => _servicios.Usuarios.IniciarSesion(usuario, contrasena));

                if (IsDisposed)
                {
                    return;
                }

                if (!resultado.Exito || resultado.Usuario == null)
                {
                    MessageBox.Show(
                        resultado.Mensaje,
                        "No se pudo iniciar sesión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                    return;
                }

                SesionIniciada = Sesion.IniciarDesde(resultado.Usuario);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                UtilidadesUi.RegistrarErrorUi(nameof(btnIngresar_Click), ex);
                if (!IsDisposed)
                {
                    MessageBox.Show(
                        "No se pudo completar el inicio de sesión.",
                        "No se pudo iniciar sesión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && DialogResult != DialogResult.OK)
                {
                    Cursor = Cursors.Default;
                    btnIngresar.Enabled = true;
                    txtUsuario.Enabled = true;
                    txtContrasena.Enabled = true;
                }
            }
        }
    }
}
