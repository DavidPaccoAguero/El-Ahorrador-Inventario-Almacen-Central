namespace ElAhorrador.Presentacion.Controles
{
    partial class UcCatalogos
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelEncabezado = new Panel();
            btnTabUnidades = new Button();
            btnTabZonasUbicaciones = new Button();
            btnTabCategorias = new Button();
            btnTabProductos = new Button();
            lblTituloCatalogo = new Label();
            panelSubContenido = new Panel();
            panelEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(245, 243, 238);
            panelEncabezado.Controls.Add(btnTabUnidades);
            panelEncabezado.Controls.Add(btnTabZonasUbicaciones);
            panelEncabezado.Controls.Add(btnTabCategorias);
            panelEncabezado.Controls.Add(btnTabProductos);
            panelEncabezado.Controls.Add(lblTituloCatalogo);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(884, 92);
            panelEncabezado.TabIndex = 0;
            // 
            // btnTabUnidades
            // 
            btnTabUnidades.BackColor = Color.White;
            btnTabUnidades.Cursor = Cursors.Hand;
            btnTabUnidades.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 218);
            btnTabUnidades.FlatStyle = FlatStyle.Flat;
            btnTabUnidades.Font = new Font("Segoe UI", 9.5F);
            btnTabUnidades.ForeColor = Color.FromArgb(60, 75, 68);
            btnTabUnidades.Location = new Point(598, 50);
            btnTabUnidades.Name = "btnTabUnidades";
            btnTabUnidades.Padding = new Padding(10, 0, 0, 0);
            btnTabUnidades.Size = new Size(180, 34);
            btnTabUnidades.TabIndex = 4;
            btnTabUnidades.Text = "Unidades de stock";
            btnTabUnidades.TextAlign = ContentAlignment.MiddleLeft;
            btnTabUnidades.UseVisualStyleBackColor = false;
            btnTabUnidades.Click += btnTabUnidades_Click;
            // 
            // btnTabZonasUbicaciones
            // 
            btnTabZonasUbicaciones.BackColor = Color.White;
            btnTabZonasUbicaciones.Cursor = Cursors.Hand;
            btnTabZonasUbicaciones.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 218);
            btnTabZonasUbicaciones.FlatStyle = FlatStyle.Flat;
            btnTabZonasUbicaciones.Font = new Font("Segoe UI", 9.5F);
            btnTabZonasUbicaciones.ForeColor = Color.FromArgb(60, 75, 68);
            btnTabZonasUbicaciones.Location = new Point(386, 50);
            btnTabZonasUbicaciones.Name = "btnTabZonasUbicaciones";
            btnTabZonasUbicaciones.Padding = new Padding(10, 0, 0, 0);
            btnTabZonasUbicaciones.Size = new Size(200, 34);
            btnTabZonasUbicaciones.TabIndex = 3;
            btnTabZonasUbicaciones.Text = "Zonas y ubicaciones";
            btnTabZonasUbicaciones.TextAlign = ContentAlignment.MiddleLeft;
            btnTabZonasUbicaciones.UseVisualStyleBackColor = false;
            btnTabZonasUbicaciones.Click += btnTabZonasUbicaciones_Click;
            // 
            // btnTabCategorias
            // 
            btnTabCategorias.BackColor = Color.White;
            btnTabCategorias.Cursor = Cursors.Hand;
            btnTabCategorias.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 218);
            btnTabCategorias.FlatStyle = FlatStyle.Flat;
            btnTabCategorias.Font = new Font("Segoe UI", 9.5F);
            btnTabCategorias.ForeColor = Color.FromArgb(60, 75, 68);
            btnTabCategorias.Location = new Point(198, 50);
            btnTabCategorias.Name = "btnTabCategorias";
            btnTabCategorias.Padding = new Padding(10, 0, 0, 0);
            btnTabCategorias.Size = new Size(176, 34);
            btnTabCategorias.TabIndex = 2;
            btnTabCategorias.Text = "Categorías";
            btnTabCategorias.TextAlign = ContentAlignment.MiddleLeft;
            btnTabCategorias.UseVisualStyleBackColor = false;
            btnTabCategorias.Click += btnTabCategorias_Click;
            // 
            // btnTabProductos
            // 
            btnTabProductos.BackColor = Color.FromArgb(232, 240, 235);
            btnTabProductos.Cursor = Cursors.Hand;
            btnTabProductos.FlatAppearance.BorderColor = Color.FromArgb(196, 214, 204);
            btnTabProductos.FlatStyle = FlatStyle.Flat;
            btnTabProductos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTabProductos.ForeColor = Color.FromArgb(24, 77, 59);
            btnTabProductos.Location = new Point(10, 50);
            btnTabProductos.Name = "btnTabProductos";
            btnTabProductos.Padding = new Padding(10, 0, 0, 0);
            btnTabProductos.Size = new Size(176, 34);
            btnTabProductos.TabIndex = 1;
            btnTabProductos.Text = "Productos";
            btnTabProductos.TextAlign = ContentAlignment.MiddleLeft;
            btnTabProductos.UseVisualStyleBackColor = false;
            btnTabProductos.Click += btnTabProductos_Click;
            // 
            // lblTituloCatalogo
            // 
            lblTituloCatalogo.AutoSize = true;
            lblTituloCatalogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTituloCatalogo.ForeColor = Color.FromArgb(30, 45, 38);
            lblTituloCatalogo.Location = new Point(10, 6);
            lblTituloCatalogo.Name = "lblTituloCatalogo";
            lblTituloCatalogo.Size = new Size(279, 37);
            lblTituloCatalogo.TabIndex = 0;
            lblTituloCatalogo.Text = "Gestionar productos";
            // 
            // panelSubContenido
            // 
            panelSubContenido.BackColor = Color.FromArgb(245, 243, 238);
            panelSubContenido.Dock = DockStyle.Fill;
            panelSubContenido.Location = new Point(0, 92);
            panelSubContenido.Name = "panelSubContenido";
            panelSubContenido.Size = new Size(884, 487);
            panelSubContenido.TabIndex = 1;
            // 
            // UcCatalogos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(panelSubContenido);
            Controls.Add(panelEncabezado);
            Name = "UcCatalogos";
            Size = new Size(884, 579);
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblTituloCatalogo;
        private Button btnTabProductos;
        private Button btnTabCategorias;
        private Button btnTabZonasUbicaciones;
        private Button btnTabUnidades;
        private Panel panelSubContenido;
    }
}
