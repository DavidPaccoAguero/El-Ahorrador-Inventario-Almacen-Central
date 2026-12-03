namespace ElAhorrador.Presentacion.Controles
{
    partial class UcAdministracion
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabsAdministracion = new TabControl();
            tabAjustesPerdidas = new TabPage();
            vistaAjustesPerdidas = new VistaRevision();
            tabVencimientos = new TabPage();
            vistaVencimientos = new VistaRevision();
            tabHistorial = new TabPage();
            vistaHistorial = new VistaHistorial();
            tabUsuarios = new TabPage();
            vistaCuentas = new VistaCuentas();
            tabsAdministracion.SuspendLayout();
            tabAjustesPerdidas.SuspendLayout();
            tabVencimientos.SuspendLayout();
            tabHistorial.SuspendLayout();
            tabUsuarios.SuspendLayout();
            SuspendLayout();
            //
            // tabsAdministracion
            //
            tabsAdministracion.Controls.Add(tabAjustesPerdidas);
            tabsAdministracion.Controls.Add(tabVencimientos);
            tabsAdministracion.Controls.Add(tabHistorial);
            tabsAdministracion.Controls.Add(tabUsuarios);
            tabsAdministracion.Dock = DockStyle.Fill;
            tabsAdministracion.Location = new Point(0, 0);
            tabsAdministracion.Name = "tabsAdministracion";
            tabsAdministracion.SelectedIndex = 0;
            tabsAdministracion.Size = new Size(884, 579);
            tabsAdministracion.TabIndex = 0;
            //
            // tabAjustesPerdidas
            //
            tabAjustesPerdidas.BackColor = Color.White;
            tabAjustesPerdidas.Controls.Add(vistaAjustesPerdidas);
            tabAjustesPerdidas.Location = new Point(4, 24);
            tabAjustesPerdidas.Name = "tabAjustesPerdidas";
            tabAjustesPerdidas.Padding = new Padding(8);
            tabAjustesPerdidas.Size = new Size(876, 551);
            tabAjustesPerdidas.TabIndex = 0;
            tabAjustesPerdidas.Text = "Ajustes y pérdidas";
            //
            // vistaAjustesPerdidas
            //
            vistaAjustesPerdidas.Dock = DockStyle.Fill;
            vistaAjustesPerdidas.Location = new Point(8, 8);
            vistaAjustesPerdidas.Name = "vistaAjustesPerdidas";
            vistaAjustesPerdidas.Size = new Size(860, 535);
            vistaAjustesPerdidas.TabIndex = 0;
            //
            // tabVencimientos
            //
            tabVencimientos.BackColor = Color.White;
            tabVencimientos.Controls.Add(vistaVencimientos);
            tabVencimientos.Location = new Point(4, 24);
            tabVencimientos.Name = "tabVencimientos";
            tabVencimientos.Padding = new Padding(8);
            tabVencimientos.Size = new Size(876, 551);
            tabVencimientos.TabIndex = 1;
            tabVencimientos.Text = "Verificar vencimiento";
            //
            // vistaVencimientos
            //
            vistaVencimientos.Dock = DockStyle.Fill;
            vistaVencimientos.Location = new Point(8, 8);
            vistaVencimientos.Name = "vistaVencimientos";
            vistaVencimientos.Size = new Size(860, 535);
            vistaVencimientos.SoloVencimientos = true;
            vistaVencimientos.TabIndex = 0;
            //
            // tabHistorial
            //
            tabHistorial.BackColor = Color.White;
            tabHistorial.Controls.Add(vistaHistorial);
            tabHistorial.Location = new Point(4, 24);
            tabHistorial.Name = "tabHistorial";
            tabHistorial.Padding = new Padding(8);
            tabHistorial.Size = new Size(876, 551);
            tabHistorial.TabIndex = 2;
            tabHistorial.Text = "Historial";
            //
            // vistaHistorial
            //
            vistaHistorial.Dock = DockStyle.Fill;
            vistaHistorial.Location = new Point(8, 8);
            vistaHistorial.Name = "vistaHistorial";
            vistaHistorial.Size = new Size(860, 535);
            vistaHistorial.TabIndex = 0;
            //
            // tabUsuarios
            //
            tabUsuarios.BackColor = Color.White;
            tabUsuarios.Controls.Add(vistaCuentas);
            tabUsuarios.Location = new Point(4, 24);
            tabUsuarios.Name = "tabUsuarios";
            tabUsuarios.Padding = new Padding(8);
            tabUsuarios.Size = new Size(876, 551);
            tabUsuarios.TabIndex = 3;
            tabUsuarios.Text = "Usuarios";
            //
            // vistaCuentas
            //
            vistaCuentas.Dock = DockStyle.Fill;
            vistaCuentas.Location = new Point(8, 8);
            vistaCuentas.Name = "vistaCuentas";
            vistaCuentas.Size = new Size(860, 535);
            vistaCuentas.TabIndex = 0;
            //
            // UcAdministracion
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabsAdministracion);
            Name = "UcAdministracion";
            Size = new Size(884, 579);
            tabsAdministracion.ResumeLayout(false);
            tabAjustesPerdidas.ResumeLayout(false);
            tabVencimientos.ResumeLayout(false);
            tabHistorial.ResumeLayout(false);
            tabUsuarios.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabsAdministracion;
        private TabPage tabAjustesPerdidas;
        private VistaRevision vistaAjustesPerdidas;
        private TabPage tabVencimientos;
        private VistaRevision vistaVencimientos;
        private TabPage tabHistorial;
        private VistaHistorial vistaHistorial;
        private TabPage tabUsuarios;
        private VistaCuentas vistaCuentas;
    }
}
