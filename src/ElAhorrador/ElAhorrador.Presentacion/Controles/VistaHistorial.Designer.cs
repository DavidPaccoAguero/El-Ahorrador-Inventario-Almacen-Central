namespace ElAhorrador.Presentacion.Controles
{
    partial class VistaHistorial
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
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            cboTipo = new ComboBox();
            txtProducto = new TextBox();
            txtAutor = new TextBox();
            txtLocal = new TextBox();
            btnConsultar = new Button();
            btnDetalle = new Button();
            pnlAcciones.SuspendLayout();
            SuspendLayout();
            //
            // pnlAcciones
            //
            pnlAcciones.AutoSize = true;
            pnlAcciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlAcciones.BackColor = Color.FromArgb(240, 246, 242);
            pnlAcciones.Controls.Add(lblDesde);
            pnlAcciones.Controls.Add(dtpDesde);
            pnlAcciones.Controls.Add(lblHasta);
            pnlAcciones.Controls.Add(dtpHasta);
            pnlAcciones.Controls.Add(cboTipo);
            pnlAcciones.Controls.Add(txtProducto);
            pnlAcciones.Controls.Add(txtAutor);
            pnlAcciones.Controls.Add(txtLocal);
            pnlAcciones.Controls.Add(btnConsultar);
            pnlAcciones.Controls.Add(btnDetalle);
            pnlAcciones.Dock = DockStyle.Top;
            pnlAcciones.Location = new Point(0, 0);
            pnlAcciones.Name = "pnlAcciones";
            pnlAcciones.Padding = new Padding(6);
            pnlAcciones.Size = new Size(860, 82);
            pnlAcciones.TabIndex = 0;
            //
            // lblDesde
            //
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(9, 6);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(44, 19);
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Desde";
            //
            // dtpDesde
            //
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(59, 9);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(112, 25);
            dtpDesde.TabIndex = 1;
            //
            // lblHasta
            //
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(177, 6);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(41, 19);
            lblHasta.TabIndex = 2;
            lblHasta.Text = "Hasta";
            //
            // dtpHasta
            //
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(224, 9);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(112, 25);
            dtpHasta.TabIndex = 3;
            //
            // cboTipo
            //
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Todos", "ENTRADA", "INCIDENCIA", "SALIDA", "AJUSTE", "PERDIDA", "DECISION", "VERIFICACION_VENCIMIENTO" });
            cboTipo.Location = new Point(342, 9);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(194, 25);
            cboTipo.TabIndex = 4;
            //
            // txtProducto
            //
            txtProducto.Location = new Point(542, 9);
            txtProducto.MaxLength = 120;
            txtProducto.Name = "txtProducto";
            txtProducto.PlaceholderText = "Producto o código";
            txtProducto.Size = new Size(148, 25);
            txtProducto.TabIndex = 5;
            //
            // txtAutor
            //
            txtAutor.Location = new Point(696, 9);
            txtAutor.MaxLength = 120;
            txtAutor.Name = "txtAutor";
            txtAutor.PlaceholderText = "Autor";
            txtAutor.Size = new Size(120, 25);
            txtAutor.TabIndex = 6;
            //
            // txtLocal
            //
            txtLocal.Location = new Point(9, 40);
            txtLocal.MaxLength = 60;
            txtLocal.Name = "txtLocal";
            txtLocal.PlaceholderText = "Local de destino";
            txtLocal.Size = new Size(142, 25);
            txtLocal.TabIndex = 7;
            //
            // btnConsultar
            //
            btnConsultar.AutoSize = true;
            btnConsultar.Location = new Point(157, 40);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Padding = new Padding(6, 1, 6, 1);
            btnConsultar.Size = new Size(91, 29);
            btnConsultar.TabIndex = 8;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            //
            // btnDetalle
            //
            btnDetalle.AutoSize = true;
            btnDetalle.Location = new Point(254, 40);
            btnDetalle.Name = "btnDetalle";
            btnDetalle.Padding = new Padding(6, 1, 6, 1);
            btnDetalle.Size = new Size(96, 29);
            btnDetalle.TabIndex = 9;
            btnDetalle.Text = "Ver detalle";
            btnDetalle.UseVisualStyleBackColor = true;
            btnDetalle.Click += btnDetalle_Click;
            //
            // VistaHistorial
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(pnlAcciones);
            Name = "VistaHistorial";
            Load += VistaHistorial_Load;
            pnlAcciones.ResumeLayout(false);
            pnlAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlAcciones;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private ComboBox cboTipo;
        private TextBox txtProducto;
        private TextBox txtAutor;
        private TextBox txtLocal;
        private Button btnConsultar;
        private Button btnDetalle;
    }
}
