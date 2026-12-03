using System.Data;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Datos.Infraestructura;
using ElAhorrador.Entidades.Intercambio;
using Microsoft.Data.SqlClient;

namespace ElAhorrador.Datos.Repositorios;

public sealed class RepositorioAdministracionSql(ConexionSql conexionSql) : IRepositorioAdministracion
{
    public DataTable Pendientes(int jefe, bool vencimientos) =>
        Leer("usp_Revision_ListarPendientes", jefe, ("Vencimientos", vencimientos));

    public void Decidir(int jefe, int solicitud, bool autoriza, string observacion) =>
        Guardar("usp_Revision_Decidir", jefe, ("IdOperacion", solicitud), ("Autoriza", autoriza), ("Observacion", observacion));

    public void Verificar(int jefe, int grupo, DateTime fecha, string observacion) =>
        Guardar("usp_Revision_VerificarVencimiento", jefe, ("IdGrupo", grupo), ("Vencimiento", fecha.Date), ("Observacion", observacion));

    public DataTable Historial(int jefe, FiltroHistorial filtro) =>
        Leer("usp_Historial_Consultar", jefe, ("Desde", filtro.Desde.Date), ("Hasta", filtro.Hasta.Date),
            ("Tipo", NuloSiVacio(filtro.Tipo)), ("Producto", NuloSiVacio(filtro.Producto)),
            ("Autor", NuloSiVacio(filtro.Autor)), ("Local", NuloSiVacio(filtro.Local)));

    public DataTable Cuentas(int jefe) => Leer("usp_Usuario_Listar", jefe);

    public void GuardarCuenta(int jefe, DatosCuenta cuenta, byte[]? hash, byte[]? sal, int? iteraciones) =>
        Guardar("usp_Usuario_Guardar", jefe, ("IdCuenta", cuenta.Id), ("Usuario", cuenta.Usuario),
            ("Nombre", cuenta.Nombre), ("Rol", cuenta.Jefe ? "JEFE_ALMACEN" : "AUXILIAR_ALMACEN"),
            ("Activo", cuenta.Activa), ("Hash", hash), ("Sal", sal), ("Iteraciones", iteraciones));

    public DataTable Catalogo(int jefe, CatalogoAdministrable catalogo) =>
        Leer("usp_Catalogo_AdministrarListar", jefe, ("Catalogo", catalogo.ToString().ToUpperInvariant()));

    public void GuardarZona(int jefe, DatosZona zona) =>
        Guardar("usp_Zona_Guardar", jefe, ("Id", zona.Id), ("Nombre", zona.Nombre), ("Descripcion", zona.Descripcion),
            ("Clase", zona.Clase), ("Activo", zona.Activa), ("Seco", zona.Seco), ("Refrigerado", zona.Refrigerado),
            ("Congelado", zona.Congelado));

    public void GuardarUbicacion(int jefe, DatosUbicacion ubicacion) =>
        Guardar("usp_Ubicacion_Guardar", jefe, ("Id", ubicacion.Id), ("Codigo", ubicacion.Codigo),
            ("Nombre", ubicacion.Nombre), ("Descripcion", ubicacion.Descripcion), ("Zona", ubicacion.Zona),
            ("Conservacion", ubicacion.Conservacion), ("Activo", ubicacion.Activa));

    public void GuardarUnidad(int jefe, DatosUnidad unidad) =>
        Guardar("usp_Unidad_Guardar", jefe, ("Id", unidad.Id), ("Nombre", unidad.Nombre), ("Simbolo", unidad.Simbolo),
            ("Descripcion", unidad.Descripcion), ("Dimension", unidad.Dimension), ("Factor", unidad.Factor),
            ("Stock", unidad.Stock), ("Activo", unidad.Activa));

    public void GuardarExistencia(int jefe, int producto, int unidad, int ubicacion, bool activo) =>
        Guardar("usp_Existencia_Guardar", jefe, ("Producto", producto), ("Unidad", unidad), ("Ubicacion", ubicacion),
            ("Activo", activo));

    private DataTable Leer(string procedimiento, int jefe, params (string Nombre, object? Valor)[] parametros)
    {
        using SqlConnection conexion = conexionSql.CrearConexion();
        using SqlCommand comando = CrearComando(conexion, procedimiento, jefe, parametros);
        conexion.Open();
        using SqlDataReader lector = comando.ExecuteReader();
        var tabla = new DataTable();
        tabla.Load(lector);
        return tabla;
    }

    private void Guardar(string procedimiento, int jefe, params (string Nombre, object? Valor)[] parametros)
    {
        using SqlConnection conexion = conexionSql.CrearConexion();
        using SqlCommand comando = CrearComando(conexion, procedimiento, jefe, parametros);
        conexion.Open();
        comando.ExecuteNonQuery();
    }

    private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento, int jefe,
        (string Nombre, object? Valor)[] parametros)
    {
        var comando = new SqlCommand($"dbo.{procedimiento}", conexion) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = jefe;
        foreach (var parametro in parametros)
        {
            var p = comando.Parameters.AddWithValue("@" + parametro.Nombre, parametro.Valor ?? DBNull.Value);
            if (parametro.Valor is DateTime)
                p.SqlDbType = SqlDbType.Date;
            else if (parametro.Nombre is "Hash" or "Sal")
                p.SqlDbType = SqlDbType.VarBinary;
            else if (parametro.Nombre == "Factor")
            {
                p.SqlDbType = SqlDbType.Decimal;
                p.Precision = 18;
                p.Scale = 9;
            }
        }
        return comando;
    }

    private static string? NuloSiVacio(string texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
