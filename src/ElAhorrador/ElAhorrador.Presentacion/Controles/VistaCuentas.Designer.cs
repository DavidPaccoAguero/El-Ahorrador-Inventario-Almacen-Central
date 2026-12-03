namespace ElAhorrador.Presentacion.Controles
{
    partial class VistaCuentas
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
            btnNuevaCuenta = new Button();
            btnEditarCuenta = new Button();
            btnActualizar = new Button();
            pnlAcciones.SuspendLayout();
            SuspendLayout();
            //
            // pnlAcciones
            //
            pnlAcciones.AutoSize = true;
            pnlAcciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlAcciones.BackColor = Color.FromArgb(240, 246, 242);
            pnlAcciones.Controls.Add(btnNuevaCuenta);
            pnlAcciones.Controls.Add(btnEditarCuenta);
            pnlAcciones.Controls.Add(btnActualizar);
            pnlAcciones.Dock = DockStyle.Top;
            pnlAcciones.Location = new Point(0, 0);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Padding = new Padding(6);
            pnlAcciones.Size = new Size(860, 47);
            pnlAcciones.TabIndex = 0;
            //
            // btnNuevaCuenta
            //
            btnNuevaCuenta.AutoSize = true;
            btnNuevaCuenta.Location = new Point(9, 9);
            btnNuevaCuenta.Name = "btnNuevaCuenta";
            btnNuevaCuenta.Padding = new Padding(6, 1, 6, 1);
            btnNuevaCuenta.Size = new Size(115, 29);
            btnNuevaCuenta.TabIndex = 0;
            btnNuevaCuenta.Text = "Nueva cuenta";
            btnNuevaCuenta.UseVisualStyleBackColor = true;
            btnNuevaCuenta.Click += btnNuevaCuenta_Click;
            //
            // btnEditarCuenta
            //
            btnEditarCuenta.AutoSize = true;
            btnEditarCuenta.Location = new Point(130, 9);
            btnEditarCuenta.Name = "btnEditarCuenta";
            btnEditarCuenta.Padding = new Padding(6, 1, 6, 1);
            btnEditarCuenta.Size = new Size(114, 29);
            btnEditarCuenta.TabIndex = 1;
            btnEditarCuenta.Text = "Editar cuenta";
            btnEditarCuenta.UseVisualStyleBackColor = true;
            btnEditarCuenta.Click += btnEditarCuenta_Click;
            //
            // btnActualizar
            //
            btnActualizar.AutoSize = true;
            btnActualizar.Location = new Point(250, 9);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Padding = new Padding(6, 1, 6, 1);
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            //
            // VistaCuentas
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(pnlAcciones);
            Name = "VistaCuentas";
            Load += VistaCuentas_Load;
            pnlAcciones.ResumeLayout(false);
            pnlAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlAcciones;
        private Button btnNuevaCuenta;
        private Button btnEditarCuenta;
        private Button btnActualizar;
    }
}
