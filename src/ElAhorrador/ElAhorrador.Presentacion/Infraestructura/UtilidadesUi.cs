using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace ElAhorrador.Presentacion.Infraestructura
{
    public static class UtilidadesUi
    {
        private static readonly object BloqueoLog = new();

        public static T EjecutarLecturaSegura<T>(
            string contexto,
            Func<T> operacion,
            T valorPorDefecto,
            bool mostrarAviso = true)
        {
            try
            {
                return operacion();
            }
            catch (InvalidOperationException ex)
            {
                RegistrarErrorUi(contexto, ex);
                if (mostrarAviso)
                {
                    MessageBox.Show(ex.Message, "Sesión o estado inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return valorPorDefecto;
            }
            catch (Exception ex)
            {
                RegistrarErrorUi(contexto, ex);
                if (mostrarAviso)
                {
                    MessageBox.Show(
                        "No se pudieron cargar los datos desde la base de datos. Verifique la conexión e intente nuevamente.",
                        "Error de conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return valorPorDefecto;
            }
        }

        public static void ConfigurarNumericoPorDecimales(
            NumericUpDown control,
            byte decimalesPermitidos,
            decimal minimo = 0m,
            decimal maximo = 999999m)
        {
            decimal valorActual = control.Value;
            control.DecimalPlaces = decimalesPermitidos;
            control.Increment = decimalesPermitidos == 0 ? 1m : 0.1m;
            control.Minimum = minimo;
            control.Maximum = maximo;

            if (decimalesPermitidos == 0)
            {
                valorActual = decimal.Truncate(valorActual);
            }

            if (valorActual < minimo) valorActual = minimo;
            if (valorActual > maximo) valorActual = maximo;
            control.Value = valorActual;
        }

        public static void RegistrarErrorUi(string contexto, Exception excepcion)
        {
            try
            {
                string carpetaLogs = Path.Combine(AppContext.BaseDirectory, "logs");
                Directory.CreateDirectory(carpetaLogs);

                string ruta = Path.Combine(carpetaLogs, "ui_errores.log");
                var sb = new StringBuilder();
                sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Contexto: {contexto}");
                sb.AppendLine($"Tipo: {excepcion.GetType().FullName}");
                sb.AppendLine($"Mensaje: {excepcion.Message}");
                sb.AppendLine(new string('-', 70));

                lock (BloqueoLog)
                {
                    File.AppendAllText(ruta, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
            }
        }
    }
}
