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

    public DataTable Historial(Sesion sesion, FiltroHistorial filtro)
    {
        Jefe(sesion);
        if (filtro is null)
            throw new InvalidOperationException("Indique los filtros de consulta del historial.");
        if (filtro.Desde.Date > filtro.Hasta.Date)
            throw new InvalidOperationException("La fecha inicial debe ser anterior o igual a la final.");

        return Leer(sesion, jefe => repositorio.Historial(jefe, filtro));
    }

    public DataTable Cuentas(Sesion sesion) => Leer(sesion, repositorio.Cuentas);

    public void GuardarCuenta(Sesion sesion, DatosCuenta cuenta)
    {
        Jefe(sesion);
        if (cuenta is null)
            throw new InvalidOperationException("Ingrese los datos de la cuenta de usuario.");

        string claveTexto = cuenta.Clave ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cuenta.Usuario) || cuenta.Usuario.Length > 40 ||
            string.IsNullOrWhiteSpace(cuenta.Nombre) || cuenta.Nombre.Length > 120)
            throw new InvalidOperationException("Ingrese usuario y nombre completo dentro de sus límites.");
        if ((cuenta.Id == 0 || claveTexto.Length > 0) && (claveTexto.Length < 8 || claveTexto.Length > 128))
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
    public void GuardarZona(Sesion sesion, DatosZona zona)
    {
        Jefe(sesion);
        if (zona is null)
            throw new InvalidOperationException("Ingrese los datos de la zona.");
        if (string.IsNullOrWhiteSpace(zona.Nombre) || zona.Nombre.Trim().Length > 80)
            throw new InvalidOperationException("Ingrese un nombre de zona de hasta 80 caracteres.");
        if (zona.Descripcion is not null && zona.Descripcion.Length > 250)
            throw new InvalidOperationException("La descripción de la zona no puede superar los 250 caracteres.");
        if (zona.Clase <= 0)
            throw new InvalidOperationException("Seleccione una clasificación válida para la zona.");
        if (zona.Activa && !zona.Seco && !zona.Refrigerado && !zona.Congelado)
            throw new InvalidOperationException("Una zona activa debe habilitar al menos una condición de conservación.");

        Guardar(sesion, jefe => repositorio.GuardarZona(jefe, zona));
    }

    public void GuardarUbicacion(Sesion sesion, DatosUbicacion ubicacion)
    {
        Jefe(sesion);
        if (ubicacion is null)
            throw new InvalidOperationException("Ingrese los datos de la ubicación.");
        if (string.IsNullOrWhiteSpace(ubicacion.Codigo) || ubicacion.Codigo.Trim().Length > 30 ||
            string.IsNullOrWhiteSpace(ubicacion.Nombre) || ubicacion.Nombre.Trim().Length > 80)
            throw new InvalidOperationException("Ingrese código y nombre válidos para la ubicación.");
        if (ubicacion.Zona <= 0 || ubicacion.Conservacion <= 0)
            throw new InvalidOperationException("Seleccione una zona y una condición de conservación válidas.");

        Guardar(sesion, jefe => repositorio.GuardarUbicacion(jefe, ubicacion));
    }

    public void GuardarUnidad(Sesion sesion, DatosUnidad unidad)
    {
        Jefe(sesion);
        if (unidad is null)
            throw new InvalidOperationException("Ingrese los datos de la unidad de medida.");
        if (string.IsNullOrWhiteSpace(unidad.Nombre) || unidad.Nombre.Trim().Length > 60 ||
            string.IsNullOrWhiteSpace(unidad.Simbolo) || unidad.Simbolo.Trim().Length > 15)
            throw new InvalidOperationException("Ingrese nombre y símbolo válidos para la unidad.");

        string dimension = (unidad.Dimension ?? string.Empty).Trim().ToUpperInvariant();
        if (dimension != "MASA" && dimension != "VOLUMEN" && dimension != "UNIDAD" && dimension != "PRESENTACION")
            throw new InvalidOperationException("Seleccione una dimensión válida (MASA, VOLUMEN, UNIDAD o PRESENTACION).");

        if ((dimension == "MASA" || dimension == "VOLUMEN") && (!unidad.Factor.HasValue || unidad.Factor.Value <= 0m))
            throw new InvalidOperationException("Las unidades de masa o volumen requieren un factor de equivalencia positivo.");

        if ((dimension == "UNIDAD" || dimension == "PRESENTACION") && unidad.Factor.HasValue)
            throw new InvalidOperationException("Las unidades enteras o presentaciones comerciales no admiten factor de equivalencia.");

        Guardar(sesion, jefe => repositorio.GuardarUnidad(jefe, unidad));
    }

    public void GuardarExistencia(Sesion sesion, int producto, int unidad, int ubicacion, bool activo)
    {
        Jefe(sesion);
        if (producto <= 0 || unidad <= 0 || ubicacion <= 0)
            throw new InvalidOperationException("Seleccione un producto, una unidad y una ubicación válidos.");

        Guardar(sesion, jefe => repositorio.GuardarExistencia(jefe, producto, unidad, ubicacion, activo));
    }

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
