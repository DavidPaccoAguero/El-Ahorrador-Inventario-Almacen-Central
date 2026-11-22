using System;
using System.Windows.Forms;
using System.Threading;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ManejarExcepcionHiloUi;
            AppDomain.CurrentDomain.UnhandledException += ManejarExcepcionDominio;

            IServiciosAplicacion servicios = ServiciosAplicacion.CrearPorDefecto();
            Application.Run(new ContextoAplicacion(servicios));
        }

        private static void ManejarExcepcionHiloUi(object sender, ThreadExceptionEventArgs e)
        {
            UtilidadesUi.RegistrarErrorUi("HiloInterfaz", e.Exception);
            MessageBox.Show(
                "Ocurrió un problema inesperado en la ventana actual. El detalle técnico se guardó en el registro local.",
                "El Ahorrador",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void ManejarExcepcionDominio(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                UtilidadesUi.RegistrarErrorUi("DominioAplicacion", ex);
            }
        }
    }

    internal sealed class ContextoAplicacion : ApplicationContext
    {
        private readonly IServiciosAplicacion _servicios;

        public ContextoAplicacion(IServiciosAplicacion servicios)
        {
            _servicios = servicios;
            MostrarLogin();
        }

        protected override void OnMainFormClosed(object? sender, EventArgs e)
        {
        }

        private void MostrarLogin()
        {
            var login = new FrmLogin(_servicios);
            login.FormClosed += AlCerrarLogin;
            MainForm = login;
            login.Show();
        }

        private void AlCerrarLogin(object? sender, FormClosedEventArgs e)
        {
            if (sender is not FrmLogin login)
            {
                ExitThread();
                return;
            }

            Sesion? sesion = login.SesionIniciada;
            bool ingresoValido = login.DialogResult == DialogResult.OK && sesion != null;
            login.Dispose();

            if (ingresoValido && sesion != null)
            {
                MostrarPrincipal(sesion);
            }
            else
            {
                ExitThread();
            }
        }

        private void MostrarPrincipal(Sesion sesion)
        {
            var principal = new FrmPrincipal(_servicios, sesion);
            principal.FormClosed += AlCerrarPrincipal;
            MainForm = principal;
            principal.Show();
        }

        private void AlCerrarPrincipal(object? sender, FormClosedEventArgs e)
        {
            if (sender is not FrmPrincipal principal)
            {
                ExitThread();
                return;
            }

            bool volverALogin = principal.CerroSesionManualmente;
            principal.FinalizarSesion();
            principal.Dispose();

            if (volverALogin)
            {
                MostrarLogin();
            }
            else
            {
                ExitThread();
            }
        }
    }
}
