using System;
using System.Collections.Generic;
using System.Text;

namespace ElAhorrador.Entidades
{
    public enum RolUsuario
    {
        JefeAlmacen,
        AuxiliarAlmacen
    }

    public enum DimensionMedida
    {
        Masa,
        Volumen,
        Unidad,
        Presentacion
    }

    public enum TipoEntrada
    {
        CompraProveedor,
        DevolucionLocal
    }

    public enum TipoIncidencia
    {
        Faltante,
        NoAceptado,
        Observacion
    }

    public enum ResultadoVerificacion
    {
        Conforme,
        ConIncidencia
    }

    public enum EstadoVerificacionVencimiento
    {
        NoRequerido,
        Pendiente,
        Verificado
    }

    public enum OrigenLote
    {
        Fabricante,
        Interno
    }

    public enum TipoOperacionRevisable
    {
        Ajuste,
        Perdida
    }

    public enum DireccionAjuste
    {
        Aumento,
        Disminucion
    }

    public enum EstadoRevision
    {
        Pendiente,
        Autorizado,
        Rechazado
    }

    public enum TipoOperacionHistorial
    {
        Entrada,
        Incidencia,
        Salida,
        Ajuste,
        Perdida,
        Decision,
        VerificacionVencimiento
    }

    public static class ConversorEnumeraciones
    {
        public static string ASql(RolUsuario rol) => rol switch
        {
            RolUsuario.JefeAlmacen => "JEFE_ALMACEN",
            RolUsuario.AuxiliarAlmacen => "AUXILIAR_ALMACEN",
            _ => throw new ArgumentOutOfRangeException(nameof(rol))
        };

        public static RolUsuario ARolUsuario(string valorSql) => valorSql.Trim().ToUpperInvariant() switch
        {
            "JEFE_ALMACEN" => RolUsuario.JefeAlmacen,
            "AUXILIAR_ALMACEN" => RolUsuario.AuxiliarAlmacen,
            _ => throw new ArgumentException($"Rol de usuario no reconocido: '{valorSql}'.", nameof(valorSql))
        };

        public static string ATextoVisible(RolUsuario rol) => rol switch
        {
            RolUsuario.JefeAlmacen => "Jefe de Almacén",
            RolUsuario.AuxiliarAlmacen => "Auxiliar de Almacén",
            _ => rol.ToString()
        };

        public static string ASql(DimensionMedida dimension) => dimension switch
        {
            DimensionMedida.Masa => "MASA",
            DimensionMedida.Volumen => "VOLUMEN",
            DimensionMedida.Unidad => "UNIDAD",
            DimensionMedida.Presentacion => "PRESENTACION",
            _ => throw new ArgumentOutOfRangeException(nameof(dimension))
        };

        public static DimensionMedida ADimensionMedida(string valorSql) => valorSql.Trim().ToUpperInvariant() switch
        {
            "MASA" => DimensionMedida.Masa,
            "VOLUMEN" => DimensionMedida.Volumen,
            "UNIDAD" => DimensionMedida.Unidad,
            "PRESENTACION" => DimensionMedida.Presentacion,
            _ => throw new ArgumentException($"Dimensión no reconocida: '{valorSql}'.", nameof(valorSql))
        };

        public static string ASql(TipoEntrada tipo) => tipo switch
        {
            TipoEntrada.CompraProveedor => "COMPRA_PROVEEDOR",
            TipoEntrada.DevolucionLocal => "DEVOLUCION_LOCAL",
            _ => throw new ArgumentOutOfRangeException(nameof(tipo))
        };

        public static TipoEntrada ATipoEntrada(string valorSql) => valorSql.Trim().ToUpperInvariant() switch
        {
            "COMPRA_PROVEEDOR" => TipoEntrada.CompraProveedor,
            "DEVOLUCION_LOCAL" => TipoEntrada.DevolucionLocal,
            _ => throw new ArgumentException($"Tipo de entrada no reconocido: '{valorSql}'.", nameof(valorSql))
        };

        public static string ASql(EstadoVerificacionVencimiento estado) => estado switch
        {
            EstadoVerificacionVencimiento.NoRequerido => "NO_REQUERIDO",
            EstadoVerificacionVencimiento.Pendiente => "PENDIENTE",
            EstadoVerificacionVencimiento.Verificado => "VERIFICADO",
            _ => throw new ArgumentOutOfRangeException(nameof(estado))
        };

        public static EstadoVerificacionVencimiento AEstadoVerificacion(string valorSql) => valorSql.Trim().ToUpperInvariant() switch
        {
            "NO_REQUERIDO" => EstadoVerificacionVencimiento.NoRequerido,
            "PENDIENTE" => EstadoVerificacionVencimiento.Pendiente,
            "VERIFICADO" => EstadoVerificacionVencimiento.Verificado,
            _ => throw new ArgumentException($"Estado de verificación no reconocido: '{valorSql}'.", nameof(valorSql))
        };

        public static string ATextoVisible(EstadoVerificacionVencimiento estado) => estado switch
        {
            EstadoVerificacionVencimiento.Verificado => "Verificado",
            EstadoVerificacionVencimiento.Pendiente => "Pendiente",
            EstadoVerificacionVencimiento.NoRequerido => "No requerido",
            _ => estado.ToString()
        };

        public static OrigenLote? AOrigenLote(string? valorSql)
        {
            if (string.IsNullOrWhiteSpace(valorSql))
            {
                return null;
            }

            return valorSql.Trim().ToUpperInvariant() switch
            {
                "FABRICANTE" => OrigenLote.Fabricante,
                "INTERNO" => OrigenLote.Interno,
                _ => throw new ArgumentException($"Origen de lote no reconocido: '{valorSql}'.", nameof(valorSql))
            };
        }

        public static string ASql(DireccionAjuste direccion) => direccion switch
        {
            DireccionAjuste.Aumento => "AUMENTO",
            DireccionAjuste.Disminucion => "DISMINUCION",
            _ => throw new ArgumentOutOfRangeException(nameof(direccion))
        };

        public static string ASql(TipoOperacionRevisable tipo) => tipo switch
        {
            TipoOperacionRevisable.Ajuste => "AJUSTE",
            TipoOperacionRevisable.Perdida => "PERDIDA",
            _ => throw new ArgumentOutOfRangeException(nameof(tipo))
        };

        public static string ASql(EstadoRevision estado) => estado switch
        {
            EstadoRevision.Pendiente => "PENDIENTE",
            EstadoRevision.Autorizado => "AUTORIZADO",
            EstadoRevision.Rechazado => "RECHAZADO",
            _ => throw new ArgumentOutOfRangeException(nameof(estado))
        };
    }
}
