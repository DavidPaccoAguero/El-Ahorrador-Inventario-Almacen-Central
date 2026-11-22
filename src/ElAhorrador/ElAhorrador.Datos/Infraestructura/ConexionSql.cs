using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Infraestructura
{
    public sealed class ConfiguracionBaseDatos
    {
        public string CadenaConexion { get; set; } =
            @"Server=(localdb)\MSSQLLocalDB;Database=ElAhorrador;Integrated Security=True;TrustServerCertificate=True;";
        public bool AutoInicializarBaseDatos { get; set; } = true;
        public string CarpetaScripts { get; set; } = "db";
    }

    public sealed class ConexionSql
    {
        public ConfiguracionBaseDatos Configuracion { get; }

        public ConexionSql(ConfiguracionBaseDatos? configuracion = null)
        {
            Configuracion = configuracion ?? CargarDesdeArchivo();
        }

        public SqlConnection CrearConexion()
        {
            return new SqlConnection(Configuracion.CadenaConexion);
        }

        public SqlConnection CrearConexionMasterSinPool()
        {
            var constructor = new SqlConnectionStringBuilder(Configuracion.CadenaConexion)
            {
                InitialCatalog = "master",
                Pooling = false
            };

            return new SqlConnection(constructor.ConnectionString);
        }

        public string ObtenerNombreBaseDatos()
        {
            var constructor = new SqlConnectionStringBuilder(Configuracion.CadenaConexion);
            return string.IsNullOrWhiteSpace(constructor.InitialCatalog)
                ? "ElAhorrador"
                : constructor.InitialCatalog;
        }

        private static ConfiguracionBaseDatos CargarDesdeArchivo()
        {
            var defecto = new ConfiguracionBaseDatos();
            string rutaArchivo = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

            if (!File.Exists(rutaArchivo))
            {
                return defecto;
            }

            try
            {
                using JsonDocument documento = JsonDocument.Parse(File.ReadAllText(rutaArchivo));
                if (!documento.RootElement.TryGetProperty("BaseDatos", out JsonElement seccion))
                {
                    return defecto;
                }

                if (seccion.TryGetProperty("CadenaConexion", out JsonElement cadena) &&
                    !string.IsNullOrWhiteSpace(cadena.GetString()))
                {
                    defecto.CadenaConexion = cadena.GetString()!;
                }

                if (seccion.TryGetProperty("AutoInicializarBaseDatos", out JsonElement autoInit) &&
                    (autoInit.ValueKind == JsonValueKind.True || autoInit.ValueKind == JsonValueKind.False))
                {
                    defecto.AutoInicializarBaseDatos = autoInit.GetBoolean();
                }

                if (seccion.TryGetProperty("CarpetaScripts", out JsonElement carpeta) &&
                    !string.IsNullOrWhiteSpace(carpeta.GetString()))
                {
                    defecto.CarpetaScripts = carpeta.GetString()!;
                }
            }
            catch
            {
                return new ConfiguracionBaseDatos();
            }

            return defecto;
        }
    }
}
