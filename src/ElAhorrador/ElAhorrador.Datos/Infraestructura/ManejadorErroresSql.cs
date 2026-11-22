using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Infraestructura
{
    public static class ManejadorErroresSql
    {
        private static readonly object BloqueoLog = new();

        public static string TraducirMensaje(Exception excepcion, string contexto)
        {
            if (excepcion is SqlException sqlEx)
            {
                // Códigos 50001..50999 corresponden a validaciones de negocio emitidas por los procedimientos almacenados.
                if (sqlEx.Number >= 50001 && sqlEx.Number <= 50999)
                {
                    return sqlEx.Message;
                }

                RegistrarEnLog(contexto, sqlEx);

                return sqlEx.Number switch
                {
                    2601 or 2627 => "Ya existe un registro con los mismos datos únicos.",
                    547 => "La operación no puede completarse porque incumple una regla de integridad de datos.",
                    1205 => "Se detectó una operación simultánea sobre los mismos datos. Intente nuevamente.",
                    -1 or 2 or 53 or 4060 or 18456 =>
                        "No se pudo conectar con SQL Server. Verifique que la instancia configurada en appsettings.json esté activa.",
                    _ => "Ocurrió un error al comunicarse con la base de datos. Intente nuevamente."
                };
            }

            RegistrarEnLog(contexto, excepcion);
            return "Ocurrió un error interno inesperado al procesar la operación.";
        }

        public static void RegistrarEnLog(string contexto, Exception excepcion)
        {
            try
            {
                string carpetaLogs = Path.Combine(AppContext.BaseDirectory, "logs");
                Directory.CreateDirectory(carpetaLogs);

                string rutaLog = Path.Combine(carpetaLogs, "errores.log");
                var entrada = new StringBuilder();
                entrada.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Contexto: {contexto}");
                entrada.AppendLine($"Tipo: {excepcion.GetType().FullName}");
                entrada.AppendLine($"Mensaje: {excepcion.Message}");
                if (excepcion is SqlException sqlEx)
                {
                    entrada.AppendLine($"SqlError: {sqlEx.Number} | Procedimiento: {sqlEx.Procedure} | Línea: {sqlEx.LineNumber}");
                }
                entrada.AppendLine(new string('-', 70));

                lock (BloqueoLog)
                {
                    File.AppendAllText(rutaLog, entrada.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // El fallo de escritura del archivo de log no debe interrumpir la aplicación.
            }
        }
    }
}
