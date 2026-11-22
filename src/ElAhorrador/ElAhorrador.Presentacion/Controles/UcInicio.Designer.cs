namespace ElAhorrador.Presentacion.Controles
{
    partial class UcInicio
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
            lblInicioTitulo = new Label();
            lblInicioSub = new Label();
            btnIrEntradas = new Button();
            btnIrStock = new Button();
            btnIrSalidas = new Button();
            btnIrAjustes = new Button();
            btnIrPerdidas = new Button();
            btnIrProductos = new Button();
            lblEstadoAlmacen = new Label();
            SuspendLayout();
            // 
            // lblInicioTitulo
            // 
            lblInicioTitulo.AutoSize = true;
            lblInicioTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblInicioTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblInicioTitulo.Location = new Point(10, 15);
            lblInicioTitulo.Name = "lblInicioTitulo";
            lblInicioTitulo.Size = new Size(88, 37);
            lblInicioTitulo.TabIndex = 0;
            lblInicioTitulo.Text = "Inicio";
            // 
            // lblInicioSub
            // 
            lblInicioSub.AutoSize = true;
            lblInicioSub.Font = new Font("Segoe UI", 11F);
            lblInicioSub.ForeColor = Color.FromArgb(90, 105, 95);
            lblInicioSub.Location = new Point(10, 58);
            lblInicioSub.Name = "lblInicioSub";
            lblInicioSub.Size = new Size(179, 20);
            lblInicioSub.TabIndex = 1;
            lblInicioSub.Text = "Selecciona una operación";
            // 
            // btnIrEntradas
            // 
            btnIrEntradas.BackColor = Color.FromArgb(35, 107, 78);
            btnIrEntradas.Cursor = Cursors.Hand;
            btnIrEntradas.FlatAppearance.BorderSize = 0;
            btnIrEntradas.FlatStyle = FlatStyle.Flat;
            btnIrEntradas.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnIrEntradas.ForeColor = Color.White;
            btnIrEntradas.Location = new Point(10, 105);
            btnIrEntradas.Name = "btnIrEntradas";
            btnIrEntradas.Size = new Size(240, 48);
            btnIrEntradas.TabIndex = 2;
            btnIrEntradas.Text = "Registrar entrada";
            btnIrEntradas.UseVisualStyleBackColor = false;
            btnIrEntradas.Click += btnIrEntradas_Click;
            // 
            // btnIrStock
            // 
            btnIrStock.BackColor = Color.FromArgb(35, 107, 78);
            btnIrStock.Cursor = Cursors.Hand;
            btnIrStock.FlatAppearance.BorderSize = 0;
            btnIrStock.FlatStyle = FlatStyle.Flat;
            btnIrStock.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnIrStock.ForeColor = Color.White;
            btnIrStock.Location = new Point(270, 105);
            btnIrStock.Name = "btnIrStock";
            btnIrStock.Size = new Size(240, 48);
            btnIrStock.TabIndex = 3;
            btnIrStock.Text = "Consultar stock";
            btnIrStock.UseVisualStyleBackColor = false;
            btnIrStock.Click += btnIrStock_Click;
            // 
            // btnIrSalidas
            // 
            btnIrSalidas.BackColor = Color.FromArgb(35, 107, 78);
            btnIrSalidas.Cursor = Cursors.Hand;
            btnIrSalidas.FlatAppearance.BorderSize = 0;
            btnIrSalidas.FlatStyle = FlatStyle.Flat;
            btnIrSalidas.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnIrSalidas.ForeColor = Color.White;
            btnIrSalidas.Location = new Point(530, 105);
            btnIrSalidas.Name = "btnIrSalidas";
            btnIrSalidas.Size = new Size(240, 48);
            btnIrSalidas.TabIndex = 4;
            btnIrSalidas.Text = "Registrar salida";
            btnIrSalidas.UseVisualStyleBackColor = false;
            btnIrSalidas.Click += btnIrSalidas_Click;
            // 
            // btnIrAjustes
            // 
            btnIrAjustes.BackColor = Color.FromArgb(35, 107, 78);
            btnIrAjustes.Cursor = Cursors.Hand;
            btnIrAjustes.FlatAppearance.BorderSize = 0;
            btnIrAjustes.FlatStyle = FlatStyle.Flat;
            btnIrAjustes.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnIrAjustes.ForeColor = Color.White;
            btnIrAjustes.Location = new Point(10, 170);
            btnIrAjustes.Name = "btnIrAjustes";
            btnIrAjustes.Size = new Size(240, 48);
            btnIrAjustes.TabIndex = 5;
            btnIrAjustes.Text = "Registrar ajuste";
            btnIrAjustes.UseVisualStyleBackColor = false;
            btnIrAjustes.Click += btnIrAjustes_Click;
            // 
            // btnIrPerdidas
            // 
            btnIrPerdidas.BackColor = Color.FromArgb(35, 107, 78);
            btnIrPerdidas.Cursor = Cursors.Hand;
            btnIrPerdidas.FlatAppearance.BorderSize = 0;
            btnIrPerdidas.FlatStyle = FlatStyle.Flat;
            btnIrPerdidas.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnIrPerdidas.ForeColor = Color.White;
            btnIrPerdidas.Location = new Point(270, 170);
            btnIrPerdidas.Name = "btnIrPerdidas";
            btnIrPerdidas.Size = new Size(240, 48);
            btnIrPerdidas.TabIndex = 6;
            btnIrPerdidas.Text = "Registrar pérdida";
            btnIrPerdidas.UseVisualStyleBackColor = false;
            btnIrPerdidas.Click += btnIrPerdidas_Click;
            // 
            // btnIrProductos
            // 
            btnIrProductos.BackColor = Color.FromArgb(35, 107, 78);
            btnIrProductos.Cursor = Cursors.Hand;
            btnIrProductos.FlatAppearance.BorderSize = 0;
            btnIrProductos.FlatStyle = FlatStyle.Flat;
            btnIrProductos.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnIrProductos.ForeColor = Color.White;
            btnIrProductos.Location = new Point(530, 170);
            btnIrProductos.Name = "btnIrProductos";
            btnIrProductos.Size = new Size(240, 48);
            btnIrProductos.TabIndex = 7;
            btnIrProductos.Text = "Gestionar productos";
            btnIrProductos.UseVisualStyleBackColor = false;
            btnIrProductos.Click += btnIrProductos_Click;
            // 
            // lblEstadoAlmacen
            // 
            lblEstadoAlmacen.AutoSize = true;
            lblEstadoAlmacen.Font = new Font("Segoe UI", 9.5F);
            lblEstadoAlmacen.ForeColor = Color.FromArgb(90, 105, 95);
            lblEstadoAlmacen.Location = new Point(10, 245);
            lblEstadoAlmacen.Name = "lblEstadoAlmacen";
            lblEstadoAlmacen.Size = new Size(122, 17);
            lblEstadoAlmacen.TabIndex = 8;
            lblEstadoAlmacen.Text = "Estado del almacén";
            // 
            // UcInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(lblEstadoAlmacen);
            Controls.Add(btnIrProductos);
            Controls.Add(btnIrPerdidas);
            Controls.Add(btnIrAjustes);
            Controls.Add(btnIrSalidas);
            Controls.Add(btnIrStock);
            Controls.Add(btnIrEntradas);
            Controls.Add(lblInicioSub);
            Controls.Add(lblInicioTitulo);
            Name = "UcInicio";
            Size = new Size(884, 579);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInicioTitulo;
        private Label lblInicioSub;
        private Button btnIrEntradas;
        private Button btnIrStock;
        private Button btnIrSalidas;
        private Button btnIrAjustes;
        private Button btnIrPerdidas;
        private Button btnIrProductos;
        private Label lblEstadoAlmacen;
    }
}
