using System;
using System.Collections.Generic;
using System.Data;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;

namespace ElAhorrador.PruebasUnitarias.Dobles
{
    internal sealed class RepositorioUsuariosDoble : IRepositorioUsuarios
    {
        public Dictionary<string, Usuario> Usuarios { get; } = new(StringComparer.OrdinalIgnoreCase);

        public Usuario? ObtenerPorNombreUsuario(string nombreUsuario)
        {
            if (Usuarios.TryGetValue(nombreUsuario.Trim(), out Usuario? usuario))
            {
                return new Usuario
                {
                    IdUsuario = usuario.IdUsuario,
                    NombreUsuario = usuario.NombreUsuario,
                    NombreCompleto = usuario.NombreCompleto,
                    Rol = usuario.Rol,
                    ContrasenaHash = (byte[])usuario.ContrasenaHash.Clone(),
                    SalContrasena = (byte[])usuario.SalContrasena.Clone(),
                    Iteraciones = usuario.Iteraciones,
                    Estado = usuario.Estado
                };
            }

            return null;
        }
    }

    internal sealed class RepositorioCatalogosDoble : IRepositorioCatalogos
    {
        public List<Clasificacion> Clasificaciones { get; } = new();
        public List<Categoria> Categorias { get; } = new();
        public List<TipoConservacion> TiposConservacion { get; } = new();
        public List<UnidadMedida> Unidades { get; } = new();
        public List<Ubicacion> Ubicaciones { get; } = new();
        public List<Local> Locales { get; } = new();
        public List<Proveedor> Proveedores { get; } = new();
        public List<Producto> Productos { get; } = new();
        public List<Existencia> Existencias { get; } = new();

        public int VecesRegistrarProducto { get; private set; }
        public int VecesModificarCategoria { get; private set; }

        public List<Clasificacion> ListarClasificaciones(bool soloActivas = true) { return new List<Clasificacion>(Clasificaciones); }
        public List<Categoria> ListarCategorias(bool soloActivas = true, string filtro = "") { return new List<Categoria>(Categorias); }
        public List<TipoConservacion> ListarTiposConservacion(bool soloActivos = true) { return new List<TipoConservacion>(TiposConservacion); }

        public List<UnidadMedida> ListarUnidadesStock(bool soloActivas = true)
        {
            var resultado = new List<UnidadMedida>();
            foreach (UnidadMedida unidad in Unidades)
            {
                if (unidad.HabilitadaControlStock && (!soloActivas || unidad.Estado))
                {
                    resultado.Add(unidad);
                }
            }
            return resultado;
        }

        public List<UnidadMedida> ListarUnidadesMedida(bool soloActivas = true) { return new List<UnidadMedida>(Unidades); }
        public List<Ubicacion> ListarUbicaciones(bool soloActivas = true) { return new List<Ubicacion>(Ubicaciones); }
        public List<Local> ListarLocales(bool soloActivos = true) { return new List<Local>(Locales); }
        public List<Proveedor> ListarProveedores(bool soloActivos = true) { return new List<Proveedor>(Proveedores); }
        public List<Producto> ListarProductos(string filtro = "", bool soloActivos = false) { return new List<Producto>(Productos); }

        public List<Existencia> ListarExistenciasPorProducto(int idProducto, bool soloActivas = true)
        {
            var resultado = new List<Existencia>();
            foreach (Existencia ex in Existencias)
            {
                if (ex.IdProducto == idProducto && (!soloActivas || ex.Estado))
                {
                    resultado.Add(ex);
                }
            }
            return resultado;
        }

        public ResultadoRegistro RegistrarProductoAtomico(int idUsuario, DatosNuevoProducto datos)
        {
            VecesRegistrarProducto++;
            return ResultadoRegistro.Ok(10, datos.Codigo.Trim().ToUpperInvariant(), "Producto registrado en prueba.");
        }

        public ResultadoRegistro ModificarProductoAtomico(int idUsuario, DatosModificarProducto datos)
        {
            return ResultadoRegistro.Ok(datos.IdProducto, datos.Codigo, "Producto modificado.");
        }

        public ResultadoRegistro CambiarEstadoProducto(int idUsuario, int idProducto, bool nuevoEstado)
        {
            return ResultadoRegistro.Ok(idProducto, string.Empty, "Estado actualizado.");
        }

        public ResultadoRegistro RegistrarCategoriaAtomico(int idUsuario, DatosNuevaCategoria datos)
        {
            return ResultadoRegistro.Ok(20, datos.Nombre, "Categoría registrada.");
        }

        public ResultadoRegistro ModificarCategoriaAtomico(int idUsuario, DatosModificarCategoria datos)
        {
            VecesModificarCategoria++;
            return ResultadoRegistro.Ok(datos.IdCategoria, datos.Nombre, "Categoría modificada.");
        }

        public ResultadoRegistro CambiarEstadoCategoria(int idUsuario, int idCategoria, bool nuevoEstado)
        {
            return ResultadoRegistro.Ok(idCategoria, string.Empty, "Estado actualizado.");
        }
    }

    internal sealed class RepositorioInventarioDoble : IRepositorioInventario
    {
        public int VecesRegistrarEntrada { get; private set; }
        public int VecesConfirmarSalida { get; private set; }

        public int SiguienteNumeroConfirmacionEntrada(int idUsuario) { return 1; }

        public ResultadoRegistro RegistrarEntradaAtomica(int idUsuario, ComandoEntrada comando)
        {
            VecesRegistrarEntrada++;
            return ResultadoRegistro.Ok(2, "EN-00002", "Entrada registrada.");
        }

        public List<FilaStock> ConsultarExistencias(FiltroStock filtro) { return new List<FilaStock>(); }
        public List<FilaGrupoStock> ConsultarGrupos(int idExistencia, DateOnly fechaCorte, bool soloConSaldo = false) { return new List<FilaGrupoStock>(); }
        public int SiguienteNumeroConfirmacionSalida(int idUsuario) { return 1; }
        public List<GrupoExistencia> LeerGruposElegiblesSalida(int idExistencia, DateOnly fechaCorte) { return new List<GrupoExistencia>(); }

        public ResultadoRegistro ConfirmarSalidaAtomica(int idUsuario, ComandoSalida comando)
        {
            VecesConfirmarSalida++;
            return ResultadoRegistro.Ok(2, "SA-00002", "Salida registrada.");
        }
    }

    internal sealed class RepositorioRevisionDoble : IRepositorioRevision
    {
        public string? UltimaReferenciaRecibida { get; private set; }
        public int VecesRegistrarAjuste { get; private set; }
        public int VecesRegistrarPerdida { get; private set; }

        public int SiguienteNumeroConfirmacion(int idUsuario) { return 1; }

        public ResultadoRegistro RegistrarAjusteAtomico(int idUsuario, ComandoAjuste comando)
        {
            VecesRegistrarAjuste++;
            UltimaReferenciaRecibida = comando.ReferenciaOrigen;
            return ResultadoRegistro.Ok(1, "AJ-00001", "Ajuste registrado.");
        }

        public ResultadoRegistro RegistrarPerdidaAtomico(int idUsuario, ComandoPerdida comando)
        {
            VecesRegistrarPerdida++;
            UltimaReferenciaRecibida = comando.ReferenciaOrigen;
            return ResultadoRegistro.Ok(1, "PE-00001", "Pérdida registrada.");
        }
    }

    internal sealed class RepositorioAdministracionDoble : IRepositorioAdministracion
    {
        public int VecesDecidir { get; private set; }
        public int VecesVerificar { get; private set; }
        public int VecesHistorial { get; private set; }
        public int VecesGuardarCuenta { get; private set; }
        public int VecesGuardarZona { get; private set; }
        public int VecesGuardarUnidad { get; private set; }
        public byte[]? UltimoHashGuardado { get; private set; }
        public byte[]? UltimaSalGuardada { get; private set; }
        public string? UltimaClavePlanaRecibida { get; private set; }

        public DataTable Pendientes(int jefe, bool vencimientos) { return new DataTable(); }
        public void Decidir(int jefe, int solicitud, bool autoriza, string observacion) { VecesDecidir++; }
        public void Verificar(int jefe, int grupo, DateTime fecha, string observacion) { VecesVerificar++; }
        public DataTable Historial(int jefe, FiltroHistorial filtro) { VecesHistorial++; return new DataTable(); }
        public DataTable Cuentas(int jefe) { return new DataTable(); }

        public void GuardarCuenta(int jefe, DatosCuenta cuenta, byte[]? hash, byte[]? sal, int? iteraciones)
        {
            VecesGuardarCuenta++;
            UltimaClavePlanaRecibida = cuenta.Clave;
            UltimoHashGuardado = hash is null ? null : (byte[])hash.Clone();
            UltimaSalGuardada = sal is null ? null : (byte[])sal.Clone();
        }

        public DataTable Catalogo(int jefe, CatalogoAdministrable catalogo) { return new DataTable(); }
        public void GuardarZona(int jefe, DatosZona zona) { VecesGuardarZona++; }
        public void GuardarUbicacion(int jefe, DatosUbicacion ubicacion) { }
        public void GuardarUnidad(int jefe, DatosUnidad unidad) { VecesGuardarUnidad++; }
        public void GuardarExistencia(int jefe, int producto, int unidad, int ubicacion, bool activo) { }
    }

    internal sealed class RepositorioSistemaDoble : IRepositorioSistema
    {
        public ResultadoSaludSistema Respuesta { get; set; } = new()
        {
            Exito = true,
            BaseDatos = "ElAhorrador",
            UsuariosActivos = 3,
            ProductosActivos = 3,
            GruposConStock = 3,
            Mensaje = "Conectado."
        };

        public ResultadoSaludSistema VerificarSalud() { return Respuesta; }
    }
}
