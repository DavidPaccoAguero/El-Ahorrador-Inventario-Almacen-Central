using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades.Intercambio;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Repositorios
{
    public sealed class RepositorioSistemaSql : IRepositorioSistema
    {
        private readonly ConexionSql _conexionSql;
        private readonly InicializadorBaseDatosSql _inicializador;

        public RepositorioSistemaSql(ConexionSql conexionSql, InicializadorBaseDatosSql inicializador)
        {
            _conexionSql = conexionSql;
            _inicializador = inicializador;
        }

        public ResultadoSaludSistema VerificarSalud()
        {
            try
            {
                _inicializador.AsegurarBaseDatosActualizada();

                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Sistema_VerificarSalud", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conexion.Open();
                using SqlDataReader lector = comando.ExecuteReader();

                if (!lector.Read())
                {
                    return new ResultadoSaludSistema
                    {
                        Exito = false,
                        Mensaje = "La base de datos no devolvió información de estado."
                    };
                }

                string bd = lector.GetString(lector.GetOrdinal("BaseDatos"));
                int usuarios = lector.GetInt32(lector.GetOrdinal("UsuariosActivos"));
                int productos = lector.GetInt32(lector.GetOrdinal("ProductosActivos"));
                int grupos = lector.GetInt32(lector.GetOrdinal("GruposConStock"));

                return new ResultadoSaludSistema
                {
                    Exito = true,
                    BaseDatos = bd,
                    UsuariosActivos = usuarios,
                    ProductosActivos = productos,
                    GruposConStock = grupos,
                    Mensaje = $"Conectado a '{bd}' ({usuarios} usuarios, {productos} productos, {grupos} grupos con stock)."
                };
            }
            catch (Exception ex)
            {
                return new ResultadoSaludSistema
                {
                    Exito = false,
                    Mensaje = ManejadorErroresSql.TraducirMensaje(ex, nameof(VerificarSalud))
                };
            }
        }
    }
}
