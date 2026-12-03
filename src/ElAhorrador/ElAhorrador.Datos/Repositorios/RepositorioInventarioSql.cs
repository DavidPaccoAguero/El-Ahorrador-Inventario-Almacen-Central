using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Repositorios
{
    public sealed class RepositorioInventarioSql : IRepositorioInventario
    {
        private readonly ConexionSql _conexionSql;

        public RepositorioInventarioSql(ConexionSql conexionSql)
        {
            _conexionSql = conexionSql;
        }

        public int SiguienteNumeroConfirmacionEntrada(int idUsuario)
        {
            return ObtenerSiguienteConfirmacion("dbo.usp_Entrada_SiguienteConfirmacion", idUsuario);
        }

        public ResultadoRegistro RegistrarEntradaAtomica(int idUsuario, ComandoEntrada comandoEntrada)
        {
            try
            {
                DataTable tablaDetalles = ConstruirTvpDetallesEntrada(comandoEntrada.Detalles);

                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Entrada_RegistrarAtomica", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuarioRegistro", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@NumeroConfirmacion", SqlDbType.Int) { Value = comandoEntrada.NumeroConfirmacion });
                comando.Parameters.Add(new SqlParameter("@Tipo", SqlDbType.VarChar, 20) { Value = ConversorEnumeraciones.ASql(comandoEntrada.Tipo) });
                comando.Parameters.Add(new SqlParameter("@NombreProveedor", SqlDbType.NVarChar, 120)
                {
                    Value = string.IsNullOrWhiteSpace(comandoEntrada.NombreProveedor) ? DBNull.Value : comandoEntrada.NombreProveedor.Trim()
                });
                comando.Parameters.Add(new SqlParameter("@IdLocalOrigen", SqlDbType.Int)
                {
                    Value = comandoEntrada.IdLocalOrigen.HasValue ? comandoEntrada.IdLocalOrigen.Value : DBNull.Value
                });
                comando.Parameters.Add(new SqlParameter("@Conductor", SqlDbType.NVarChar, 120) { Value = comandoEntrada.Conductor.Trim() });
                comando.Parameters.Add(new SqlParameter("@Placa", SqlDbType.NVarChar, 15) { Value = comandoEntrada.Placa.Trim() });
                comando.Parameters.Add(new SqlParameter("@Observaciones", SqlDbType.NVarChar, 300)
                {
                    Value = string.IsNullOrWhiteSpace(comandoEntrada.Observaciones) ? DBNull.Value : comandoEntrada.Observaciones.Trim()
                });
                comando.Parameters.Add(new SqlParameter("@FechaCorte", SqlDbType.Date)
                {
                    Value = comandoEntrada.FechaCorte.ToDateTime(TimeOnly.MinValue)
                });
                comando.Parameters.Add(new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoDetalleEntrada",
                    Value = tablaDetalles
                });

                var paramId = new SqlParameter("@IdEntradaGenerado", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var paramYaReg = new SqlParameter("@YaRegistrada", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                comando.Parameters.Add(paramId);
                comando.Parameters.Add(paramYaReg);

                conexion.Open();
                comando.ExecuteNonQuery();

                int idGenerado = Convert.ToInt32(paramId.Value);
                bool yaExistia = Convert.ToBoolean(paramYaReg.Value);
                string codigo = $"EN-{idGenerado:D5}";
                string mensaje = yaExistia
                    ? $"La entrada {codigo} ya había sido confirmada anteriormente (sin duplicación)."
                    : $"Entrada {codigo} registrada correctamente.";

                return ResultadoRegistro.Ok(idGenerado, codigo, mensaje, yaExistia);
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(RegistrarEntradaAtomica)));
            }
        }

        public List<FilaStock> ConsultarExistencias(FiltroStock filtro)
        {
            var lista = new List<FilaStock>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Stock_ConsultarExistencias", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };

            comando.Parameters.Add(new SqlParameter("@IdProducto", SqlDbType.Int)
            {
                Value = filtro.IdProducto.HasValue ? filtro.IdProducto.Value : DBNull.Value
            });
            comando.Parameters.Add(new SqlParameter("@IdUbicacion", SqlDbType.Int)
            {
                Value = filtro.IdUbicacion.HasValue ? filtro.IdUbicacion.Value : DBNull.Value
            });
            comando.Parameters.Add(new SqlParameter("@FechaCorte", SqlDbType.Date)
            {
                Value = filtro.FechaCorte.ToDateTime(TimeOnly.MinValue)
            });
            comando.Parameters.Add(new SqlParameter("@Pagina", SqlDbType.Int) { Value = filtro.Pagina });
            comando.Parameters.Add(new SqlParameter("@TamanoPagina", SqlDbType.Int) { Value = filtro.TamanoPagina });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            int ordFactor = lector.GetOrdinal("FactorBase");
            int ordDec = lector.GetOrdinal("DecimalesPermitidos");

            while (lector.Read())
            {
                lista.Add(new FilaStock
                {
                    TotalFilas = lector.GetInt32(lector.GetOrdinal("TotalFilas")),
                    IdExistencia = lector.GetInt32(lector.GetOrdinal("IdExistencia")),
                    IdProducto = lector.GetInt32(lector.GetOrdinal("IdProducto")),
                    CodigoProducto = lector.GetString(lector.GetOrdinal("CodigoProducto")),
                    NombreProducto = lector.GetString(lector.GetOrdinal("NombreProducto")),
                    IdUnidadMedida = lector.GetInt32(lector.GetOrdinal("IdUnidadMedida")),
                    UnidadControl = lector.GetString(lector.GetOrdinal("UnidadControl")),
                    Dimension = ConversorEnumeraciones.ADimensionMedida(lector.GetString(lector.GetOrdinal("Dimension"))),
                    FactorBase = lector.IsDBNull(ordFactor) ? null : lector.GetDecimal(ordFactor),
                    DecimalesPermitidos = lector.IsDBNull(ordDec) ? (byte)0 : lector.GetByte(ordDec),
                    IdUbicacion = lector.GetInt32(lector.GetOrdinal("IdUbicacion")),
                    CodigoUbicacion = lector.GetString(lector.GetOrdinal("CodigoUbicacion")),
                    NombreUbicacion = lector.GetString(lector.GetOrdinal("NombreUbicacion")),
                    Registrada = lector.GetDecimal(lector.GetOrdinal("Registrada")),
                    Habilitada = lector.GetDecimal(lector.GetOrdinal("Habilitada"))
                });
            }

            return lista;
        }

        public List<FilaGrupoStock> ConsultarGrupos(int idExistencia, DateOnly fechaCorte, bool soloConSaldo = false)
        {
            var lista = new List<FilaGrupoStock>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Stock_ConsultarGrupos", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };

            comando.Parameters.Add(new SqlParameter("@IdExistencia", SqlDbType.Int) { Value = idExistencia });
            comando.Parameters.Add(new SqlParameter("@FechaCorte", SqlDbType.Date) { Value = fechaCorte.ToDateTime(TimeOnly.MinValue) });
            comando.Parameters.Add(new SqlParameter("@SoloConSaldo", SqlDbType.Bit) { Value = soloConSaldo });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            int ordOrigenLote = lector.GetOrdinal("OrigenLote");
            int ordVenc = lector.GetOrdinal("Vencimiento");
            int ordDec = lector.GetOrdinal("DecimalesPermitidos");

            while (lector.Read())
            {
                lista.Add(new FilaGrupoStock
                {
                    IdGrupo = lector.GetInt32(lector.GetOrdinal("IdGrupo")),
                    IdExistencia = lector.GetInt32(lector.GetOrdinal("IdExistencia")),
                    Lote = lector.GetString(lector.GetOrdinal("Lote")),
                    OrigenLote = lector.IsDBNull(ordOrigenLote) ? null : ConversorEnumeraciones.AOrigenLote(lector.GetString(ordOrigenLote)),
                    FechaRecepcion = lector.GetDateTime(lector.GetOrdinal("FechaRecepcion")),
                    Vencimiento = lector.IsDBNull(ordVenc) ? null : DateOnly.FromDateTime(lector.GetDateTime(ordVenc)),
                    EstadoVerificacion = ConversorEnumeraciones.AEstadoVerificacion(lector.GetString(lector.GetOrdinal("EstadoVerificacionVencimiento"))),
                    CantidadRegistrada = lector.GetDecimal(lector.GetOrdinal("CantidadRegistrada")),
                    DecimalesPermitidos = lector.IsDBNull(ordDec) ? (byte)0 : lector.GetByte(ordDec),
                    ControlVencimiento = lector.GetBoolean(lector.GetOrdinal("ControlVencimiento")),
                    TieneRevisionPendiente = lector.GetBoolean(lector.GetOrdinal("TieneRevisionPendiente")),
                    HabilitadoParaSalida = lector.GetBoolean(lector.GetOrdinal("HabilitadoParaSalida")),
                    CondicionDespacho = lector.GetString(lector.GetOrdinal("CondicionDespacho"))
                });
            }

            return lista;
        }

        public int SiguienteNumeroConfirmacionSalida(int idUsuario)
        {
            return ObtenerSiguienteConfirmacion("dbo.usp_Salida_SiguienteConfirmacion", idUsuario);
        }

        public List<GrupoExistencia> LeerGruposElegiblesSalida(int idExistencia, DateOnly fechaCorte)
        {
            var lista = new List<GrupoExistencia>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Salida_LeerGruposElegibles", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };

            comando.Parameters.Add(new SqlParameter("@IdExistencia", SqlDbType.Int) { Value = idExistencia });
            comando.Parameters.Add(new SqlParameter("@FechaCorte", SqlDbType.Date) { Value = fechaCorte.ToDateTime(TimeOnly.MinValue) });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            int ordLote = lector.GetOrdinal("Lote");
            int ordOrigenLote = lector.GetOrdinal("OrigenLote");
            int ordVenc = lector.GetOrdinal("Vencimiento");
            int ordDec = lector.GetOrdinal("DecimalesPermitidos");

            while (lector.Read())
            {
                lista.Add(new GrupoExistencia
                {
                    IdGrupo = lector.GetInt32(lector.GetOrdinal("IdGrupo")),
                    IdExistencia = lector.GetInt32(lector.GetOrdinal("IdExistencia")),
                    ControlVencimiento = lector.GetBoolean(lector.GetOrdinal("ControlVencimiento")),
                    DecimalesPermitidos = lector.IsDBNull(ordDec) ? (byte)0 : lector.GetByte(ordDec),
                    FechaRecepcion = lector.GetDateTime(lector.GetOrdinal("FechaRecepcion")),
                    Lote = lector.IsDBNull(ordLote) ? null : lector.GetString(ordLote),
                    OrigenLote = lector.IsDBNull(ordOrigenLote) ? null : ConversorEnumeraciones.AOrigenLote(lector.GetString(ordOrigenLote)),
                    Vencimiento = lector.IsDBNull(ordVenc) ? null : DateOnly.FromDateTime(lector.GetDateTime(ordVenc)),
                    EstadoVerificacionVencimiento = ConversorEnumeraciones.AEstadoVerificacion(lector.GetString(lector.GetOrdinal("EstadoVerificacionVencimiento"))),
                    CantidadRegistrada = lector.GetDecimal(lector.GetOrdinal("CantidadRegistrada")),
                    TieneRevisionPendiente = lector.GetBoolean(lector.GetOrdinal("TieneRevisionPendiente"))
                });
            }

            return lista;
        }

        public ResultadoRegistro ConfirmarSalidaAtomica(int idUsuario, ComandoSalida comandoSalida)
        {
            try
            {
                DataTable tvpDetalles = ConstruirTvpDetallesSalida(comandoSalida.Detalles);
                DataTable tvpAsignaciones = ConstruirTvpAsignacionesSalida(comandoSalida.Asignaciones);

                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Salida_ConfirmarAtomica", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuarioRegistro", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@NumeroConfirmacion", SqlDbType.Int) { Value = comandoSalida.NumeroConfirmacion });
                comando.Parameters.Add(new SqlParameter("@IdLocalDestino", SqlDbType.Int) { Value = comandoSalida.IdLocalDestino });
                comando.Parameters.Add(new SqlParameter("@ResponsableRecepcion", SqlDbType.NVarChar, 120) { Value = comandoSalida.ResponsableRecepcion.Trim() });
                comando.Parameters.Add(new SqlParameter("@Conductor", SqlDbType.NVarChar, 120) { Value = comandoSalida.Conductor.Trim() });
                comando.Parameters.Add(new SqlParameter("@Placa", SqlDbType.NVarChar, 15) { Value = comandoSalida.Placa.Trim() });
                comando.Parameters.Add(new SqlParameter("@FechaCorte", SqlDbType.Date) { Value = comandoSalida.FechaCorte.ToDateTime(TimeOnly.MinValue) });
                comando.Parameters.Add(new SqlParameter("@Detalles", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoDetalleSalida",
                    Value = tvpDetalles
                });
                comando.Parameters.Add(new SqlParameter("@Asignaciones", SqlDbType.Structured)
                {
                    TypeName = "dbo.TipoAsignacionSalidaGrupo",
                    Value = tvpAsignaciones
                });

                var paramId = new SqlParameter("@IdSalidaGenerado", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var paramYaReg = new SqlParameter("@YaRegistrada", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                comando.Parameters.Add(paramId);
                comando.Parameters.Add(paramYaReg);

                conexion.Open();
                comando.ExecuteNonQuery();

                int idGenerado = Convert.ToInt32(paramId.Value);
                bool yaExistia = Convert.ToBoolean(paramYaReg.Value);
                string codigo = $"SA-{idGenerado:D5}";
                string mensaje = yaExistia
                    ? $"La salida {codigo} ya había sido confirmada anteriormente (sin duplicación)."
                    : $"Salida {codigo} registrada correctamente.";

                return ResultadoRegistro.Ok(idGenerado, codigo, mensaje, yaExistia);
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(ConfirmarSalidaAtomica)));
            }
        }

        private int ObtenerSiguienteConfirmacion(string procedimiento, int idUsuario)
        {
            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });

            conexion.Open();
            object? valor = comando.ExecuteScalar();
            return valor == null || valor == DBNull.Value ? 1 : Convert.ToInt32(valor);
        }

        private static DataTable ConstruirTvpDetallesEntrada(List<DetalleEntrada> detalles)
        {
            var tabla = new DataTable();
            tabla.Columns.Add("Renglon", typeof(int));
            tabla.Columns.Add("IdExistencia", typeof(int));
            tabla.Columns.Add("CantidadEsperada", typeof(decimal));
            tabla.Columns.Add("CantidadRecibida", typeof(decimal));
            tabla.Columns.Add("CantidadAceptada", typeof(decimal));
            tabla.Columns.Add("Lote", typeof(string));
            tabla.Columns.Add("Vencimiento", typeof(DateTime));
            tabla.Columns.Add("VencimientoComprobado", typeof(bool));
            tabla.Columns.Add("ObservacionIncidencia", typeof(string));

            foreach (DetalleEntrada item in detalles)
            {
                tabla.Rows.Add(
                    item.Renglon,
                    item.IdExistencia,
                    item.CantidadEsperada,
                    item.CantidadRecibida,
                    item.CantidadAceptada,
                    string.IsNullOrWhiteSpace(item.Lote) ? DBNull.Value : item.Lote.Trim(),
                    item.Vencimiento.HasValue ? item.Vencimiento.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value,
                    item.VencimientoComprobado,
                    string.IsNullOrWhiteSpace(item.ObservacionIncidencia) ? DBNull.Value : item.ObservacionIncidencia.Trim());
            }

            return tabla;
        }

        private static DataTable ConstruirTvpDetallesSalida(List<ItemDetalleSalida> detalles)
        {
            var tabla = new DataTable();
            tabla.Columns.Add("IdExistencia", typeof(int));
            tabla.Columns.Add("CantidadEntregada", typeof(decimal));

            foreach (ItemDetalleSalida item in detalles)
            {
                tabla.Rows.Add(item.IdExistencia, item.CantidadEntregada);
            }

            return tabla;
        }

        private static DataTable ConstruirTvpAsignacionesSalida(List<AsignacionGrupoSalida> asignaciones)
        {
            var tabla = new DataTable();
            tabla.Columns.Add("IdExistencia", typeof(int));
            tabla.Columns.Add("IdGrupo", typeof(int));
            tabla.Columns.Add("CantidadAsignada", typeof(decimal));

            foreach (AsignacionGrupoSalida item in asignaciones)
            {
                tabla.Rows.Add(item.IdExistencia, item.IdGrupo, item.CantidadAsignada);
            }

            return tabla;
        }
    }
}
