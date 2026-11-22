using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Repositorios
{
    public sealed class RepositorioUsuariosSql : IRepositorioUsuarios
    {
        private readonly ConexionSql _conexionSql;

        public RepositorioUsuariosSql(ConexionSql conexionSql)
        {
            _conexionSql = conexionSql;
        }

        public Usuario? ObtenerPorNombreUsuario(string nombreUsuario)
        {
            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Usuario_ObtenerPorNombre", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };

            comando.Parameters.Add(new SqlParameter("@NombreUsuario", SqlDbType.NVarChar, 40)
            {
                Value = nombreUsuario.Trim()
            });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            if (!lector.Read())
            {
                return null;
            }

            return new Usuario
            {
                IdUsuario = lector.GetInt32(lector.GetOrdinal("IdUsuario")),
                NombreUsuario = lector.GetString(lector.GetOrdinal("NombreUsuario")),
                NombreCompleto = lector.GetString(lector.GetOrdinal("NombreCompleto")),
                Rol = ConversorEnumeraciones.ARolUsuario(lector.GetString(lector.GetOrdinal("Rol"))),
                ContrasenaHash = lector.GetFieldValue<byte[]>(lector.GetOrdinal("ContrasenaHash")),
                SalContrasena = lector.GetFieldValue<byte[]>(lector.GetOrdinal("SalContrasena")),
                Iteraciones = lector.GetInt32(lector.GetOrdinal("Iteraciones")),
                Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
            };
        }
    }
}
