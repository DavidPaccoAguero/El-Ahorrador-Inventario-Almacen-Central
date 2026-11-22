using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Intercambio;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Repositorios
{
    public sealed class RepositorioRevisionSql : IRepositorioRevision
    {
        private readonly ConexionSql _conexionSql;

        public RepositorioRevisionSql(ConexionSql conexionSql)
        {
            _conexionSql = conexionSql;
        }

        public int SiguienteNumeroConfirmacion(int idUsuario)
        {
            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Revision_SiguienteConfirmacion", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });

            conexion.Open();
            object? valor = comando.ExecuteScalar();
            return valor == null || valor == DBNull.Value ? 1 : Convert.ToInt32(valor);
        }

        public ResultadoRegistro RegistrarAjusteAtomico(int idUsuario, ComandoAjuste comandoAjuste)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Revision_RegistrarAjusteAtomico", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuarioRegistro", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@NumeroConfirmacion", SqlDbType.Int) { Value = comandoAjuste.NumeroConfirmacion });
                comando.Parameters.Add(new SqlParameter("@ReferenciaOrigen", SqlDbType.NVarChar, 80) { Value = comandoAjuste.ReferenciaOrigen.Trim() });
                comando.Parameters.Add(new SqlParameter("@RenglonOrigen", SqlDbType.Int) { Value = comandoAjuste.RenglonOrigen });
                comando.Parameters.Add(new SqlParameter("@IdExistencia", SqlDbType.Int) { Value = comandoAjuste.IdExistencia });
                comando.Parameters.Add(new SqlParameter("@DireccionAjuste", SqlDbType.VarChar, 12) { Value = ConversorEnumeraciones.ASql(comandoAjuste.Direccion) });
                comando.Parameters.Add(new SqlParameter("@IdGrupoAfectado", SqlDbType.Int)
                {
                    Value = comandoAjuste.IdGrupoAfectado.HasValue ? comandoAjuste.IdGrupoAfectado.Value : DBNull.Value
                });
                comando.Parameters.Add(new SqlParameter("@Cantidad", SqlDbType.Decimal)
                {
                    Precision = 18,
                    Scale = 3,
                    Value = comandoAjuste.Cantidad
                });
                comando.Parameters.Add(new SqlParameter("@Motivo", SqlDbType.NVarChar, 300) { Value = comandoAjuste.Motivo.Trim() });
                comando.Parameters.Add(new SqlParameter("@LoteNuevoGrupo", SqlDbType.NVarChar, 60)
                {
                    Value = string.IsNullOrWhiteSpace(comandoAjuste.LoteNuevoGrupo) ? DBNull.Value : comandoAjuste.LoteNuevoGrupo.Trim()
                });
                comando.Parameters.Add(new SqlParameter("@VencimientoNuevoGrupo", SqlDbType.Date)
                {
                    Value = comandoAjuste.VencimientoNuevoGrupo.HasValue
                        ? comandoAjuste.VencimientoNuevoGrupo.Value.ToDateTime(TimeOnly.MinValue)
                        : DBNull.Value
                });
                comando.Parameters.Add(new SqlParameter("@VencimientoPendiente", SqlDbType.Bit) { Value = comandoAjuste.VencimientoPendiente });
                comando.Parameters.Add(new SqlParameter("@FechaCorte", SqlDbType.Date) { Value = comandoAjuste.FechaCorte.ToDateTime(TimeOnly.MinValue) });

                var paramId = new SqlParameter("@IdOperacionGenerado", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var paramYaReg = new SqlParameter("@YaRegistrada", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                comando.Parameters.Add(paramId);
                comando.Parameters.Add(paramYaReg);

                conexion.Open();
                comando.ExecuteNonQuery();

                int idGenerado = Convert.ToInt32(paramId.Value);
                bool yaExistia = Convert.ToBoolean(paramYaReg.Value);
                string codigo = $"AJ-{idGenerado:D5}";
                string mensaje = yaExistia
                    ? $"El ajuste {codigo} ya había sido registrado anteriormente."
                    : $"Ajuste {codigo} registrado en estado PENDIENTE de revisión del Jefe.";

                return ResultadoRegistro.Ok(idGenerado, codigo, mensaje, yaExistia);
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(RegistrarAjusteAtomico)));
            }
        }

        public ResultadoRegistro RegistrarPerdidaAtomico(int idUsuario, ComandoPerdida comandoPerdida)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Revision_RegistrarPerdidaAtomico", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuarioRegistro", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@NumeroConfirmacion", SqlDbType.Int) { Value = comandoPerdida.NumeroConfirmacion });
                comando.Parameters.Add(new SqlParameter("@ReferenciaOrigen", SqlDbType.NVarChar, 80) { Value = comandoPerdida.ReferenciaOrigen.Trim() });
                comando.Parameters.Add(new SqlParameter("@RenglonOrigen", SqlDbType.Int) { Value = comandoPerdida.RenglonOrigen });
                comando.Parameters.Add(new SqlParameter("@IdExistencia", SqlDbType.Int) { Value = comandoPerdida.IdExistencia });
                comando.Parameters.Add(new SqlParameter("@IdGrupoAfectado", SqlDbType.Int) { Value = comandoPerdida.IdGrupoAfectado });
                comando.Parameters.Add(new SqlParameter("@Cantidad", SqlDbType.Decimal)
                {
                    Precision = 18,
                    Scale = 3,
                    Value = comandoPerdida.Cantidad
                });
                comando.Parameters.Add(new SqlParameter("@TipoPerdida", SqlDbType.NVarChar, 80) { Value = comandoPerdida.TipoPerdida.Trim() });
                comando.Parameters.Add(new SqlParameter("@Motivo", SqlDbType.NVarChar, 300)
                {
                    Value = string.IsNullOrWhiteSpace(comandoPerdida.Motivo) ? DBNull.Value : comandoPerdida.Motivo.Trim()
                });

                var paramId = new SqlParameter("@IdOperacionGenerado", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var paramYaReg = new SqlParameter("@YaRegistrada", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                comando.Parameters.Add(paramId);
                comando.Parameters.Add(paramYaReg);

                conexion.Open();
                comando.ExecuteNonQuery();

                int idGenerado = Convert.ToInt32(paramId.Value);
                bool yaExistia = Convert.ToBoolean(paramYaReg.Value);
                string codigo = $"PE-{idGenerado:D5}";
                string mensaje = yaExistia
                    ? $"La pérdida {codigo} ya había sido registrada anteriormente."
                    : $"Pérdida {codigo} registrada en estado PENDIENTE de revisión del Jefe (grupo bloqueado para salidas).";

                return ResultadoRegistro.Ok(idGenerado, codigo, mensaje, yaExistia);
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(RegistrarPerdidaAtomico)));
            }
        }
    }
}
