using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Infraestructura
{
    public static class InicializadorBaseDatosSql
    {
        private const int VersionObjetivo = 13;

        private static readonly string[] ScriptsObjetos =
        {
            "02_Indices_Vistas.sql",
            "03a_SP_Sistema_Catalogos.sql",
            "03b_SP_Entradas_Stock.sql",
            "03c_SP_Salidas.sql",
            "03d_SP_Revisiones.sql",
            "03e_SP_Administracion.sql"
        };

        public static void AsegurarBaseDatos(ConexionSql conexionSql)
        {
            var constructorOriginal = new SqlConnectionStringBuilder(conexionSql.CadenaConexion);
            string baseDatos = constructorOriginal.InitialCatalog;

            if (string.IsNullOrWhiteSpace(baseDatos) ||
                !Regex.IsMatch(baseDatos, @"^[A-Za-z][A-Za-z0-9_]{0,127}$"))
            {
                throw new InvalidOperationException("El nombre de la base de datos en la cadena de conexión no es válido.");
            }

            var constructorMaster = new SqlConnectionStringBuilder(conexionSql.CadenaConexion)
            {
                InitialCatalog = "master",
                Pooling = false
            };

            string carpetaScripts = Path.Combine(AppContext.BaseDirectory, "db");

            using var conexion = new SqlConnection(constructorMaster.ConnectionString);
            conexion.Open();

            // Bloquea la actualización por sesión y crea la base de datos si no existe.
            string sqlCrearBd = $@"
DECLARE @resultado INT;
EXEC @resultado = sys.sp_getapplock @Resource = N'ElAhorrador.Esquema.{baseDatos}',
    @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 15000;
IF @resultado < 0 THROW 50100, N'No se pudo bloquear la actualización.', 1;
IF DB_ID(N'{baseDatos}') IS NULL CREATE DATABASE [{baseDatos}];";

            EjecutarComando(conexion, null, sqlCrearBd);

            conexion.ChangeDatabase(baseDatos);

            using SqlTransaction transaccion = conexion.BeginTransaction();
            try
            {
                EjecutarComando(conexion, transaccion, @"
IF OBJECT_ID(N'dbo.VersionEsquema', N'U') IS NULL
    CREATE TABLE dbo.VersionEsquema (Version INT PRIMARY KEY, Fecha DATETIME NOT NULL DEFAULT GETDATE());");

                int version = Convert.ToInt32(
                    EjecutarEscalar(conexion, transaccion, "SELECT ISNULL(MAX(Version), 0) FROM dbo.VersionEsquema;"));

                if (version > VersionObjetivo)
                {
                    throw new InvalidOperationException("La base pertenece a una versión posterior.");
                }

                if (version == VersionObjetivo)
                {
                    transaccion.Commit();
                    return;
                }

                int origen = Convert.ToInt32(EjecutarEscalar(conexion, transaccion, @"
SELECT CASE WHEN OBJECT_ID(N'dbo.Productos', N'U') IS NOT NULL THEN 12
            WHEN OBJECT_ID(N'dbo.Usuario', N'U') IS NOT NULL THEN 11
            WHEN (SELECT COUNT(*) FROM sys.tables) = 1 THEN 0 ELSE -1 END;"));

                if (origen < 0)
                {
                    throw new InvalidOperationException("El esquema preexistente no corresponde al inventario.");
                }

                AplicarScript(conexion, transaccion, carpetaScripts, "01_Esquema_Tablas.sql");

                if (origen == 11)
                {
                    CopiarUsuariosDesdeS11(conexion, transaccion);
                    AplicarScript(conexion, transaccion, carpetaScripts, "05_Migrar_S11.sql");
                }

                AplicarScript(conexion, transaccion, carpetaScripts, "06_Actualizar_S13.sql");

                foreach (string script in ScriptsObjetos)
                {
                    AplicarScript(conexion, transaccion, carpetaScripts, script);
                }

                if (origen == 0)
                {
                    AplicarScript(conexion, transaccion, carpetaScripts, "04_Datos_Semilla.sql");
                }

                EjecutarComando(conexion, transaccion, $"INSERT dbo.VersionEsquema (Version) VALUES ({VersionObjetivo});");
                transaccion.Commit();
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        private static void AplicarScript(
            SqlConnection conexion,
            SqlTransaction transaccion,
            string carpetaScripts,
            string nombreArchivo)
        {
            string ruta = Path.Combine(carpetaScripts, nombreArchivo);
            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException($"No se encontró el script requerido '{nombreArchivo}' en '{carpetaScripts}'.", ruta);
            }

            string contenido = File.ReadAllText(ruta, Encoding.UTF8);
            string[] lotes = Regex.Split(contenido, @"(?im)^[ \t]*GO[ \t]*(?:--[^\r\n]*)?\r?$");

            foreach (string lote in lotes)
            {
                if (!string.IsNullOrWhiteSpace(lote))
                {
                    EjecutarComando(conexion, transaccion, lote);
                }
            }
        }

        private static void CopiarUsuariosDesdeS11(SqlConnection conexion, SqlTransaction transaccion)
        {
            var filas = new DataTable();
            using (var cmdLectura = new SqlCommand(
                "SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, Estado, Contrasena FROM dbo.Usuario;",
                conexion,
                transaccion))
            using (SqlDataReader lector = cmdLectura.ExecuteReader())
            {
                filas.Load(lector);
            }

            EjecutarComando(conexion, transaccion, "SET IDENTITY_INSERT dbo.Usuarios ON;");

            const string sqlInsert = @"
INSERT dbo.Usuarios (IdUsuario, NombreUsuario, NombreCompleto, Rol, Estado, ContrasenaHash, SalContrasena, Iteraciones)
VALUES (@Id, @Usuario, @Nombre, @Rol, @Estado, @Hash, @Sal, 600000);";

            using (var cmdInsert = new SqlCommand(sqlInsert, conexion, transaccion))
            {
                foreach (DataRow fila in filas.Rows)
                {
                    string contrasena = Convert.ToString(fila["Contrasena"]) ?? string.Empty;
                    byte[] sal = RandomNumberGenerator.GetBytes(32);
                    byte[] hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, 600000, HashAlgorithmName.SHA256, 32);

                    try
                    {
                        cmdInsert.Parameters.Clear();
                        cmdInsert.Parameters.Add("@Id", SqlDbType.Int).Value = fila["IdUsuario"];
                        cmdInsert.Parameters.Add("@Usuario", SqlDbType.NVarChar, 40).Value = fila["NombreUsuario"];
                        cmdInsert.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = fila["NombreCompleto"];
                        cmdInsert.Parameters.Add("@Rol", SqlDbType.VarChar, 20).Value = fila["Rol"];
                        cmdInsert.Parameters.Add("@Estado", SqlDbType.Bit).Value = fila["Estado"];
                        cmdInsert.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;
                        cmdInsert.Parameters.Add("@Sal", SqlDbType.VarBinary, 32).Value = sal;
                        cmdInsert.ExecuteNonQuery();
                    }
                    finally
                    {
                        Array.Clear(hash);
                        Array.Clear(sal);
                    }
                }
            }

            EjecutarComando(conexion, transaccion, "SET IDENTITY_INSERT dbo.Usuarios OFF;");
        }

        private static void EjecutarComando(SqlConnection conexion, SqlTransaction? transaccion, string sql)
        {
            using var comando = new SqlCommand(sql, conexion, transaccion)
            {
                CommandTimeout = 120
            };
            comando.ExecuteNonQuery();
        }

        private static object? EjecutarEscalar(SqlConnection conexion, SqlTransaction? transaccion, string sql)
        {
            using var comando = new SqlCommand(sql, conexion, transaccion)
            {
                CommandTimeout = 120
            };
            return comando.ExecuteScalar();
        }
    }
}
