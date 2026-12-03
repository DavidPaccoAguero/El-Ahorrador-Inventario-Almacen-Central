using System.Data;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Negocio.Servicios;

public sealed class ServicioAdministracion(IRepositorioAdministracion repositorio)
{
    public DataTable Pendientes(Sesion sesion, bool vencimientos) =>
        Leer(sesion, jefe => repositorio.Pendientes(jefe, vencimientos));

    public void Decidir(Sesion sesion, int solicitud, bool autoriza, string observacion)
    {
        ValidarObservacion(observacion);
        Guardar(sesion, jefe => repositorio.Decidir(jefe, solicitud, autoriza, observacion.Trim()));
    }

    public void Verificar(Sesion sesion, int grupo, DateTime fecha, string observacion)
    {
        ValidarObservacion(observacion);
        Guardar(sesion, jefe => repositorio.Verificar(jefe, grupo, fecha, observacion.Trim()));
    }

    public DataTable Historial(Sesion sesion, FiltroHistorial filtro) =>
        Leer(sesion, jefe => repositorio.Historial(jefe, filtro));

    public DataTable Cuentas(Sesion sesion) => Leer(sesion, repositorio.Cuentas);

    public void GuardarCuenta(Sesion sesion, DatosCuenta cuenta)
    {
        if (string.IsNullOrWhiteSpace(cuenta.Usuario) || cuenta.Usuario.Length > 40 ||
            string.IsNullOrWhiteSpace(cuenta.Nombre) || cuenta.Nombre.Length > 120)
            throw new InvalidOperationException("Ingrese usuario y nombre completo dentro de sus límites.");
        if ((cuenta.Id == 0 || cuenta.Clave.Length > 0) && (cuenta.Clave.Length < 8 || cuenta.Clave.Length > 128))
            throw new InvalidOperationException("La contraseña debe tener entre 8 y 128 caracteres.");

        Guardar(sesion, jefe =>
        {
            if (cuenta.Clave.Length == 0)
            {
                repositorio.GuardarCuenta(jefe, cuenta, null, null, null);
                return;
            }

            var clave = CriptografiaContrasena.CrearVerificador(cuenta.Clave);
            try
            {
                repositorio.GuardarCuenta(jefe, cuenta with { Clave = "" }, clave.Hash, clave.Sal, clave.Iteraciones);
            }
            finally
            {
                Array.Clear(clave.Hash);
                Array.Clear(clave.Sal);
            }
        });
    }

    public DataTable Catalogo(Sesion sesion, CatalogoAdministrable catalogo) =>
        Leer(sesion, jefe => repositorio.Catalogo(jefe, catalogo));
    public void GuardarZona(Sesion sesion, DatosZona zona) => Guardar(sesion, jefe => repositorio.GuardarZona(jefe, zona));
    public void GuardarUbicacion(Sesion sesion, DatosUbicacion ubicacion) =>
        Guardar(sesion, jefe => repositorio.GuardarUbicacion(jefe, ubicacion));
    public void GuardarUnidad(Sesion sesion, DatosUnidad unidad) => Guardar(sesion, jefe => repositorio.GuardarUnidad(jefe, unidad));
    public void GuardarExistencia(Sesion sesion, int producto, int unidad, int ubicacion, bool activo) =>
        Guardar(sesion, jefe => repositorio.GuardarExistencia(jefe, producto, unidad, ubicacion, activo));

    private static void ValidarObservacion(string observacion)
    {
        if (string.IsNullOrWhiteSpace(observacion) || observacion.Length > 300)
            throw new InvalidOperationException("Ingrese una observación de hasta 300 caracteres.");
    }

    private static int Jefe(Sesion sesion)
    {
        if (sesion is null || !sesion.TienePermisoJefe())
            throw new InvalidOperationException("Esta operación requiere una sesión activa de Jefe de Almacén.");
        return sesion.IdUsuario;
    }

    private static DataTable Leer(Sesion sesion, Func<int, DataTable> consulta)
    {
        int jefe = Jefe(sesion);
        try { return consulta(jefe); }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ManejadorErroresSql.TraducirMensaje(ex, "Consulta de administración"), ex);
        }
    }

    private static void Guardar(Sesion sesion, Action<int> cambio)
    {
        int jefe = Jefe(sesion);
        try { cambio(jefe); }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ManejadorErroresSql.TraducirMensaje(ex, "Registro de administración"), ex);
        }
    }
}
