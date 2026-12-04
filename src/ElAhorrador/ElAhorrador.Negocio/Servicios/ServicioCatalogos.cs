using System;
using System.Collections.Generic;
using System.Linq;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Negocio.Servicios
{
    public sealed class ServicioCatalogos
    {
        private readonly IRepositorioCatalogos _repositorio;

        public ServicioCatalogos(IRepositorioCatalogos repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Clasificacion> ListarClasificaciones(Sesion sesion, bool soloActivas = true)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarClasificaciones(soloActivas);
        }

        public List<Categoria> ListarCategorias(Sesion sesion, bool soloActivas = true, string filtro = "")
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarCategorias(soloActivas, filtro ?? string.Empty);
        }

        public List<TipoConservacion> ListarTiposConservacion(Sesion sesion, bool soloActivos = true)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarTiposConservacion(soloActivos);
        }

        public List<UnidadMedida> ListarUnidadesStock(Sesion sesion, bool soloActivas = true)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarUnidadesStock(soloActivas);
        }

        public List<UnidadMedida> ListarUnidadesMedida(Sesion sesion, bool soloActivas = true)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarUnidadesMedida(soloActivas);
        }

        public List<Ubicacion> ListarUbicaciones(Sesion sesion, bool soloActivas = true)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarUbicaciones(soloActivas);
        }

        public List<Ubicacion> ListarUbicacionesCompatibles(
            Sesion sesion,
            int idCategoria,
            int idTipoConservacion)
        {
            ValidarSesionOperativa(sesion);

            Categoria? categoria = BuscarCategoriaPorId(_repositorio.ListarCategorias(true), idCategoria);
            if (categoria == null || idTipoConservacion <= 0)
            {
                return new List<Ubicacion>();
            }

            var compatibles = new List<Ubicacion>();
            List<Ubicacion> todas = _repositorio.ListarUbicaciones(true);

            foreach (Ubicacion ubicacion in todas)
            {
                if (ubicacion.IdTipoConservacion == idTipoConservacion &&
                    ubicacion.RequiereAislamientoZona == categoria.RequiereAislamiento &&
                    ubicacion.IdClasificacionZona == categoria.IdClasificacion)
                {
                    compatibles.Add(ubicacion);
                }
            }

            return compatibles;
        }

        public List<Local> ListarLocales(Sesion sesion, bool soloActivos = true)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarLocales(soloActivos);
        }

        public List<Proveedor> ListarProveedores(Sesion sesion, bool soloActivos = true)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarProveedores(soloActivos);
        }

        public List<Producto> ListarProductos(Sesion sesion, string filtro = "", bool soloActivos = false)
        {
            ValidarSesionOperativa(sesion);
            return _repositorio.ListarProductos(filtro ?? string.Empty, soloActivos);
        }

        public List<Existencia> ListarExistenciasPorProducto(
            Sesion sesion,
            int idProducto,
            bool soloActivas = true)
        {
            ValidarSesionOperativa(sesion);
            if (idProducto <= 0)
            {
                return new List<Existencia>();
            }

            return _repositorio.ListarExistenciasPorProducto(idProducto, soloActivas);
        }

        public ResultadoRegistro RegistrarProducto(Sesion sesion, DatosNuevoProducto datos)
        {
            if (sesion == null || !sesion.TienePermisoJefe())
            {
                return ResultadoRegistro.Fallo("Solo un Jefe de Almacén con sesión activa puede registrar productos.");
            }

            if (datos == null)
            {
                return ResultadoRegistro.Fallo("Ingrese los datos del nuevo producto.");
            }

            var validacionTexto = ValidarTextosProducto(datos.Codigo, datos.Nombre, datos.PresentacionFisica, datos.Descripcion);
            if (!validacionTexto.EsValido)
            {
                return ResultadoRegistro.Fallo(validacionTexto.MensajeError);
            }

            Categoria? categoria = BuscarCategoriaPorId(_repositorio.ListarCategorias(true), datos.IdCategoria);
            if (categoria == null)
            {
                return ResultadoRegistro.Fallo("Seleccione una categoría activa válida.");
            }

            TipoConservacion? conservacion = BuscarConservacionPorId(_repositorio.ListarTiposConservacion(true), datos.IdTipoConservacion);
            if (conservacion == null)
            {
                return ResultadoRegistro.Fallo("Seleccione una condición de conservación activa válida.");
            }

            UnidadMedida? unidad = BuscarUnidadPorId(_repositorio.ListarUnidadesStock(true), datos.IdUnidadMedidaInicial);
            if (unidad == null)
            {
                return ResultadoRegistro.Fallo("Seleccione una unidad de control de stock activa.");
            }

            Ubicacion? ubicacion = BuscarUbicacionPorId(_repositorio.ListarUbicaciones(true), datos.IdUbicacionInicial);
            if (ubicacion == null)
            {
                return ResultadoRegistro.Fallo("Seleccione una ubicación física activa.");
            }

            var productoDominio = new Producto
            {
                Codigo = datos.Codigo.Trim().ToUpperInvariant(),
                Nombre = datos.Nombre.Trim(),
                Descripcion = datos.Descripcion.Trim(),
                PresentacionFisica = datos.PresentacionFisica.Trim(),
                IdCategoria = categoria.IdCategoria,
                IdClasificacion = categoria.IdClasificacion,
                NombreClasificacion = categoria.NombreClasificacion,
                RequiereAislamiento = categoria.RequiereAislamiento,
                IdTipoConservacion = conservacion.IdTipoConservacion,
                NombreConservacion = conservacion.Nombre,
                ControlLote = datos.ControlLote,
                ControlVencimiento = datos.ControlVencimiento,
                Estado = true
            };

            var compatibilidad = productoDominio.ValidarCompatibilidadUbicacion(ubicacion);
            if (!compatibilidad.EsValida)
            {
                return ResultadoRegistro.Fallo(compatibilidad.MensajeError);
            }

            return _repositorio.RegistrarProductoAtomico(sesion.IdUsuario, datos);
        }

        public ResultadoRegistro ModificarProducto(Sesion sesion, DatosModificarProducto datos)
        {
            if (sesion == null || !sesion.TienePermisoJefe())
            {
                return ResultadoRegistro.Fallo("Solo un Jefe de Almacén con sesión activa puede modificar productos.");
            }

            if (datos == null || datos.IdProducto <= 0)
            {
                return ResultadoRegistro.Fallo("Seleccione un producto válido para modificar.");
            }

            var validacionTexto = ValidarTextosProducto(datos.Codigo, datos.Nombre, datos.PresentacionFisica, datos.Descripcion);
            if (!validacionTexto.EsValido)
            {
                return ResultadoRegistro.Fallo(validacionTexto.MensajeError);
            }

            Categoria? categoria = BuscarCategoriaPorId(_repositorio.ListarCategorias(true), datos.IdCategoria);
            if (categoria == null)
            {
                return ResultadoRegistro.Fallo("Seleccione una categoría activa válida.");
            }

            TipoConservacion? conservacion = BuscarConservacionPorId(_repositorio.ListarTiposConservacion(true), datos.IdTipoConservacion);
            if (conservacion == null)
            {
                return ResultadoRegistro.Fallo("Seleccione una condición de conservación activa válida.");
            }

            var productoDominio = new Producto
            {
                IdProducto = datos.IdProducto,
                Codigo = datos.Codigo.Trim().ToUpperInvariant(),
                Nombre = datos.Nombre.Trim(),
                Descripcion = datos.Descripcion.Trim(),
                PresentacionFisica = datos.PresentacionFisica.Trim(),
                IdCategoria = categoria.IdCategoria,
                IdClasificacion = categoria.IdClasificacion,
                NombreClasificacion = categoria.NombreClasificacion,
                RequiereAislamiento = categoria.RequiereAislamiento,
                IdTipoConservacion = conservacion.IdTipoConservacion,
                NombreConservacion = conservacion.Nombre,
                ControlLote = datos.ControlLote,
                ControlVencimiento = datos.ControlVencimiento,
                Estado = true
            };

            List<Existencia> existenciasActivas = _repositorio.ListarExistenciasPorProducto(datos.IdProducto, true);
            List<Ubicacion> ubicacionesActivas = _repositorio.ListarUbicaciones(true);

            foreach (Existencia existencia in existenciasActivas)
            {
                Ubicacion? ubicacion = BuscarUbicacionPorId(ubicacionesActivas, existencia.IdUbicacion);
                if (ubicacion != null)
                {
                    var compatibilidad = productoDominio.ValidarCompatibilidadUbicacion(ubicacion);
                    if (!compatibilidad.EsValida)
                    {
                        return ResultadoRegistro.Fallo(compatibilidad.MensajeError);
                    }
                }
            }

            return _repositorio.ModificarProductoAtomico(sesion.IdUsuario, datos);
        }

        public ResultadoRegistro CambiarEstadoProducto(Sesion sesion, int idProducto, bool nuevoEstado)
        {
            if (sesion == null || !sesion.TienePermisoJefe())
            {
                return ResultadoRegistro.Fallo("Solo un Jefe de Almacén con sesión activa puede cambiar el estado de los productos.");
            }

            if (idProducto <= 0)
            {
                return ResultadoRegistro.Fallo("Seleccione un producto válido.");
            }

            return _repositorio.CambiarEstadoProducto(sesion.IdUsuario, idProducto, nuevoEstado);
        }

        public ResultadoRegistro RegistrarCategoria(Sesion sesion, DatosNuevaCategoria datos)
        {
            if (sesion == null || !sesion.TienePermisoJefe())
            {
                return ResultadoRegistro.Fallo("Solo un Jefe de Almacén con sesión activa puede registrar categorías.");
            }

            if (datos == null)
            {
                return ResultadoRegistro.Fallo("Ingrese los datos de la nueva categoría.");
            }

            var validacionTexto = ValidarTextosCategoria(datos.Nombre, datos.Descripcion);
            if (!validacionTexto.EsValido)
            {
                return ResultadoRegistro.Fallo(validacionTexto.MensajeError);
            }

            if (datos.IdCategoriaSuperior.HasValue)
            {
                Categoria? padre = BuscarCategoriaPorId(_repositorio.ListarCategorias(true), datos.IdCategoriaSuperior.Value);
                if (padre == null)
                {
                    return ResultadoRegistro.Fallo("Seleccione una categoría superior activa válida.");
                }

                if (datos.IdClasificacion != padre.IdClasificacion)
                {
                    return ResultadoRegistro.Fallo("La subcategoría debe heredar la misma clasificación que su categoría superior.");
                }
            }
            else if (datos.IdClasificacion <= 0)
            {
                return ResultadoRegistro.Fallo("Seleccione una clasificación activa válida.");
            }

            return _repositorio.RegistrarCategoriaAtomico(sesion.IdUsuario, datos);
        }

        public ResultadoRegistro ModificarCategoria(Sesion sesion, DatosModificarCategoria datos)
        {
            if (sesion == null || !sesion.TienePermisoJefe())
            {
                return ResultadoRegistro.Fallo("Solo un Jefe de Almacén con sesión activa puede modificar categorías.");
            }

            if (datos == null || datos.IdCategoria <= 0)
            {
                return ResultadoRegistro.Fallo("Seleccione una categoría válida para modificar.");
            }

            var validacionTexto = ValidarTextosCategoria(datos.Nombre, datos.Descripcion);
            if (!validacionTexto.EsValido)
            {
                return ResultadoRegistro.Fallo(validacionTexto.MensajeError);
            }

            if (datos.IdCategoriaSuperior.HasValue && datos.IdCategoriaSuperior.Value == datos.IdCategoria)
            {
                return ResultadoRegistro.Fallo("Una categoría no puede ser su propia categoría superior.");
            }

            if (datos.IdCategoriaSuperior.HasValue)
            {
                List<Categoria> categoriasActivas = _repositorio.ListarCategorias(true);
                Categoria? padre = BuscarCategoriaPorId(categoriasActivas, datos.IdCategoriaSuperior.Value);
                if (padre == null)
                {
                    return ResultadoRegistro.Fallo("Seleccione una categoría superior activa válida.");
                }

                if (datos.IdClasificacion != padre.IdClasificacion)
                {
                    return ResultadoRegistro.Fallo("La subcategoría debe heredar la misma clasificación que su categoría superior.");
                }

                if (GeneraCicloJerarquia(categoriasActivas, datos.IdCategoria, datos.IdCategoriaSuperior.Value))
                {
                    return ResultadoRegistro.Fallo("La categoría superior seleccionada generaría una referencia circular en la jerarquía.");
                }
            }
            else if (datos.IdClasificacion <= 0)
            {
                return ResultadoRegistro.Fallo("Seleccione una clasificación activa válida.");
            }

            return _repositorio.ModificarCategoriaAtomico(sesion.IdUsuario, datos);
        }

        public ResultadoRegistro CambiarEstadoCategoria(Sesion sesion, int idCategoria, bool nuevoEstado)
        {
            if (sesion == null || !sesion.TienePermisoJefe())
            {
                return ResultadoRegistro.Fallo("Solo un Jefe de Almacén con sesión activa puede cambiar el estado de las categorías.");
            }

            if (idCategoria <= 0)
            {
                return ResultadoRegistro.Fallo("Seleccione una categoría válida.");
            }

            return _repositorio.CambiarEstadoCategoria(sesion.IdUsuario, idCategoria, nuevoEstado);
        }

        private static bool GeneraCicloJerarquia(List<Categoria> categorias, int idCategoriaEditada, int idCategoriaSuperior)
        {
            var visitadas = new HashSet<int>();
            int? actual = idCategoriaSuperior;

            while (actual.HasValue && visitadas.Add(actual.Value))
            {
                if (actual.Value == idCategoriaEditada)
                {
                    return true;
                }

                Categoria? nodo = BuscarCategoriaPorId(categorias, actual.Value);
                actual = nodo?.IdCategoriaSuperior;
            }

            return false;
        }

        private static Categoria? BuscarCategoriaPorId(List<Categoria> categorias, int idCategoria)
        {
            foreach (Categoria categoria in categorias)
            {
                if (categoria.IdCategoria == idCategoria)
                {
                    return categoria;
                }
            }

            return null;
        }

        private static TipoConservacion? BuscarConservacionPorId(List<TipoConservacion> conservaciones, int idTipoConservacion)
        {
            foreach (TipoConservacion conservacion in conservaciones)
            {
                if (conservacion.IdTipoConservacion == idTipoConservacion)
                {
                    return conservacion;
                }
            }

            return null;
        }

        private static UnidadMedida? BuscarUnidadPorId(List<UnidadMedida> unidades, int idUnidadMedida)
        {
            foreach (UnidadMedida unidad in unidades)
            {
                if (unidad.IdUnidadMedida == idUnidadMedida)
                {
                    return unidad;
                }
            }

            return null;
        }

        private static Ubicacion? BuscarUbicacionPorId(List<Ubicacion> ubicaciones, int idUbicacion)
        {
            foreach (Ubicacion ubicacion in ubicaciones)
            {
                if (ubicacion.IdUbicacion == idUbicacion)
                {
                    return ubicacion;
                }
            }

            return null;
        }

        private static (bool EsValido, string MensajeError) ValidarTextosCategoria(
            string? nombreRaw,
            string? descripcionRaw)
        {
            string nombre = nombreRaw?.Trim() ?? string.Empty;
            string descripcion = descripcionRaw?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(descripcion))
            {
                return (false, "Complete el nombre y la descripción de la categoría.");
            }

            if (nombre.Length > 80) return (false, "El nombre de la categoría no puede superar los 80 caracteres.");
            if (descripcion.Length > 250) return (false, "La descripción de la categoría no puede superar los 250 caracteres.");

            return (true, string.Empty);
        }

        private static (bool EsValido, string MensajeError) ValidarTextosProducto(
            string? codigoRaw,
            string? nombreRaw,
            string? presentacionRaw,
            string? descripcionRaw)
        {
            string codigo = codigoRaw?.Trim() ?? string.Empty;
            string nombre = nombreRaw?.Trim() ?? string.Empty;
            string presentacion = presentacionRaw?.Trim() ?? string.Empty;
            string descripcion = descripcionRaw?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(codigo) || string.IsNullOrEmpty(nombre) ||
                string.IsNullOrEmpty(presentacion) || string.IsNullOrEmpty(descripcion))
            {
                return (false, "Complete código, nombre, presentación física y descripción.");
            }

            if (codigo.Length > 30) return (false, "El código no puede superar los 30 caracteres.");
            if (nombre.Length > 120) return (false, "El nombre no puede superar los 120 caracteres.");
            if (presentacion.Length > 120) return (false, "La presentación física no puede superar los 120 caracteres.");
            if (descripcion.Length > 300) return (false, "La descripción no puede superar los 300 caracteres.");

            return (true, string.Empty);
        }

        private static void ValidarSesionOperativa(Sesion sesion)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                throw new InvalidOperationException("Se requiere una sesión activa para realizar esta operación.");
            }
        }
    }
}
