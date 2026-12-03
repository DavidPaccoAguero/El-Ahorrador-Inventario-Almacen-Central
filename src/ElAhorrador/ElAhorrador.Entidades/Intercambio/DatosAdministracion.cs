namespace ElAhorrador.Entidades.Intercambio;

public enum CatalogoAdministrable { Zonas, Ubicaciones, Unidades, Existencias, Clasificaciones, Conservacion, Productos }

public sealed record DatosCuenta(int Id, string Usuario, string Nombre, bool Jefe, bool Activa, string Clave);
public sealed record DatosZona(int Id, string Nombre, string Descripcion, int Clase, bool Activa,
    bool Seco, bool Refrigerado, bool Congelado);
public sealed record DatosUbicacion(int Id, string Codigo, string Nombre, string Descripcion, int Zona,
    int Conservacion, bool Activa);
public sealed record DatosUnidad(int Id, string Nombre, string Simbolo, string Descripcion, string Dimension,
    decimal? Factor, bool Stock, bool Activa);
public sealed record FiltroHistorial(DateTime Desde, DateTime Hasta, string Tipo, string Producto, string Autor, string Local);
