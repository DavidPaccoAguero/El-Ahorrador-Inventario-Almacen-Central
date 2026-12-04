using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Linq;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Entidades;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio.Rotacion;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Negocio.Servicios
{
    public sealed class ServicioInventario
    {
        private readonly IRepositorioInventario _repositorioInventario;
        private readonly IRepositorioCatalogos _repositorioCatalogos;
        private readonly ISelectorRotacion _selectorRotacion;

        public ServicioInventario(
            IRepositorioInventario repositorioInventario,
            IRepositorioCatalogos repositorioCatalogos,
            ISelectorRotacion selectorRotacion)
        {
            _repositorioInventario = repositorioInventario;
            _repositorioCatalogos = repositorioCatalogos;
            _selectorRotacion = selectorRotacion;
        }

        public int ObtenerSiguienteConfirmacionEntrada(Sesion sesion)
        {
            ValidarSesionOperativa(sesion);
            return _repositorioInventario.SiguienteNumeroConfirmacionEntrada(sesion.IdUsuario);
        }

        public ResultadoRegistro RegistrarEntrada(Sesion sesion, ComandoEntrada comando)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                return ResultadoRegistro.Fallo("Se requiere una sesión activa para registrar entradas.");
            }

            if (comando == null)
            {
                return ResultadoRegistro.Fallo("Ingrese los datos de la recepción.");
            }

            if (comando.NumeroConfirmacion <= 0)
            {
                return ResultadoRegistro.Fallo("El número de confirmación de entrada no es válido.");
            }

            string conductor = comando.Conductor?.Trim() ?? string.Empty;
            string placa = comando.Placa?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(conductor) || string.IsNullOrEmpty(placa))
            {
                return ResultadoRegistro.Fallo("Complete los datos obligatorios de conductor y placa del vehículo.");
            }

            if (conductor.Length > 120) return ResultadoRegistro.Fallo("El nombre del conductor no puede superar los 120 caracteres.");
            if (placa.Length > 15) return ResultadoRegistro.Fallo("La placa del vehículo no puede superar los 15 caracteres.");
            if (!string.IsNullOrWhiteSpace(comando.Observaciones) && comando.Observaciones.Trim().Length > 300)
            {
                return ResultadoRegistro.Fallo("Las observaciones generales no pueden superar los 300 caracteres.");
            }

            if (comando.Tipo == TipoEntrada.CompraProveedor)
            {
                string proveedor = comando.NombreProveedor?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(proveedor))
                {
                    return ResultadoRegistro.Fallo("Ingrese o seleccione el proveedor de origen.");
                }

                if (proveedor.Length > 120)
                {
                    return ResultadoRegistro.Fallo("El nombre del proveedor no puede superar los 120 caracteres.");
                }

                comando.IdLocalOrigen = null;
            }
            else
            {
                if (!comando.IdLocalOrigen.HasValue || comando.IdLocalOrigen.Value <= 0)
                {
                    return ResultadoRegistro.Fallo("Seleccione el local de origen de la devolución.");
                }

                comando.NombreProveedor = null;
            }

            if (comando.Detalles == null || comando.Detalles.Count == 0)
            {
                return ResultadoRegistro.Fallo("Agregue al menos un renglón de mercadería antes de confirmar.");
            }

            var renglonesUsados = new HashSet<int>();
            foreach (DetalleEntrada detalle in comando.Detalles)
            {
                if (detalle.Renglon <= 0 || !renglonesUsados.Add(detalle.Renglon))
                {
                    return ResultadoRegistro.Fallo("Los números de renglón del detalle deben ser positivos y únicos.");
                }

                if (detalle.IdExistencia <= 0)
                {
                    return ResultadoRegistro.Fallo($"Renglón {detalle.Renglon}: seleccione una existencia asociada válida.");
                }

                var validacionCant = detalle.ValidarCantidades(detalle.DecimalesPermitidos);
                if (!validacionCant.EsValido)
                {
                    return ResultadoRegistro.Fallo($"Renglón {detalle.Renglon}: {validacionCant.MensajeError}");
                }

                if (!string.IsNullOrWhiteSpace(detalle.Lote) && detalle.Lote.Trim().Length > 60)
                {
                    return ResultadoRegistro.Fallo($"Renglón {detalle.Renglon}: el lote no puede superar los 60 caracteres.");
                }

                if (!string.IsNullOrWhiteSpace(detalle.ObservacionIncidencia) && detalle.ObservacionIncidencia.Trim().Length > 300)
                {
                    return ResultadoRegistro.Fallo($"Renglón {detalle.Renglon}: la observación no puede superar los 300 caracteres.");
                }

                if (detalle.CantidadAceptada > 0m &&
                    detalle.VencimientoComprobado &&
                    detalle.Vencimiento.HasValue &&
                    detalle.Vencimiento.Value < comando.FechaCorte)
                {
                    return ResultadoRegistro.Fallo(
                        $"Renglón {detalle.Renglon}: no se permite aceptar mercadería vencida. Registre cantidad aceptada en 0 y documente la incidencia.");
                }
            }

            return _repositorioInventario.RegistrarEntradaAtomica(sesion.IdUsuario, comando);
        }

        public List<FilaStock> ConsultarExistencias(Sesion sesion, FiltroStock filtro)
        {
            ValidarSesionOperativa(sesion);
            return _repositorioInventario.ConsultarExistencias(filtro ?? new FiltroStock());
        }

        public List<FilaGrupoStock> ConsultarGrupos(
            Sesion sesion,
            int idExistencia,
            DateOnly fechaCorte,
            bool soloConSaldo = false)
        {
            ValidarSesionOperativa(sesion);
            if (idExistencia <= 0)
            {
                return new List<FilaGrupoStock>();
            }

            return _repositorioInventario.ConsultarGrupos(idExistencia, fechaCorte, soloConSaldo);
        }

        public ResultadoEquivalencia CalcularEquivalenciaInformativa(
            Sesion sesion,
            SolicitudEquivalencia solicitud)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                return new ResultadoEquivalencia
                {
                    Exito = false,
                    Mensaje = "Se requiere una sesión activa para consultar equivalencias."
                };
            }

            if (solicitud == null || solicitud.Cantidad < 0m)
            {
                return new ResultadoEquivalencia
                {
                    Exito = false,
                    Mensaje = "Ingrese una cantidad mayor o igual a cero."
                };
            }

            List<UnidadMedida> unidades = _repositorioCatalogos.ListarUnidadesMedida(true);
            UnidadMedida? origen = null;
            UnidadMedida? destino = null;

            foreach (UnidadMedida unidad in unidades)
            {
                if (unidad.IdUnidadMedida == solicitud.IdUnidadOrigen)
                {
                    origen = unidad;
                }

                if (unidad.IdUnidadMedida == solicitud.IdUnidadDestino)
                {
                    destino = unidad;
                }
            }

            if (origen == null || destino == null)
            {
                return new ResultadoEquivalencia
                {
                    Exito = false,
                    Mensaje = "Seleccione unidades de medida activas válidas."
                };
            }

            if (!origen.AdmiteEquivalencia || !destino.AdmiteEquivalencia)
            {
                return new ResultadoEquivalencia
                {
                    Exito = false,
                    Mensaje = "Las equivalencias informativas solo aplican entre unidades de masa o de volumen (no sobre unidades enteras ni presentaciones)."
                };
            }

            if (origen.Dimension != destino.Dimension)
            {
                return new ResultadoEquivalencia
                {
                    Exito = false,
                    Mensaje = $"No se puede convertir entre dimensiones incompatibles ({origen.Dimension} y {destino.Dimension})."
                };
            }

            decimal enUnidadBase = solicitud.Cantidad * origen.FactorBase!.Value;
            decimal convertida = decimal.Round(enUnidadBase / destino.FactorBase!.Value, 6);

            string origTxt = solicitud.Cantidad.ToString("0.###");
            string destTxt = convertida.ToString("0.######");

            return new ResultadoEquivalencia
            {
                Exito = true,
                CantidadOrigen = solicitud.Cantidad,
                SimboloOrigen = origen.Simbolo,
                CantidadConvertida = convertida,
                SimboloDestino = destino.Simbolo,
                Mensaje = $"Equivalencia informativa: {origTxt} {origen.Simbolo} = {destTxt} {destino.Simbolo} (no modifica el stock registrado)."
            };
        }

        public int ObtenerSiguienteConfirmacionSalida(Sesion sesion)
        {
            ValidarSesionOperativa(sesion);
            return _repositorioInventario.SiguienteNumeroConfirmacionSalida(sesion.IdUsuario);
        }

        public PropuestaSalida PrepararSalida(
            Sesion sesion,
            int idExistencia,
            decimal cantidadSolicitada,
            DateOnly fechaCorte)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                return new PropuestaSalida
                {
                    Exito = false,
                    Mensaje = "Se requiere una sesión activa para preparar salidas."
                };
            }

            List<GrupoExistencia> grupos = _repositorioInventario.LeerGruposElegiblesSalida(idExistencia, fechaCorte);
            return _selectorRotacion.SeleccionarGrupos(idExistencia, cantidadSolicitada, grupos, fechaCorte);
        }

        public ResultadoRegistro ConfirmarSalida(Sesion sesion, ComandoSalida comando)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                return ResultadoRegistro.Fallo("Se requiere una sesión activa para confirmar salidas.");
            }

            if (comando == null)
            {
                return ResultadoRegistro.Fallo("Ingrese los datos de la salida.");
            }

            if (comando.NumeroConfirmacion <= 0)
            {
                return ResultadoRegistro.Fallo("El número de confirmación de salida no es válido.");
            }

            if (comando.IdLocalDestino <= 0)
            {
                return ResultadoRegistro.Fallo("Seleccione un local de destino activo.");
            }

            string responsable = comando.ResponsableRecepcion?.Trim() ?? string.Empty;
            string conductor = comando.Conductor?.Trim() ?? string.Empty;
            string placa = comando.Placa?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(responsable) || string.IsNullOrEmpty(conductor) || string.IsNullOrEmpty(placa))
            {
                return ResultadoRegistro.Fallo("Complete responsable de recepción, conductor y placa del vehículo.");
            }

            if (responsable.Length > 120) return ResultadoRegistro.Fallo("El responsable de recepción no puede superar los 120 caracteres.");
            if (conductor.Length > 120) return ResultadoRegistro.Fallo("El nombre del conductor no puede superar los 120 caracteres.");
            if (placa.Length > 15) return ResultadoRegistro.Fallo("La placa del vehículo no puede superar los 15 caracteres.");

            if (comando.Detalles == null || comando.Detalles.Count == 0 ||
                comando.Asignaciones == null || comando.Asignaciones.Count == 0)
            {
                return ResultadoRegistro.Fallo("Agregue al menos un ítem con su propuesta FEFO/FIFO antes de confirmar.");
            }

            var existenciasEnDetalle = new HashSet<int>();
            foreach (ItemDetalleSalida itemDetalle in comando.Detalles)
            {
                existenciasEnDetalle.Add(itemDetalle.IdExistencia);
            }

            var paresAsignacion = new HashSet<(int IdExistencia, int IdGrupo)>();
            foreach (AsignacionGrupoSalida asignacion in comando.Asignaciones)
            {
                if (asignacion.IdGrupo <= 0 || asignacion.CantidadAsignada <= 0m)
                {
                    return ResultadoRegistro.Fallo("Todas las asignaciones por grupo deben tener un grupo válido y una cantidad positiva.");
                }

                if (!existenciasEnDetalle.Contains(asignacion.IdExistencia))
                {
                    return ResultadoRegistro.Fallo("Una asignación de grupo corresponde a una existencia no incluida en el detalle de la salida.");
                }

                if (!paresAsignacion.Add((asignacion.IdExistencia, asignacion.IdGrupo)))
                {
                    return ResultadoRegistro.Fallo("No se permiten asignaciones duplicadas para el mismo grupo dentro de una salida.");
                }

                if (!UnidadMedida.EsPrecisionValida(asignacion.CantidadAsignada, asignacion.DecimalesPermitidos))
                {
                    return ResultadoRegistro.Fallo("La cantidad asignada a un grupo no respeta los decimales permitidos de su unidad.");
                }
            }

            var existenciasVistas = new HashSet<int>();
            foreach (ItemDetalleSalida item in comando.Detalles)
            {
                if (item.IdExistencia <= 0 || !existenciasVistas.Add(item.IdExistencia))
                {
                    return ResultadoRegistro.Fallo("Cada combinación producto, unidad y ubicación solo puede aparecer una vez en la salida.");
                }

                if (item.CantidadEntregada <= 0m)
                {
                    return ResultadoRegistro.Fallo("Todas las cantidades entregadas deben ser mayores a cero.");
                }

                if (!UnidadMedida.EsPrecisionValida(item.CantidadEntregada, item.DecimalesPermitidos))
                {
                    return ResultadoRegistro.Fallo($"La cantidad del producto '{item.DescripcionProducto}' no respeta los decimales permitidos de su unidad.");
                }

                decimal asignadoExistencia = 0m;
                foreach (AsignacionGrupoSalida asignacion in comando.Asignaciones)
                {
                    if (asignacion.IdExistencia == item.IdExistencia)
                    {
                        asignadoExistencia += asignacion.CantidadAsignada;
                    }
                }

                if (asignadoExistencia != item.CantidadEntregada)
                {
                    return ResultadoRegistro.Fallo(
                        $"La suma de grupos asignados no coincide con la cantidad entregada para '{item.DescripcionProducto}'. Genere la propuesta nuevamente.");
                }
            }

            return _repositorioInventario.ConfirmarSalidaAtomica(sesion.IdUsuario, comando);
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
