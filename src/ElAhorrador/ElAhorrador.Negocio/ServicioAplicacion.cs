using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Datos.Repositorios;
using ElAhorrador.Negocio.Rotacion;
using ElAhorrador.Negocio.Servicios;

namespace ElAhorrador.Negocio
{
    public sealed class ServiciosAplicacion : IServiciosAplicacion
    {
        public ServicioAdministracion Administracion { get; }
        public ServicioSistema Sistema { get; }
        public ServicioUsuarios Usuarios { get; }
        public ServicioCatalogos Catalogos { get; }
        public ServicioInventario Inventario { get; }
        public ServicioRevisionInventario Revisiones { get; }

        public ServiciosAplicacion(
            IRepositorioSistema repositorioSistema,
            IRepositorioUsuarios repositorioUsuarios,
            IRepositorioCatalogos repositorioCatalogos,
            IRepositorioInventario repositorioInventario,
            IRepositorioRevision repositorioRevision,
            ISelectorRotacion selectorRotacion,
            IRepositorioAdministracion repositorioAdministracion)
        {
            Administracion = new ServicioAdministracion(repositorioAdministracion);
            Sistema = new ServicioSistema(repositorioSistema);
            Usuarios = new ServicioUsuarios(repositorioUsuarios);
            Catalogos = new ServicioCatalogos(repositorioCatalogos);
            Inventario = new ServicioInventario(repositorioInventario, repositorioCatalogos, selectorRotacion);
            Revisiones = new ServicioRevisionInventario(repositorioRevision);
        }

        // Compone la infraestructura de datos internamente para que Presentacion no referencie a Datos.
        public static IServiciosAplicacion CrearPorDefecto()
        {
            var conexion = new ConexionSql();

            return new ServiciosAplicacion(
                new RepositorioSistemaSql(conexion, inicializarSiFalta: true),
                new RepositorioUsuariosSql(conexion),
                new RepositorioCatalogosSql(conexion),
                new RepositorioInventarioSql(conexion),
                new RepositorioRevisionSql(conexion),
                new SelectorRotacion(),
                new RepositorioAdministracionSql(conexion));
        }
    }
}
