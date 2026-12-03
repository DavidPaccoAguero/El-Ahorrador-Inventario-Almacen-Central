namespace ElAhorrador.Presentacion.Controles
{
    partial class VistaRevision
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
            pnlAcciones = new FlowLayoutPanel();
            btnActualizar = new Button();
            btnAutorizar = new Button();
            btnRechazar = new Button();
            btnVerificarFecha = new Button();
            pnlAcciones.SuspendLayout();
            SuspendLayout();
            //
            // pnlAcciones
            //
            pnlAcciones.AutoSize = true;
            pnlAcciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlAcciones.BackColor = Color.FromArgb(240, 246, 242);
            pnlAcciones.Controls.Add(btnActualizar);
            pnlAcciones.Controls.Add(btnAutorizar);
            pnlAcciones.Controls.Add(btnRechazar);
            pnlAcciones.Controls.Add(btnVerificarFecha);
            pnlAcciones.Dock = DockStyle.Top;
            pnlAcciones.Location = new Point(0, 0);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Padding = new Padding(6);
            pnlAcciones.Size = new Size(860, 47);
            pnlAcciones.TabIndex = 0;
            //
            // btnActualizar
            //
            btnActualizar.AutoSize = true;
            btnActualizar.Location = new Point(9, 9);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Padding = new Padding(6, 1, 6, 1);
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 0;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            //
            // btnAutorizar
            //
            btnAutorizar.AutoSize = true;
            btnAutorizar.Location = new Point(109, 9);
            btnAutorizar.Name = "btnAutorizar";
            btnAutorizar.Padding = new Padding(6, 1, 6, 1);
            btnAutorizar.Size = new Size(89, 29);
            btnAutorizar.TabIndex = 1;
            btnAutorizar.Text = "Autorizar";
            btnAutorizar.UseVisualStyleBackColor = true;
            btnAutorizar.Click += btnAutorizar_Click;
            //
            // btnRechazar
            //
            btnRechazar.AutoSize = true;
            btnRechazar.Location = new Point(204, 9);
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Padding = new Padding(6, 1, 6, 1);
            btnRechazar.Size = new Size(87, 29);
            btnRechazar.TabIndex = 2;
            btnRechazar.Text = "Rechazar";
            btnRechazar.UseVisualStyleBackColor = true;
            btnRechazar.Click += btnRechazar_Click;
            //
            // btnVerificarFecha
            //
            btnVerificarFecha.AutoSize = true;
            btnVerificarFecha.Location = new Point(297, 9);
            btnVerificarFecha.Name = "btnVerificarFecha";
            btnVerificarFecha.Padding = new Padding(6, 1, 6, 1);
            btnVerificarFecha.Size = new Size(116, 29);
            btnVerificarFecha.TabIndex = 3;
            btnVerificarFecha.Text = "Verificar fecha";
            btnVerificarFecha.UseVisualStyleBackColor = true;
            btnVerificarFecha.Visible = false;
            btnVerificarFecha.Click += btnVerificarFecha_Click;
            //
            // VistaRevision
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(pnlAcciones);
            Name = "VistaRevision";
            Load += VistaRevision_Load;
            pnlAcciones.ResumeLayout(false);
            pnlAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlAcciones;
        private Button btnActualizar;
        private Button btnAutorizar;
        private Button btnRechazar;
        private Button btnVerificarFecha;
    }
}
