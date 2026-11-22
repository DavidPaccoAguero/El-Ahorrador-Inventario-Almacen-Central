using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Infraestructura
{
    public sealed class InicializadorBaseDatosSql
    {
        private static readonly Regex SeparadorGo = new(
            @"^\s*GO\s*(--.*)?$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private readonly ConexionSql _conexionSql;
        private readonly object _bloqueo = new();
        private bool _verificado;

        public InicializadorBaseDatosSql(ConexionSql conexionSql)
        {
            _conexionSql = conexionSql;
        }

        public void AsegurarBaseDatosActualizada()
        {
            if (!_conexionSql.Configuracion.AutoInicializarBaseDatos || _verificado)
            {
                return;
            }

            lock (_bloqueo)
            {
                if (_verificado)
                {
                    return;
                }

                if (EsquemaEstaActualizado())
                {
                    _verificado = true;
                    return;
                }

                string? carpetaScripts = ResolverCarpetaScripts();
                if (string.IsNullOrWhiteSpace(carpetaScripts))
                {
                    throw new InvalidOperationException(
                        "No se encontró la carpeta de scripts SQL necesaria para inicializar la base de datos.");
                }

                string[] archivos = Directory.GetFiles(carpetaScripts, "*.sql");
                Array.Sort(archivos, CompararPorNombreArchivo);

                bool tieneSemilla = false;
                foreach (string ruta in archivos)
                {
                    if (Path.GetFileName(ruta).Equals("04_Datos_Semilla.sql", StringComparison.OrdinalIgnoreCase))
                    {
                        tieneSemilla = true;
                        break;
                    }
                }

                if (archivos.Length == 0 || !tieneSemilla)
                {
                    throw new InvalidOperationException(
                        $"No se encontró '04_Datos_Semilla.sql' en la carpeta '{carpetaScripts}'.");
                }

                SqlConnection.ClearAllPools();

                using SqlConnection conexion = _conexionSql.CrearConexionMasterSinPool();
                conexion.Open();

                foreach (string archivo in archivos)
                {
                    string contenido = File.ReadAllText(archivo, Encoding.UTF8);
                    string[] lotes = SeparadorGo.Split(contenido);

                    foreach (string lote in lotes)
                    {
                        string bloque = lote.Trim();
                        if (string.IsNullOrWhiteSpace(bloque) || bloque.StartsWith("--"))
                        {
                            continue;
                        }

                        using var comando = new SqlCommand(bloque, conexion)
                        {
                            CommandTimeout = 120
                        };
                        comando.ExecuteNonQuery();
                    }
                }

                SqlConnection.ClearAllPools();
                _verificado = true;
            }
        }

        private static int CompararPorNombreArchivo(string rutaA, string rutaB)
        {
            return StringComparer.OrdinalIgnoreCase.Compare(
                Path.GetFileName(rutaA),
                Path.GetFileName(rutaB));
        }

        private bool EsquemaEstaActualizado()
        {
            string nombreBd = _conexionSql.ObtenerNombreBaseDatos();

            using SqlConnection conexion = _conexionSql.CrearConexionMasterSinPool();
            conexion.Open();

            using var comando = new SqlCommand(@"
                SELECT CASE
                    WHEN DB_ID(@NombreBd) IS NOT NULL
                     AND OBJECT_ID(@TablaClave, N'U') IS NOT NULL
                     AND OBJECT_ID(@SpSalud, N'P') IS NOT NULL
                     AND OBJECT_ID(@SpConservacion, N'P') IS NOT NULL
                     AND OBJECT_ID(@SpModificarProd, N'P') IS NOT NULL
                     AND OBJECT_ID(@SpEstadoProd, N'P') IS NOT NULL
                     AND OBJECT_ID(@SpListarClasif, N'P') IS NOT NULL
                     AND OBJECT_ID(@SpRegistrarCat, N'P') IS NOT NULL
                     AND OBJECT_ID(@SpModificarCat, N'P') IS NOT NULL
                     AND OBJECT_ID(@SpEstadoCat, N'P') IS NOT NULL
                    THEN 1 ELSE 0
                END;", conexion);

            comando.Parameters.Add(new SqlParameter("@NombreBd", System.Data.SqlDbType.NVarChar, 128) { Value = nombreBd });
            comando.Parameters.Add(new SqlParameter("@TablaClave", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.ZonasConservacion" });
            comando.Parameters.Add(new SqlParameter("@SpSalud", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Sistema_VerificarSalud" });
            comando.Parameters.Add(new SqlParameter("@SpConservacion", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Catalogo_ListarTiposConservacion" });
            comando.Parameters.Add(new SqlParameter("@SpModificarProd", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Producto_ModificarAtomico" });
            comando.Parameters.Add(new SqlParameter("@SpEstadoProd", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Producto_CambiarEstado" });
            comando.Parameters.Add(new SqlParameter("@SpListarClasif", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Catalogo_ListarClasificaciones" });
            comando.Parameters.Add(new SqlParameter("@SpRegistrarCat", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Categoria_RegistrarAtomico" });
            comando.Parameters.Add(new SqlParameter("@SpModificarCat", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Categoria_ModificarAtomico" });
            comando.Parameters.Add(new SqlParameter("@SpEstadoCat", System.Data.SqlDbType.NVarChar, 256) { Value = $"{nombreBd}.dbo.usp_Categoria_CambiarEstado" });

            object? resultado = comando.ExecuteScalar();
            if (resultado == null || Convert.ToInt32(resultado) != 1)
            {
                return false;
            }

            using SqlConnection conexionApp = _conexionSql.CrearConexion();
            conexionApp.Open();

            using var cmdUsuarios = new SqlCommand("SELECT COUNT(*) FROM dbo.Usuarios;", conexionApp);
            int totalUsuarios = Convert.ToInt32(cmdUsuarios.ExecuteScalar());
            return totalUsuarios > 0;
        }

        private string? ResolverCarpetaScripts()
        {
            string nombreCarpeta = _conexionSql.Configuracion.CarpetaScripts;
            string rutaSalida = Path.Combine(AppContext.BaseDirectory, nombreCarpeta);
            if (Directory.Exists(rutaSalida))
            {
                return rutaSalida;
            }

            var directorio = new DirectoryInfo(AppContext.BaseDirectory);
            for (int nivel = 0; nivel < 6 && directorio != null; nivel++)
            {
                string candidata = Path.Combine(directorio.FullName, nombreCarpeta);
                if (Directory.Exists(candidata))
                {
                    return candidata;
                }

                directorio = directorio.Parent;
            }

            return null;
        }
    }
}
