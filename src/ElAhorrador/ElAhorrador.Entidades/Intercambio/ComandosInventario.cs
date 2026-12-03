using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Dominio;

namespace ElAhorrador.Entidades.Intercambio
{
    public class DatosNuevoProducto
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string PresentacionFisica { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public int IdTipoConservacion { get; set; }
        public bool ControlLote { get; set; } = true;
        public bool ControlVencimiento { get; set; } = true;
        public int IdUnidadMedidaInicial { get; set; }
        public int IdUbicacionInicial { get; set; }
    }

    public class DatosModificarProducto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string PresentacionFisica { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public int IdTipoConservacion { get; set; }
        public bool ControlLote { get; set; }
        public bool ControlVencimiento { get; set; }
    }

    public class DatosNuevaCategoria
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int IdClasificacion { get; set; }
        public int? IdCategoriaSuperior { get; set; }
    }

    public class DatosModificarCategoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int IdClasificacion { get; set; }
        public int? IdCategoriaSuperior { get; set; }
    }

    public class ComandoEntrada
    {
        public int NumeroConfirmacion { get; set; }
        public TipoEntrada Tipo { get; set; } = TipoEntrada.CompraProveedor;
        public string? NombreProveedor { get; set; }
        public int? IdLocalOrigen { get; set; }
        public string Conductor { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public DateOnly FechaCorte { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public List<DetalleEntrada> Detalles { get; set; } = new();
    }

    public class FiltroStock
    {
        public int? IdProducto { get; set; }
        public int? IdUbicacion { get; set; }
        public DateOnly FechaCorte { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 100;
    }

    public class FilaStock
    {
        public int TotalFilas { get; set; }
        public int IdExistencia { get; set; }
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public int IdUnidadMedida { get; set; }
        public string UnidadControl { get; set; } = string.Empty;
        public DimensionMedida Dimension { get; set; }
        public decimal? FactorBase { get; set; }
        public byte DecimalesPermitidos { get; set; }
        public int IdUbicacion { get; set; }
        public string CodigoUbicacion { get; set; } = string.Empty;
        public string NombreUbicacion { get; set; } = string.Empty;
        public decimal Registrada { get; set; }
        public decimal Habilitada { get; set; }

        public string RegistradaTexto => UnidadMedida.FormatearCantidad(Registrada, DecimalesPermitidos);
        public string HabilitadaTexto => UnidadMedida.FormatearCantidad(Habilitada, DecimalesPermitidos);
    }

    public class FilaGrupoStock
    {
        public int IdGrupo { get; set; }
        public int IdExistencia { get; set; }
        public string Lote { get; set; } = string.Empty;
        public OrigenLote? OrigenLote { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public DateOnly? Vencimiento { get; set; }
        public EstadoVerificacionVencimiento EstadoVerificacion { get; set; }
        public decimal CantidadRegistrada { get; set; }
        public byte DecimalesPermitidos { get; set; }
        public bool ControlVencimiento { get; set; }
        public bool TieneRevisionPendiente { get; set; }
        public bool HabilitadoParaSalida { get; set; }
        public string CondicionDespacho { get; set; } = string.Empty;

        public string GrupoLote => $"{IdGrupo} - {Lote}";
        public string RecepcionTexto => FechaRecepcion.ToString("dd/MM/yyyy");
        public string VencimientoTexto =>
            Vencimiento.HasValue
                ? Vencimiento.Value.ToString("dd/MM/yyyy")
                : (EstadoVerificacion == EstadoVerificacionVencimiento.Pendiente ? "Pendiente" : "No aplica");
        public string VerificacionTexto => ConversorEnumeraciones.ATextoVisible(EstadoVerificacion);
        public string CantidadTexto => UnidadMedida.FormatearCantidad(CantidadRegistrada, DecimalesPermitidos);
        public string EtiquetaCombo => $"{GrupoLote} | Cant: {CantidadTexto} | {CondicionDespacho}";
    }

    public class SolicitudEquivalencia
    {
        public decimal Cantidad { get; set; }
        public int IdUnidadOrigen { get; set; }
        public int IdUnidadDestino { get; set; }
    }

    public class ItemDetalleSalida
    {
        public int IdProducto { get; set; }
        public int IdExistencia { get; set; }
        public string DescripcionProducto { get; set; } = string.Empty;
        public string UnidadControl { get; set; } = string.Empty;
        public string CodigoUbicacion { get; set; } = string.Empty;
        public byte DecimalesPermitidos { get; set; }
        public decimal CantidadEntregada { get; set; }
        public string CriterioRotacion { get; set; } = "FIFO";

        public string CantidadTexto => UnidadMedida.FormatearCantidad(CantidadEntregada, DecimalesPermitidos);
    }

    public class ComandoSalida
    {
        public int NumeroConfirmacion { get; set; }
        public int IdLocalDestino { get; set; }
        public string ResponsableRecepcion { get; set; } = string.Empty;
        public string Conductor { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public DateOnly FechaCorte { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public List<ItemDetalleSalida> Detalles { get; set; } = new();
        public List<AsignacionGrupoSalida> Asignaciones { get; set; } = new();
    }
}
