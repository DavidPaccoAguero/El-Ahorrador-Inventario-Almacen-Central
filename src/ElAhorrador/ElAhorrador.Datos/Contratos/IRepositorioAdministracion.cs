using System.Data;
using ElAhorrador.Entidades.Intercambio;

namespace ElAhorrador.Datos.Contratos;

public interface IRepositorioAdministracion
{
    DataTable Pendientes(int jefe, bool vencimientos);
    void Decidir(int jefe, int solicitud, bool autoriza, string observacion);
    void Verificar(int jefe, int grupo, DateTime fecha, string observacion);
    DataTable Historial(int jefe, FiltroHistorial filtro);
    DataTable Cuentas(int jefe);
    void GuardarCuenta(int jefe, DatosCuenta cuenta, byte[]? hash, byte[]? sal, int? iteraciones);
    DataTable Catalogo(int jefe, CatalogoAdministrable catalogo);
    void GuardarZona(int jefe, DatosZona zona);
    void GuardarUbicacion(int jefe, DatosUbicacion ubicacion);
    void GuardarUnidad(int jefe, DatosUnidad unidad);
    void GuardarExistencia(int jefe, int producto, int unidad, int ubicacion, bool activo);
}
