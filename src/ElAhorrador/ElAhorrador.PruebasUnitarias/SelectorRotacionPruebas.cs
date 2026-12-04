using System;
using System.Collections.Generic;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Negocio.Rotacion;

namespace ElAhorrador.PruebasUnitarias
{
    internal static class SelectorRotacionPruebas
    {
        public static void CP13_SelectorRotacion_AplicaFefo()
        {
            var selector = new SelectorRotacion();
            var corte = new DateOnly(2026, 12, 4);
            var grupos = new List<GrupoExistencia>
            {
                new()
                {
                    IdGrupo = 502, IdExistencia = 1, ControlVencimiento = true, DecimalesPermitidos = 0,
                    FechaRecepcion = new DateTime(2026, 11, 7, 9, 15, 0),
                    Vencimiento = new DateOnly(2027, 2, 10),
                    EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado,
                    CantidadRegistrada = 9m
                },
                new()
                {
                    IdGrupo = 501, IdExistencia = 1, ControlVencimiento = true, DecimalesPermitidos = 0,
                    FechaRecepcion = new DateTime(2026, 11, 7, 9, 15, 0),
                    Vencimiento = new DateOnly(2027, 1, 10),
                    EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado,
                    CantidadRegistrada = 6m
                }
            };

            PropuestaSalida propuesta = selector.SeleccionarGrupos(1, 8m, grupos, corte);

            Verificador.EsVerdadero(propuesta.Exito, "La propuesta FEFO debe generarse correctamente.");
            Verificador.SonIguales("FEFO", propuesta.CriterioRotacion, "El criterio debe ser FEFO.");
            Verificador.SonIguales(2, propuesta.Asignaciones.Count, "Debe usar 2 grupos.");
            Verificador.SonIguales(501, propuesta.Asignaciones[0].IdGrupo, "Primero debe asignar el grupo 501.");
            Verificador.SonIguales(6m, propuesta.Asignaciones[0].CantidadAsignada, "Debe asignar 6 del grupo 501.");
            Verificador.SonIguales(502, propuesta.Asignaciones[1].IdGrupo, "Segundo debe asignar el grupo 502.");
            Verificador.SonIguales(2m, propuesta.Asignaciones[1].CantidadAsignada, "Debe asignar 2 del grupo 502.");
        }

        public static void CP14_SelectorRotacion_AplicaFifoConDesempate()
        {
            var selector = new SelectorRotacion();
            var corte = new DateOnly(2026, 12, 4);
            var mismaFecha = new DateTime(2026, 11, 2, 8, 0, 0);
            var grupos = new List<GrupoExistencia>
            {
                new()
                {
                    IdGrupo = 602, IdExistencia = 5, ControlVencimiento = false, DecimalesPermitidos = 0,
                    FechaRecepcion = mismaFecha, EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.NoRequerido,
                    CantidadRegistrada = 3m
                },
                new()
                {
                    IdGrupo = 601, IdExistencia = 5, ControlVencimiento = false, DecimalesPermitidos = 0,
                    FechaRecepcion = mismaFecha, EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.NoRequerido,
                    CantidadRegistrada = 4m
                },
                new()
                {
                    IdGrupo = 603, IdExistencia = 5, ControlVencimiento = false, DecimalesPermitidos = 0,
                    FechaRecepcion = new DateTime(2026, 11, 5, 8, 0, 0),
                    EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.NoRequerido,
                    CantidadRegistrada = 5m
                }
            };

            PropuestaSalida propuesta = selector.SeleccionarGrupos(5, 5m, grupos, corte);

            Verificador.EsVerdadero(propuesta.Exito, "La propuesta FIFO debe generarse correctamente.");
            Verificador.SonIguales("FIFO", propuesta.CriterioRotacion, "El criterio debe ser FIFO.");
            Verificador.SonIguales(601, propuesta.Asignaciones[0].IdGrupo, "Debe desempatar eligiendo primero el menor IdGrupo (601).");
            Verificador.SonIguales(4m, propuesta.Asignaciones[0].CantidadAsignada, "Debe asignar 4 del grupo 601.");
            Verificador.SonIguales(602, propuesta.Asignaciones[1].IdGrupo, "Luego debe tomar del grupo 602.");
            Verificador.SonIguales(1m, propuesta.Asignaciones[1].CantidadAsignada, "Debe asignar 1 del grupo 602.");
        }

        public static void CP15_SelectorRotacion_ExcluyeGruposNoHabilitados()
        {
            var selector = new SelectorRotacion();
            var corte = new DateOnly(2026, 12, 4);
            var grupos = new List<GrupoExistencia>
            {
                new()
                {
                    IdGrupo = 701, IdExistencia = 2, ControlVencimiento = true, DecimalesPermitidos = 0,
                    FechaRecepcion = new DateTime(2026, 11, 1), Vencimiento = new DateOnly(2026, 12, 1),
                    EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado, CantidadRegistrada = 10m
                },
                new()
                {
                    IdGrupo = 702, IdExistencia = 2, ControlVencimiento = true, DecimalesPermitidos = 0,
                    FechaRecepcion = new DateTime(2026, 11, 2), Vencimiento = new DateOnly(2027, 1, 1),
                    EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado,
                    TieneRevisionPendiente = true, CantidadRegistrada = 10m
                },
                new()
                {
                    IdGrupo = 703, IdExistencia = 2, ControlVencimiento = true, DecimalesPermitidos = 0,
                    FechaRecepcion = new DateTime(2026, 11, 3), Vencimiento = new DateOnly(2027, 2, 1),
                    EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.Verificado, CantidadRegistrada = 4m
                }
            };

            PropuestaSalida propuesta = selector.SeleccionarGrupos(2, 4m, grupos, corte);

            Verificador.EsVerdadero(propuesta.Exito, "Debe generar propuesta usando el único grupo habilitado.");
            Verificador.SonIguales(1, propuesta.Asignaciones.Count, "Solo debe asignar 1 grupo.");
            Verificador.SonIguales(703, propuesta.Asignaciones[0].IdGrupo, "El grupo asignado debe ser 703.");
        }

        public static void CP16_SelectorRotacion_RechazaStockInsuficienteYExcesoDecimales()
        {
            var selector = new SelectorRotacion();
            var corte = new DateOnly(2026, 12, 4);
            var grupos = new List<GrupoExistencia>
            {
                new()
                {
                    IdGrupo = 801, IdExistencia = 3, ControlVencimiento = false, DecimalesPermitidos = 0,
                    FechaRecepcion = new DateTime(2026, 11, 1),
                    EstadoVerificacionVencimiento = EstadoVerificacionVencimiento.NoRequerido,
                    CantidadRegistrada = 6m
                }
            };

            PropuestaSalida insuf = selector.SeleccionarGrupos(3, 10m, grupos, corte);
            PropuestaSalida dec = selector.SeleccionarGrupos(3, 2.5m, grupos, corte);

            Verificador.EsFalso(insuf.Exito, "Debe rechazar cuando falta stock habilitado.");
            Verificador.EsFalso(dec.Exito, "Debe rechazar decimales en una unidad entera.");
        }
    }
}
