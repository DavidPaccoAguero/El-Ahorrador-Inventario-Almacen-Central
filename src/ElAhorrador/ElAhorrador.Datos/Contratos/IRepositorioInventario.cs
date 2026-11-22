using System;
using System.Collections.Generic;
using System.Text;
using ElAhorrador.Entidades.Dominio;
using ElAhorrador.Entidades.Intercambio;

namespace ElAhorrador.Datos.Contratos
{
    public interface IRepositorioInventario
    {
        int SiguienteNumeroConfirmacionEntrada(int idUsuario);
        ResultadoRegistro RegistrarEntradaAtomica(int idUsuario, ComandoEntrada comando);
        List<FilaStock> ConsultarExistencias(FiltroStock filtro);
        List<FilaGrupoStock> ConsultarGrupos(int idExistencia, DateOnly fechaCorte, bool soloConSaldo = false);
        int SiguienteNumeroConfirmacionSalida(int idUsuario);
        List<GrupoExistencia> LeerGruposElegiblesSalida(int idExistencia, DateOnly fechaCorte);
        ResultadoRegistro ConfirmarSalidaAtomica(int idUsuario, ComandoSalida comando);
    }
}
