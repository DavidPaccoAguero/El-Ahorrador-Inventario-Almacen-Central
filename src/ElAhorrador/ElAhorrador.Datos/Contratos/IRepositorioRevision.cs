using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Intercambio;

namespace ElAhorrador.Datos.Contratos
{
    public interface IRepositorioRevision
    {
        int SiguienteNumeroConfirmacion(int idUsuario);
        ResultadoRegistro RegistrarAjusteAtomico(int idUsuario, ComandoAjuste comando);
        ResultadoRegistro RegistrarPerdidaAtomico(int idUsuario, ComandoPerdida comando);
    }
}
