using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Infraestructura;

public sealed class ConexionSql
{
    private const string CadenaPredeterminada =
        @"Server=(localdb)\MSSQLLocalDB;Database=ElAhorrador;Integrated Security=True;TrustServerCertificate=True;";
    private readonly string _cadena;

    public ConexionSql(string? cadena = null)
    {
        string ruta = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (cadena is null && File.Exists(ruta))
        {
            using var configuracion = JsonDocument.Parse(File.ReadAllText(ruta));
            cadena = configuracion.RootElement.GetProperty("BaseDatos").GetProperty("CadenaConexion").GetString();
        }

        _cadena = string.IsNullOrWhiteSpace(cadena) ? CadenaPredeterminada : cadena;
    }

    public string CadenaConexion => _cadena;

    public SqlConnection CrearConexion() => new(_cadena);
}
