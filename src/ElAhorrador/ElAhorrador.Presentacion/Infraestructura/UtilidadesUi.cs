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

        public static void AplicarEstiloGrilla(DataGridView grilla)
        {
            grilla.AutoGenerateColumns = false;
            grilla.EnableHeadersVisualStyles = false;
            grilla.BorderStyle = BorderStyle.None;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.GridColor = Color.FromArgb(234, 238, 236);
            grilla.BackgroundColor = Color.White;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grilla.ColumnHeadersHeight = 36;
            grilla.RowTemplate.Height = 34;

            grilla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 240, 235);
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 45, 38);
            grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 235);
            grilla.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 45, 38);

            grilla.DefaultCellStyle.BackColor = Color.White;
            grilla.DefaultCellStyle.ForeColor = Color.FromArgb(45, 60, 52);
            grilla.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            grilla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 245, 241);
            grilla.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 77, 59);
        }

        public static DataGridViewTextBoxColumn ColumnaTexto(
            string propiedad,
            string titulo,
            float peso = 100f,
            DataGridViewContentAlignment alineacion = DataGridViewContentAlignment.MiddleLeft)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = propiedad,
                HeaderText = titulo,
                FillWeight = peso,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = alineacion }
            };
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
