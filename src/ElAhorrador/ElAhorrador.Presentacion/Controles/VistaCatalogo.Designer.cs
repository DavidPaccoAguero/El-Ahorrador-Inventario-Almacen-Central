namespace ElAhorrador.Presentacion.Controles
{
    partial class VistaCatalogo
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
            panelAcciones = new FlowLayoutPanel();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnActualizar = new Button();
            panelAcciones.SuspendLayout();
            SuspendLayout();
            //
            // panelAcciones
            //
            panelAcciones.AutoSize = true;
            panelAcciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelAcciones.Controls.Add(btnNuevo);
            panelAcciones.Controls.Add(btnEditar);
            panelAcciones.Controls.Add(btnActualizar);
            panelAcciones.Dock = DockStyle.Top;
            panelAcciones.Location = new Point(0, 0);
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Padding = new Padding(6);
            panelAcciones.Size = new Size(860, 49);
            panelAcciones.TabIndex = 0;
            //
            // btnNuevo
            //
            btnNuevo.AutoSize = true;
            btnNuevo.Location = new Point(9, 9);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Padding = new Padding(6, 1, 6, 1);
            btnNuevo.Size = new Size(104, 31);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo registro";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            //
            // btnEditar
            //
            btnEditar.AutoSize = true;
            btnEditar.Location = new Point(119, 9);
            btnEditar.Name = "btnEditar";
            btnEditar.Padding = new Padding(6, 1, 6, 1);
            btnEditar.Size = new Size(104, 31);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Editar registro";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            //
            // btnActualizar
            //
            btnActualizar.AutoSize = true;
            btnActualizar.Location = new Point(229, 9);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Padding = new Padding(6, 1, 6, 1);
            btnActualizar.Size = new Size(89, 31);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            //
            // VistaCatalogo
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelAcciones);
            Name = "VistaCatalogo";
            Size = new Size(860, 443);
            Load += VistaCatalogo_Load;
            panelAcciones.ResumeLayout(false);
            panelAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel panelAcciones;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnActualizar;
    }
}
