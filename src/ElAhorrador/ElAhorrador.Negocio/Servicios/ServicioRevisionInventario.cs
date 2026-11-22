using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Datos.Contratos;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Negocio.Servicios
{
    public sealed class ServicioRevisionInventario
    {
        private readonly IRepositorioRevision _repositorioRevision;

        public ServicioRevisionInventario(IRepositorioRevision repositorioRevision)
        {
            _repositorioRevision = repositorioRevision;
        }

        public int ObtenerSiguienteConfirmacion(Sesion sesion)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                throw new InvalidOperationException("Se requiere una sesión activa para realizar esta operación.");
            }

            return _repositorioRevision.SiguienteNumeroConfirmacion(sesion.IdUsuario);
        }

        public ResultadoRegistro RegistrarAjuste(
            Sesion sesion,
            ComandoAjuste comando,
            byte decimalesPermitidos,
            bool productoControlaVencimiento)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                return ResultadoRegistro.Fallo("Se requiere una sesión activa para registrar ajustes.");
            }

            if (comando == null)
            {
                return ResultadoRegistro.Fallo("Ingrese los datos del ajuste de inventario.");
            }

            if (comando.NumeroConfirmacion <= 0)
            {
                return ResultadoRegistro.Fallo("El número de confirmación del ajuste no es válido.");
            }

            if (!string.IsNullOrWhiteSpace(comando.LoteNuevoGrupo) && comando.LoteNuevoGrupo.Trim().Length > 60)
            {
                return ResultadoRegistro.Fallo("El lote del nuevo grupo no puede superar los 60 caracteres.");
            }

            comando.ReferenciaOrigen = OperacionRevisable.NormalizarReferenciaOrigen(comando.ReferenciaOrigen);

            var ajusteDominio = new AjusteInventario
            {
                NumeroConfirmacion = comando.NumeroConfirmacion,
                ReferenciaOrigen = comando.ReferenciaOrigen,
                RenglonOrigen = comando.RenglonOrigen,
                IdExistencia = comando.IdExistencia,
                Direccion = comando.Direccion,
                IdGrupoAfectado = comando.IdGrupoAfectado,
                Cantidad = comando.Cantidad,
                Motivo = comando.Motivo,
                LoteNuevoGrupo = comando.LoteNuevoGrupo,
                VencimientoNuevoGrupo = comando.VencimientoNuevoGrupo,
                VencimientoPendiente = comando.VencimientoPendiente
            };

            var validacion = ajusteDominio.ValidarRegistro(
                decimalesPermitidos,
                productoControlaVencimiento,
                comando.FechaCorte);

            if (!validacion.EsValida)
            {
                return ResultadoRegistro.Fallo(validacion.MensajeError);
            }

            return _repositorioRevision.RegistrarAjusteAtomico(sesion.IdUsuario, comando);
        }

        public ResultadoRegistro RegistrarPerdida(
            Sesion sesion,
            ComandoPerdida comando,
            byte decimalesPermitidos)
        {
            if (sesion == null || !sesion.TienePermisoOperativo())
            {
                return ResultadoRegistro.Fallo("Se requiere una sesión activa para registrar pérdidas.");
            }

            if (comando == null)
            {
                return ResultadoRegistro.Fallo("Ingrese los datos de la pérdida.");
            }

            if (comando.NumeroConfirmacion <= 0)
            {
                return ResultadoRegistro.Fallo("El número de confirmación de la pérdida no es válido.");
            }

            comando.ReferenciaOrigen = OperacionRevisable.NormalizarReferenciaOrigen(comando.ReferenciaOrigen);

            var perdidaDominio = new Perdida
            {
                NumeroConfirmacion = comando.NumeroConfirmacion,
                ReferenciaOrigen = comando.ReferenciaOrigen,
                RenglonOrigen = comando.RenglonOrigen,
                IdExistencia = comando.IdExistencia,
                IdGrupoAfectado = comando.IdGrupoAfectado,
                Cantidad = comando.Cantidad,
                TipoPerdida = comando.TipoPerdida,
                Motivo = comando.Motivo
            };

            var validacion = perdidaDominio.ValidarRegistro(decimalesPermitidos);
            if (!validacion.EsValida)
            {
                return ResultadoRegistro.Fallo(validacion.MensajeError);
            }

            return _repositorioRevision.RegistrarPerdidaAtomico(sesion.IdUsuario, comando);
        }
    }
}
