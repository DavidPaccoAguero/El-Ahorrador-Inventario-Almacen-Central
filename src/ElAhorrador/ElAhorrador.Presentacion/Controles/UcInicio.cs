using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ElAhorrador.Entidades.Intercambio;
using ElAhorrador.Negocio;
using ElAhorrador.Presentacion.Infraestructura;
using ElAhorrador.Seguridad;

namespace ElAhorrador.Presentacion.Controles
{
    public partial class UcInicio : UserControl, IVistaOperativa
    {
        private readonly Action<string>? _navegar;

        public bool TieneCambiosSinGuardar => false;

        public UcInicio()
        {
            InitializeComponent();
        }

        public UcInicio(IServiciosAplicacion servicios, Sesion sesion, Action<string> navegar) : this()
        {
            _navegar = navegar;

            btnIrProductos.Visible = sesion.EsJefe;

            ResultadoSaludSistema salud = UtilidadesUi.EjecutarLecturaSegura(
                nameof(UcInicio),
                () => servicios.Sistema.VerificarSalud(),
                new ResultadoSaludSistema
                {
                    Exito = false,
                    Mensaje = "No se pudo consultar el estado actual del almacén."
                },
                mostrarAviso: false);

            lblEstadoAlmacen.Text = salud.Exito
                ? $"Almacén Central  |  {salud.ProductosActivos} productos activos  ·  {salud.GruposConStock} grupos con stock  ·  {salud.UsuariosActivos} usuarios activos"
                : salud.Mensaje;
        }

        private void btnIrEntradas_Click(object? sender, EventArgs e) => _navegar?.Invoke("entradas");
        private void btnIrStock_Click(object? sender, EventArgs e) => _navegar?.Invoke("stock");
        private void btnIrSalidas_Click(object? sender, EventArgs e) => _navegar?.Invoke("salidas");
        private void btnIrAjustes_Click(object? sender, EventArgs e) => _navegar?.Invoke("ajustes");
        private void btnIrPerdidas_Click(object? sender, EventArgs e) => _navegar?.Invoke("perdidas");
        private void btnIrProductos_Click(object? sender, EventArgs e) => _navegar?.Invoke("productos");
    }
}
