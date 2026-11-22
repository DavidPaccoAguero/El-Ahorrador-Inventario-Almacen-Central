using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;

namespace ElAhorrador.Datos.Contratos
{
    public interface IRepositorioCatalogos
    {
        List<Clasificacion> ListarClasificaciones(bool soloActivas = true);
        List<Categoria> ListarCategorias(bool soloActivas = true, string filtro = "");
        List<TipoConservacion> ListarTiposConservacion(bool soloActivos = true);
        List<UnidadMedida> ListarUnidadesStock(bool soloActivas = true);
        List<UnidadMedida> ListarUnidadesMedida(bool soloActivas = true);
        List<Ubicacion> ListarUbicaciones(bool soloActivas = true);
        List<Local> ListarLocales(bool soloActivos = true);
        List<Proveedor> ListarProveedores(bool soloActivos = true);
        List<Producto> ListarProductos(string filtro = "", bool soloActivos = false);
        List<Existencia> ListarExistenciasPorProducto(int idProducto, bool soloActivas = true);
        ResultadoRegistro RegistrarProductoAtomico(int idUsuario, DatosNuevoProducto datos);
        ResultadoRegistro ModificarProductoAtomico(int idUsuario, DatosModificarProducto datos);
        ResultadoRegistro CambiarEstadoProducto(int idUsuario, int idProducto, bool nuevoEstado);
        ResultadoRegistro RegistrarCategoriaAtomico(int idUsuario, DatosNuevaCategoria datos);
        ResultadoRegistro ModificarCategoriaAtomico(int idUsuario, DatosModificarCategoria datos);
        ResultadoRegistro CambiarEstadoCategoria(int idUsuario, int idCategoria, bool nuevoEstado);
    }
}
