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
    public sealed class RepositorioCatalogosSql : IRepositorioCatalogos
    {
        private readonly ConexionSql _conexionSql;

        public RepositorioCatalogosSql(ConexionSql conexionSql)
        {
            _conexionSql = conexionSql;
        }

        public List<Clasificacion> ListarClasificaciones(bool soloActivas = true)
        {
            var lista = new List<Clasificacion>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Catalogo_ListarClasificaciones", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new Clasificacion
                {
                    IdClasificacion = lector.GetInt32(lector.GetOrdinal("IdClasificacion")),
                    Codigo = lector.GetString(lector.GetOrdinal("Codigo")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    RequiereAislamiento = lector.GetBoolean(lector.GetOrdinal("RequiereAislamiento")),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public List<Categoria> ListarCategorias(bool soloActivas = true, string filtro = "")
        {
            var lista = new List<Categoria>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Catalogo_ListarCategorias", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });
            comando.Parameters.Add(new SqlParameter("@Filtro", SqlDbType.NVarChar, 80) { Value = filtro ?? string.Empty });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            int ordIdSup = lector.GetOrdinal("IdCategoriaSuperior");
            int ordNomSup = lector.GetOrdinal("NombreCategoriaSuperior");

            while (lector.Read())
            {
                lista.Add(new Categoria
                {
                    IdCategoria = lector.GetInt32(lector.GetOrdinal("IdCategoria")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Descripcion = lector.GetString(lector.GetOrdinal("Descripcion")),
                    IdClasificacion = lector.GetInt32(lector.GetOrdinal("IdClasificacion")),
                    CodigoClasificacion = lector.GetString(lector.GetOrdinal("CodigoClasificacion")),
                    NombreClasificacion = lector.GetString(lector.GetOrdinal("NombreClasificacion")),
                    RequiereAislamiento = lector.GetBoolean(lector.GetOrdinal("RequiereAislamiento")),
                    IdCategoriaSuperior = lector.IsDBNull(ordIdSup) ? null : lector.GetInt32(ordIdSup),
                    NombreCategoriaSuperior = lector.IsDBNull(ordNomSup) ? null : lector.GetString(ordNomSup),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public List<TipoConservacion> ListarTiposConservacion(bool soloActivos = true)
        {
            var lista = new List<TipoConservacion>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Catalogo_ListarTiposConservacion", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@SoloActivos", SqlDbType.Bit) { Value = soloActivos });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new TipoConservacion
                {
                    IdTipoConservacion = lector.GetInt32(lector.GetOrdinal("IdTipoConservacion")),
                    Codigo = lector.GetString(lector.GetOrdinal("Codigo")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public List<UnidadMedida> ListarUnidadesStock(bool soloActivas = true)
        {
            return LeerUnidades("dbo.usp_Catalogo_ListarUnidadesStock", soloActivas);
        }

        public List<UnidadMedida> ListarUnidadesMedida(bool soloActivas = true)
        {
            return LeerUnidades("dbo.usp_Catalogo_ListarUnidadesMedida", soloActivas);
        }

        public List<Ubicacion> ListarUbicaciones(bool soloActivas = true)
        {
            var lista = new List<Ubicacion>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Catalogo_ListarUbicaciones", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new Ubicacion
                {
                    IdUbicacion = lector.GetInt32(lector.GetOrdinal("IdUbicacion")),
                    Codigo = lector.GetString(lector.GetOrdinal("Codigo")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Descripcion = lector.GetString(lector.GetOrdinal("Descripcion")),
                    IdZona = lector.GetInt32(lector.GetOrdinal("IdZona")),
                    NombreZona = lector.GetString(lector.GetOrdinal("NombreZona")),
                    IdClasificacionZona = lector.GetInt32(lector.GetOrdinal("IdClasificacionZona")),
                    CodigoClasificacionZona = lector.GetString(lector.GetOrdinal("CodigoClasificacionZona")),
                    NombreClasificacionZona = lector.GetString(lector.GetOrdinal("NombreClasificacionZona")),
                    RequiereAislamientoZona = lector.GetBoolean(lector.GetOrdinal("RequiereAislamientoZona")),
                    IdTipoConservacion = lector.GetInt32(lector.GetOrdinal("IdTipoConservacion")),
                    CodigoConservacion = lector.GetString(lector.GetOrdinal("CodigoConservacion")),
                    NombreConservacion = lector.GetString(lector.GetOrdinal("NombreConservacion")),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public List<Local> ListarLocales(bool soloActivos = true)
        {
            var lista = new List<Local>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Catalogo_ListarLocales", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@SoloActivos", SqlDbType.Bit) { Value = soloActivos });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new Local
                {
                    IdLocal = lector.GetInt32(lector.GetOrdinal("IdLocal")),
                    Codigo = lector.GetString(lector.GetOrdinal("Codigo")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public List<Proveedor> ListarProveedores(bool soloActivos = true)
        {
            var lista = new List<Proveedor>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Catalogo_ListarProveedores", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@SoloActivos", SqlDbType.Bit) { Value = soloActivos });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new Proveedor
                {
                    IdProveedor = lector.GetInt32(lector.GetOrdinal("IdProveedor")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public List<Producto> ListarProductos(string filtro = "", bool soloActivos = false)
        {
            var lista = new List<Producto>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Producto_Listar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@Filtro", SqlDbType.NVarChar, 120) { Value = filtro ?? string.Empty });
            comando.Parameters.Add(new SqlParameter("@SoloActivos", SqlDbType.Bit) { Value = soloActivos });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new Producto
                {
                    IdProducto = lector.GetInt32(lector.GetOrdinal("IdProducto")),
                    Codigo = lector.GetString(lector.GetOrdinal("Codigo")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Descripcion = lector.GetString(lector.GetOrdinal("Descripcion")),
                    PresentacionFisica = lector.GetString(lector.GetOrdinal("PresentacionFisica")),
                    IdCategoria = lector.GetInt32(lector.GetOrdinal("IdCategoria")),
                    NombreCategoria = lector.GetString(lector.GetOrdinal("NombreCategoria")),
                    IdClasificacion = lector.GetInt32(lector.GetOrdinal("IdClasificacion")),
                    CodigoClasificacion = lector.GetString(lector.GetOrdinal("CodigoClasificacion")),
                    NombreClasificacion = lector.GetString(lector.GetOrdinal("NombreClasificacion")),
                    RequiereAislamiento = lector.GetBoolean(lector.GetOrdinal("RequiereAislamiento")),
                    IdTipoConservacion = lector.GetInt32(lector.GetOrdinal("IdTipoConservacion")),
                    CodigoConservacion = lector.GetString(lector.GetOrdinal("CodigoConservacion")),
                    NombreConservacion = lector.GetString(lector.GetOrdinal("NombreConservacion")),
                    ControlLote = lector.GetBoolean(lector.GetOrdinal("ControlLote")),
                    ControlVencimiento = lector.GetBoolean(lector.GetOrdinal("ControlVencimiento")),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public List<Existencia> ListarExistenciasPorProducto(int idProducto, bool soloActivas = true)
        {
            var lista = new List<Existencia>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand("dbo.usp_Existencia_ListarPorProducto", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@IdProducto", SqlDbType.Int) { Value = idProducto });
            comando.Parameters.Add(new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            int ordDec = lector.GetOrdinal("DecimalesPermitidos");

            while (lector.Read())
            {
                lista.Add(new Existencia
                {
                    IdExistencia = lector.GetInt32(lector.GetOrdinal("IdExistencia")),
                    IdProducto = lector.GetInt32(lector.GetOrdinal("IdProducto")),
                    IdUnidadMedida = lector.GetInt32(lector.GetOrdinal("IdUnidadMedida")),
                    NombreUnidad = lector.GetString(lector.GetOrdinal("NombreUnidad")),
                    UnidadControl = lector.GetString(lector.GetOrdinal("UnidadControl")),
                    DecimalesPermitidos = lector.IsDBNull(ordDec) ? (byte)0 : lector.GetByte(ordDec),
                    IdUbicacion = lector.GetInt32(lector.GetOrdinal("IdUbicacion")),
                    CodigoUbicacion = lector.GetString(lector.GetOrdinal("CodigoUbicacion")),
                    NombreUbicacion = lector.GetString(lector.GetOrdinal("NombreUbicacion")),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }

        public ResultadoRegistro RegistrarProductoAtomico(int idUsuario, DatosNuevoProducto datos)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Producto_RegistrarAtomico", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@Codigo", SqlDbType.NVarChar, 30) { Value = datos.Codigo.Trim() });
                comando.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 120) { Value = datos.Nombre.Trim() });
                comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 300) { Value = datos.Descripcion.Trim() });
                comando.Parameters.Add(new SqlParameter("@PresentacionFisica", SqlDbType.NVarChar, 120) { Value = datos.PresentacionFisica.Trim() });
                comando.Parameters.Add(new SqlParameter("@IdCategoria", SqlDbType.Int) { Value = datos.IdCategoria });
                comando.Parameters.Add(new SqlParameter("@IdTipoConservacion", SqlDbType.Int) { Value = datos.IdTipoConservacion });
                comando.Parameters.Add(new SqlParameter("@ControlLote", SqlDbType.Bit) { Value = datos.ControlLote });
                comando.Parameters.Add(new SqlParameter("@ControlVencimiento", SqlDbType.Bit) { Value = datos.ControlVencimiento });
                comando.Parameters.Add(new SqlParameter("@IdUnidadMedidaInicial", SqlDbType.Int) { Value = datos.IdUnidadMedidaInicial });
                comando.Parameters.Add(new SqlParameter("@IdUbicacionInicial", SqlDbType.Int) { Value = datos.IdUbicacionInicial });

                var paramSalida = new SqlParameter("@IdProductoGenerado", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                comando.Parameters.Add(paramSalida);

                conexion.Open();
                comando.ExecuteNonQuery();

                int idGenerado = Convert.ToInt32(paramSalida.Value);
                string codigoLimpio = datos.Codigo.Trim().ToUpperInvariant();
                return ResultadoRegistro.Ok(idGenerado, codigoLimpio, $"Producto '{codigoLimpio}' registrado correctamente.");
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(RegistrarProductoAtomico)));
            }
        }

        public ResultadoRegistro ModificarProductoAtomico(int idUsuario, DatosModificarProducto datos)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Producto_ModificarAtomico", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@IdProducto", SqlDbType.Int) { Value = datos.IdProducto });
                comando.Parameters.Add(new SqlParameter("@Codigo", SqlDbType.NVarChar, 30) { Value = datos.Codigo.Trim() });
                comando.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 120) { Value = datos.Nombre.Trim() });
                comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 300) { Value = datos.Descripcion.Trim() });
                comando.Parameters.Add(new SqlParameter("@PresentacionFisica", SqlDbType.NVarChar, 120) { Value = datos.PresentacionFisica.Trim() });
                comando.Parameters.Add(new SqlParameter("@IdCategoria", SqlDbType.Int) { Value = datos.IdCategoria });
                comando.Parameters.Add(new SqlParameter("@IdTipoConservacion", SqlDbType.Int) { Value = datos.IdTipoConservacion });
                comando.Parameters.Add(new SqlParameter("@ControlLote", SqlDbType.Bit) { Value = datos.ControlLote });
                comando.Parameters.Add(new SqlParameter("@ControlVencimiento", SqlDbType.Bit) { Value = datos.ControlVencimiento });

                conexion.Open();
                comando.ExecuteNonQuery();

                string codigoLimpio = datos.Codigo.Trim().ToUpperInvariant();
                return ResultadoRegistro.Ok(datos.IdProducto, codigoLimpio, $"Producto '{codigoLimpio}' actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(ModificarProductoAtomico)));
            }
        }

        public ResultadoRegistro CambiarEstadoProducto(int idUsuario, int idProducto, bool nuevoEstado)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Producto_CambiarEstado", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@IdProducto", SqlDbType.Int) { Value = idProducto });
                comando.Parameters.Add(new SqlParameter("@NuevoEstado", SqlDbType.Bit) { Value = nuevoEstado });

                conexion.Open();
                comando.ExecuteNonQuery();

                string mensaje = nuevoEstado
                    ? "Producto reactivado correctamente."
                    : "Producto desactivado correctamente.";
                return ResultadoRegistro.Ok(idProducto, string.Empty, mensaje);
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(CambiarEstadoProducto)));
            }
        }

        public ResultadoRegistro RegistrarCategoriaAtomico(int idUsuario, DatosNuevaCategoria datos)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Categoria_RegistrarAtomico", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 80) { Value = datos.Nombre.Trim() });
                comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 250) { Value = datos.Descripcion.Trim() });
                comando.Parameters.Add(new SqlParameter("@IdClasificacion", SqlDbType.Int) { Value = datos.IdClasificacion });
                comando.Parameters.Add(new SqlParameter("@IdCategoriaSuperior", SqlDbType.Int)
                {
                    Value = datos.IdCategoriaSuperior.HasValue ? datos.IdCategoriaSuperior.Value : DBNull.Value
                });

                var paramSalida = new SqlParameter("@IdCategoriaGenerada", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                comando.Parameters.Add(paramSalida);

                conexion.Open();
                comando.ExecuteNonQuery();

                int idGenerado = Convert.ToInt32(paramSalida.Value);
                string nombreLimpio = datos.Nombre.Trim();
                return ResultadoRegistro.Ok(idGenerado, nombreLimpio, $"Categoría '{nombreLimpio}' registrada correctamente.");
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(RegistrarCategoriaAtomico)));
            }
        }

        public ResultadoRegistro ModificarCategoriaAtomico(int idUsuario, DatosModificarCategoria datos)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Categoria_ModificarAtomico", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@IdCategoria", SqlDbType.Int) { Value = datos.IdCategoria });
                comando.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 80) { Value = datos.Nombre.Trim() });
                comando.Parameters.Add(new SqlParameter("@Descripcion", SqlDbType.NVarChar, 250) { Value = datos.Descripcion.Trim() });
                comando.Parameters.Add(new SqlParameter("@IdClasificacion", SqlDbType.Int) { Value = datos.IdClasificacion });
                comando.Parameters.Add(new SqlParameter("@IdCategoriaSuperior", SqlDbType.Int)
                {
                    Value = datos.IdCategoriaSuperior.HasValue ? datos.IdCategoriaSuperior.Value : DBNull.Value
                });

                conexion.Open();
                comando.ExecuteNonQuery();

                string nombreLimpio = datos.Nombre.Trim();
                return ResultadoRegistro.Ok(datos.IdCategoria, nombreLimpio, $"Categoría '{nombreLimpio}' actualizada correctamente.");
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(ModificarCategoriaAtomico)));
            }
        }

        public ResultadoRegistro CambiarEstadoCategoria(int idUsuario, int idCategoria, bool nuevoEstado)
        {
            try
            {
                using SqlConnection conexion = _conexionSql.CrearConexion();
                using var comando = new SqlCommand("dbo.usp_Categoria_CambiarEstado", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                comando.Parameters.Add(new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
                comando.Parameters.Add(new SqlParameter("@IdCategoria", SqlDbType.Int) { Value = idCategoria });
                comando.Parameters.Add(new SqlParameter("@NuevoEstado", SqlDbType.Bit) { Value = nuevoEstado });

                conexion.Open();
                comando.ExecuteNonQuery();

                string mensaje = nuevoEstado
                    ? "Categoría reactivada correctamente."
                    : "Categoría desactivada correctamente.";
                return ResultadoRegistro.Ok(idCategoria, string.Empty, mensaje);
            }
            catch (Exception ex)
            {
                return ResultadoRegistro.Fallo(ManejadorErroresSql.TraducirMensaje(ex, nameof(CambiarEstadoCategoria)));
            }
        }

        private List<UnidadMedida> LeerUnidades(string procedimiento, bool soloActivas)
        {
            var lista = new List<UnidadMedida>();

            using SqlConnection conexion = _conexionSql.CrearConexion();
            using var comando = new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            int ordFactor = lector.GetOrdinal("FactorBase");
            int ordDec = lector.GetOrdinal("DecimalesPermitidos");

            while (lector.Read())
            {
                lista.Add(new UnidadMedida
                {
                    IdUnidadMedida = lector.GetInt32(lector.GetOrdinal("IdUnidadMedida")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Simbolo = lector.GetString(lector.GetOrdinal("Simbolo")),
                    Descripcion = lector.GetString(lector.GetOrdinal("Descripcion")),
                    Dimension = ConversorEnumeraciones.ADimensionMedida(lector.GetString(lector.GetOrdinal("Dimension"))),
                    FactorBase = lector.IsDBNull(ordFactor) ? null : lector.GetDecimal(ordFactor),
                    HabilitadaControlStock = lector.GetBoolean(lector.GetOrdinal("HabilitadaControlStock")),
                    DecimalesPermitidos = lector.IsDBNull(ordDec) ? null : lector.GetByte(ordDec),
                    Estado = lector.GetBoolean(lector.GetOrdinal("Estado"))
                });
            }

            return lista;
        }
    }
}
