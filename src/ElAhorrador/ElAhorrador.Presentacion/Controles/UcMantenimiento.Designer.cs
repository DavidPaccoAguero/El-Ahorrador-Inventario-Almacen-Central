namespace ElAhorrador.Presentacion.Controles
{
    partial class UcMantenimiento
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
            pestanas = new TabControl();
            paginaZonas = new TabPage();
            vistaZonas = new VistaCatalogo();
            paginaUbicaciones = new TabPage();
            vistaUbicaciones = new VistaCatalogo();
            paginaUnidades = new TabPage();
            vistaUnidades = new VistaCatalogo();
            paginaExistencias = new TabPage();
            vistaExistencias = new VistaCatalogo();
            pestanas.SuspendLayout();
            paginaZonas.SuspendLayout();
            paginaUbicaciones.SuspendLayout();
            paginaUnidades.SuspendLayout();
            paginaExistencias.SuspendLayout();
            SuspendLayout();
            //
            // pestanas
            //
            pestanas.Controls.Add(paginaZonas);
            pestanas.Controls.Add(paginaUbicaciones);
            pestanas.Controls.Add(paginaUnidades);
            pestanas.Controls.Add(paginaExistencias);
            pestanas.Dock = DockStyle.Fill;
            pestanas.Location = new Point(0, 0);
            pestanas.Name = "pestanas";
            pestanas.SelectedIndex = 0;
            pestanas.Size = new Size(884, 487);
            pestanas.TabIndex = 0;
            //
            // paginaZonas
            //
            paginaZonas.BackColor = Color.White;
            paginaZonas.Controls.Add(vistaZonas);
            paginaZonas.Location = new Point(4, 24);
            paginaZonas.Name = "paginaZonas";
            paginaZonas.Padding = new Padding(8);
            paginaZonas.Size = new Size(876, 459);
            paginaZonas.TabIndex = 0;
            paginaZonas.Text = "Zonas";
            //
            // vistaZonas
            //
            vistaZonas.Dock = DockStyle.Fill;
            vistaZonas.Location = new Point(8, 8);
            vistaZonas.Name = "vistaZonas";
            vistaZonas.Size = new Size(860, 443);
            vistaZonas.TabIndex = 0;
            //
            // paginaUbicaciones
            //
            paginaUbicaciones.BackColor = Color.White;
            paginaUbicaciones.Controls.Add(vistaUbicaciones);
            paginaUbicaciones.Location = new Point(4, 24);
            paginaUbicaciones.Name = "paginaUbicaciones";
            paginaUbicaciones.Padding = new Padding(8);
            paginaUbicaciones.Size = new Size(876, 459);
            paginaUbicaciones.TabIndex = 1;
            paginaUbicaciones.Text = "Ubicaciones";
            //
            // vistaUbicaciones
            //
            vistaUbicaciones.Dock = DockStyle.Fill;
            vistaUbicaciones.Location = new Point(8, 8);
            vistaUbicaciones.Name = "vistaUbicaciones";
            vistaUbicaciones.Size = new Size(860, 443);
            vistaUbicaciones.TabIndex = 0;
            //
            // paginaUnidades
            //
            paginaUnidades.BackColor = Color.White;
            paginaUnidades.Controls.Add(vistaUnidades);
            paginaUnidades.Location = new Point(4, 24);
            paginaUnidades.Name = "paginaUnidades";
            paginaUnidades.Padding = new Padding(8);
            paginaUnidades.Size = new Size(876, 459);
            paginaUnidades.TabIndex = 2;
            paginaUnidades.Text = "Unidades";
            //
            // vistaUnidades
            //
            vistaUnidades.Dock = DockStyle.Fill;
            vistaUnidades.Location = new Point(8, 8);
            vistaUnidades.Name = "vistaUnidades";
            vistaUnidades.Size = new Size(860, 443);
            vistaUnidades.TabIndex = 0;
            //
            // paginaExistencias
            //
            paginaExistencias.BackColor = Color.White;
            paginaExistencias.Controls.Add(vistaExistencias);
            paginaExistencias.Location = new Point(4, 24);
            paginaExistencias.Name = "paginaExistencias";
            paginaExistencias.Padding = new Padding(8);
            paginaExistencias.Size = new Size(876, 459);
            paginaExistencias.TabIndex = 3;
            paginaExistencias.Text = "Asociaciones de existencias";
            //
            // vistaExistencias
            //
            vistaExistencias.Dock = DockStyle.Fill;
            vistaExistencias.Location = new Point(8, 8);
            vistaExistencias.Name = "vistaExistencias";
            vistaExistencias.Size = new Size(860, 443);
            vistaExistencias.TabIndex = 0;
            //
            // UcMantenimiento
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pestanas);
            Name = "UcMantenimiento";
            Size = new Size(884, 487);
            pestanas.ResumeLayout(false);
            paginaZonas.ResumeLayout(false);
            paginaUbicaciones.ResumeLayout(false);
            paginaUnidades.ResumeLayout(false);
            paginaExistencias.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl pestanas;
        private TabPage paginaZonas;
        private VistaCatalogo vistaZonas;
        private TabPage paginaUbicaciones;
        private VistaCatalogo vistaUbicaciones;
        private TabPage paginaUnidades;
        private VistaCatalogo vistaUnidades;
        private TabPage paginaExistencias;
        private VistaCatalogo vistaExistencias;
    }
}
