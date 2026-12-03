namespace ElAhorrador.Presentacion.Controles
{
    partial class UcCategorias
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelVistaFormularioCat = new Panel();
            lblReglaJerarquiaCat = new Label();
            btnCancelarCat = new Button();
            btnGuardarCat = new Button();
            txtDescripcionCat = new TextBox();
            lblDescripcionCat = new Label();
            cboClasificacionCat = new ComboBox();
            lblClasificacionCat = new Label();
            cboCategoriaSuperiorCat = new ComboBox();
            lblCategoriaSuperiorCat = new Label();
            txtNombreCat = new TextBox();
            lblNombreCat = new Label();
            panelVistaListaCat = new Panel();
            btnCambiarEstadoCat = new Button();
            btnModificarCat = new Button();
            dgvCategorias = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colCategoriaSuperiorTexto = new DataGridViewTextBoxColumn();
            colNombreClasificacion = new DataGridViewTextBoxColumn();
            colDescripcion = new DataGridViewTextBoxColumn();
            colEstadoTexto = new DataGridViewTextBoxColumn();
            btnNuevaCategoria = new Button();
            txtBuscarCategoria = new TextBox();
            lblBuscarCat = new Label();
            panelVistaFormularioCat.SuspendLayout();
            panelVistaListaCat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            SuspendLayout();
            // 
            // panelVistaFormularioCat
            // 
            panelVistaFormularioCat.BackColor = Color.FromArgb(245, 243, 238);
            panelVistaFormularioCat.Controls.Add(lblReglaJerarquiaCat);
            panelVistaFormularioCat.Controls.Add(btnCancelarCat);
            panelVistaFormularioCat.Controls.Add(btnGuardarCat);
            panelVistaFormularioCat.Controls.Add(txtDescripcionCat);
            panelVistaFormularioCat.Controls.Add(lblDescripcionCat);
            panelVistaFormularioCat.Controls.Add(cboClasificacionCat);
            panelVistaFormularioCat.Controls.Add(lblClasificacionCat);
            panelVistaFormularioCat.Controls.Add(cboCategoriaSuperiorCat);
            panelVistaFormularioCat.Controls.Add(lblCategoriaSuperiorCat);
            panelVistaFormularioCat.Controls.Add(txtNombreCat);
            panelVistaFormularioCat.Controls.Add(lblNombreCat);
            panelVistaFormularioCat.Dock = DockStyle.Fill;
            panelVistaFormularioCat.Location = new Point(0, 0);
            panelVistaFormularioCat.Name = "panelVistaFormularioCat";
            panelVistaFormularioCat.Size = new Size(884, 487);
            panelVistaFormularioCat.TabIndex = 1;
            panelVistaFormularioCat.Visible = false;
            // 
            // lblReglaJerarquiaCat
            // 
            lblReglaJerarquiaCat.Font = new Font("Segoe UI", 9.5F);
            lblReglaJerarquiaCat.ForeColor = Color.FromArgb(35, 107, 78);
            lblReglaJerarquiaCat.Location = new Point(14, 198);
            lblReglaJerarquiaCat.Name = "lblReglaJerarquiaCat";
            lblReglaJerarquiaCat.Size = new Size(850, 44);
            lblReglaJerarquiaCat.TabIndex = 9;
            // 
            // btnCancelarCat
            // 
            btnCancelarCat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelarCat.BackColor = Color.White;
            btnCancelarCat.Cursor = Cursors.Hand;
            btnCancelarCat.FlatStyle = FlatStyle.Flat;
            btnCancelarCat.Font = new Font("Segoe UI", 10F);
            btnCancelarCat.ForeColor = Color.FromArgb(60, 75, 68);
            btnCancelarCat.Location = new Point(178, 434);
            btnCancelarCat.Name = "btnCancelarCat";
            btnCancelarCat.Size = new Size(140, 40);
            btnCancelarCat.TabIndex = 11;
            btnCancelarCat.Text = "Cancelar";
            btnCancelarCat.UseVisualStyleBackColor = false;
            btnCancelarCat.Click += btnCancelarCat_Click;
            // 
            // btnGuardarCat
            // 
            btnGuardarCat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGuardarCat.BackColor = Color.FromArgb(35, 107, 78);
            btnGuardarCat.Cursor = Cursors.Hand;
            btnGuardarCat.FlatAppearance.BorderSize = 0;
            btnGuardarCat.FlatStyle = FlatStyle.Flat;
            btnGuardarCat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardarCat.ForeColor = Color.White;
            btnGuardarCat.Location = new Point(14, 434);
            btnGuardarCat.Name = "btnGuardarCat";
            btnGuardarCat.Size = new Size(150, 40);
            btnGuardarCat.TabIndex = 10;
            btnGuardarCat.Text = "Guardar";
            btnGuardarCat.UseVisualStyleBackColor = false;
            btnGuardarCat.Click += btnGuardarCat_Click;
            // 
            // txtDescripcionCat
            // 
            txtDescripcionCat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcionCat.Font = new Font("Segoe UI", 10F);
            txtDescripcionCat.Location = new Point(14, 154);
            txtDescripcionCat.MaxLength = 250;
            txtDescripcionCat.Name = "txtDescripcionCat";
            txtDescripcionCat.Size = new Size(856, 25);
            txtDescripcionCat.TabIndex = 8;
            // 
            // lblDescripcionCat
            // 
            lblDescripcionCat.AutoSize = true;
            lblDescripcionCat.Font = new Font("Segoe UI", 9.5F);
            lblDescripcionCat.ForeColor = Color.FromArgb(80, 95, 85);
            lblDescripcionCat.Location = new Point(14, 134);
            lblDescripcionCat.Name = "lblDescripcionCat";
            lblDescripcionCat.Size = new Size(76, 17);
            lblDescripcionCat.TabIndex = 7;
            lblDescripcionCat.Text = "Descripción";
            // 
            // cboClasificacionCat
            // 
            cboClasificacionCat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboClasificacionCat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboClasificacionCat.Font = new Font("Segoe UI", 10F);
            cboClasificacionCat.FormattingEnabled = true;
            cboClasificacionCat.Location = new Point(595, 30);
            cboClasificacionCat.Name = "cboClasificacionCat";
            cboClasificacionCat.Size = new Size(275, 25);
            cboClasificacionCat.TabIndex = 5;
            // 
            // lblClasificacionCat
            // 
            lblClasificacionCat.AutoSize = true;
            lblClasificacionCat.Font = new Font("Segoe UI", 9.5F);
            lblClasificacionCat.ForeColor = Color.FromArgb(80, 95, 85);
            lblClasificacionCat.Location = new Point(595, 10);
            lblClasificacionCat.Name = "lblClasificacionCat";
            lblClasificacionCat.Size = new Size(79, 17);
            lblClasificacionCat.TabIndex = 4;
            lblClasificacionCat.Text = "Clasificación";
            // 
            // cboCategoriaSuperiorCat
            // 
            cboCategoriaSuperiorCat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoriaSuperiorCat.Font = new Font("Segoe UI", 10F);
            cboCategoriaSuperiorCat.FormattingEnabled = true;
            cboCategoriaSuperiorCat.Location = new Point(290, 30);
            cboCategoriaSuperiorCat.Name = "cboCategoriaSuperiorCat";
            cboCategoriaSuperiorCat.Size = new Size(280, 25);
            cboCategoriaSuperiorCat.TabIndex = 3;
            cboCategoriaSuperiorCat.SelectedIndexChanged += cboCategoriaSuperiorCat_SelectedIndexChanged;
            // 
            // lblCategoriaSuperiorCat
            // 
            lblCategoriaSuperiorCat.AutoSize = true;
            lblCategoriaSuperiorCat.Font = new Font("Segoe UI", 9.5F);
            lblCategoriaSuperiorCat.ForeColor = Color.FromArgb(80, 95, 85);
            lblCategoriaSuperiorCat.Location = new Point(290, 10);
            lblCategoriaSuperiorCat.Name = "lblCategoriaSuperiorCat";
            lblCategoriaSuperiorCat.Size = new Size(118, 17);
            lblCategoriaSuperiorCat.TabIndex = 2;
            lblCategoriaSuperiorCat.Text = "Categoría superior";
            // 
            // txtNombreCat
            // 
            txtNombreCat.Font = new Font("Segoe UI", 10F);
            txtNombreCat.Location = new Point(14, 30);
            txtNombreCat.MaxLength = 80;
            txtNombreCat.Name = "txtNombreCat";
            txtNombreCat.Size = new Size(250, 25);
            txtNombreCat.TabIndex = 1;
            // 
            // lblNombreCat
            // 
            lblNombreCat.AutoSize = true;
            lblNombreCat.Font = new Font("Segoe UI", 9.5F);
            lblNombreCat.ForeColor = Color.FromArgb(80, 95, 85);
            lblNombreCat.Location = new Point(14, 10);
            lblNombreCat.Name = "lblNombreCat";
            lblNombreCat.Size = new Size(57, 17);
            lblNombreCat.TabIndex = 0;
            lblNombreCat.Text = "Nombre";
            // 
            // panelVistaListaCat
            // 
            panelVistaListaCat.BackColor = Color.FromArgb(245, 243, 238);
            panelVistaListaCat.Controls.Add(btnCambiarEstadoCat);
            panelVistaListaCat.Controls.Add(btnModificarCat);
            panelVistaListaCat.Controls.Add(dgvCategorias);
            panelVistaListaCat.Controls.Add(btnNuevaCategoria);
            panelVistaListaCat.Controls.Add(txtBuscarCategoria);
            panelVistaListaCat.Controls.Add(lblBuscarCat);
            panelVistaListaCat.Dock = DockStyle.Fill;
            panelVistaListaCat.Location = new Point(0, 0);
            panelVistaListaCat.Name = "panelVistaListaCat";
            panelVistaListaCat.Size = new Size(884, 487);
            panelVistaListaCat.TabIndex = 0;
            // 
            // btnCambiarEstadoCat
            // 
            btnCambiarEstadoCat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCambiarEstadoCat.BackColor = Color.White;
            btnCambiarEstadoCat.Cursor = Cursors.Hand;
            btnCambiarEstadoCat.Enabled = false;
            btnCambiarEstadoCat.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnCambiarEstadoCat.FlatStyle = FlatStyle.Flat;
            btnCambiarEstadoCat.Font = new Font("Segoe UI", 10F);
            btnCambiarEstadoCat.ForeColor = Color.FromArgb(60, 75, 68);
            btnCambiarEstadoCat.Location = new Point(162, 434);
            btnCambiarEstadoCat.Name = "btnCambiarEstadoCat";
            btnCambiarEstadoCat.Size = new Size(140, 38);
            btnCambiarEstadoCat.TabIndex = 5;
            btnCambiarEstadoCat.Text = "Desactivar";
            btnCambiarEstadoCat.UseVisualStyleBackColor = false;
            btnCambiarEstadoCat.Click += btnCambiarEstadoCat_Click;
            // 
            // btnModificarCat
            // 
            btnModificarCat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnModificarCat.BackColor = Color.White;
            btnModificarCat.Cursor = Cursors.Hand;
            btnModificarCat.Enabled = false;
            btnModificarCat.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnModificarCat.FlatStyle = FlatStyle.Flat;
            btnModificarCat.Font = new Font("Segoe UI", 10F);
            btnModificarCat.ForeColor = Color.FromArgb(60, 75, 68);
            btnModificarCat.Location = new Point(10, 434);
            btnModificarCat.Name = "btnModificarCat";
            btnModificarCat.Size = new Size(140, 38);
            btnModificarCat.TabIndex = 4;
            btnModificarCat.Text = "Modificar";
            btnModificarCat.UseVisualStyleBackColor = false;
            btnModificarCat.Click += btnModificarCat_Click;
            // 
            // dgvCategorias
            // 
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.BackgroundColor = Color.White;
            dgvCategorias.BorderStyle = BorderStyle.None;
            dgvCategorias.AutoGenerateColumns = false;
            dgvCategorias.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCategorias.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvCategorias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCategorias.ColumnHeadersHeight = 36;
            dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategorias.Columns.AddRange(new DataGridViewColumn[] { colNombre, colCategoriaSuperiorTexto, colNombreClasificacion, colDescripcion, colEstadoTexto });
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 60, 52);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 245, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 77, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvCategorias.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCategorias.EnableHeadersVisualStyles = false;
            dgvCategorias.Font = new Font("Segoe UI", 10F);
            dgvCategorias.GridColor = Color.FromArgb(234, 238, 236);
            dgvCategorias.Location = new Point(10, 66);
            dgvCategorias.MultiSelect = false;
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.ReadOnly = true;
            dgvCategorias.RowHeadersVisible = false;
            dgvCategorias.RowTemplate.Height = 34;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.Size = new Size(860, 354);
            dgvCategorias.TabIndex = 3;
            dgvCategorias.SelectionChanged += dgvCategorias_SelectionChanged;
            //
            // colNombre
            //
            colNombre.DataPropertyName = "Nombre";
            colNombre.FillWeight = 170F;
            colNombre.HeaderText = "Categoría";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            //
            // colCategoriaSuperiorTexto
            //
            colCategoriaSuperiorTexto.DataPropertyName = "CategoriaSuperiorTexto";
            colCategoriaSuperiorTexto.FillWeight = 145F;
            colCategoriaSuperiorTexto.HeaderText = "Categoría superior";
            colCategoriaSuperiorTexto.Name = "colCategoriaSuperiorTexto";
            colCategoriaSuperiorTexto.ReadOnly = true;
            //
            // colNombreClasificacion
            //
            colNombreClasificacion.DataPropertyName = "NombreClasificacion";
            colNombreClasificacion.FillWeight = 140F;
            colNombreClasificacion.HeaderText = "Clasificación";
            colNombreClasificacion.Name = "colNombreClasificacion";
            colNombreClasificacion.ReadOnly = true;
            //
            // colDescripcion
            //
            colDescripcion.DataPropertyName = "Descripcion";
            colDescripcion.FillWeight = 230F;
            colDescripcion.HeaderText = "Descripción";
            colDescripcion.Name = "colDescripcion";
            colDescripcion.ReadOnly = true;
            //
            // colEstadoTexto
            //
            colEstadoTexto.DataPropertyName = "EstadoTexto";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colEstadoTexto.DefaultCellStyle = dataGridViewCellStyle3;
            colEstadoTexto.FillWeight = 75F;
            colEstadoTexto.HeaderText = "Estado";
            colEstadoTexto.Name = "colEstadoTexto";
            colEstadoTexto.ReadOnly = true;
            // 
            // btnNuevaCategoria
            // 
            btnNuevaCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevaCategoria.BackColor = Color.FromArgb(35, 107, 78);
            btnNuevaCategoria.Cursor = Cursors.Hand;
            btnNuevaCategoria.FlatAppearance.BorderSize = 0;
            btnNuevaCategoria.FlatStyle = FlatStyle.Flat;
            btnNuevaCategoria.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNuevaCategoria.ForeColor = Color.White;
            btnNuevaCategoria.Location = new Point(710, 18);
            btnNuevaCategoria.Name = "btnNuevaCategoria";
            btnNuevaCategoria.Size = new Size(160, 36);
            btnNuevaCategoria.TabIndex = 2;
            btnNuevaCategoria.Text = "+ Agregar";
            btnNuevaCategoria.UseVisualStyleBackColor = false;
            btnNuevaCategoria.Click += btnNuevaCategoria_Click;
            // 
            // txtBuscarCategoria
            // 
            txtBuscarCategoria.Font = new Font("Segoe UI", 10.5F);
            txtBuscarCategoria.Location = new Point(10, 24);
            txtBuscarCategoria.MaxLength = 80;
            txtBuscarCategoria.Name = "txtBuscarCategoria";
            txtBuscarCategoria.Size = new Size(340, 26);
            txtBuscarCategoria.TabIndex = 1;
            txtBuscarCategoria.TextChanged += txtBuscarCategoria_TextChanged;
            // 
            // lblBuscarCat
            // 
            lblBuscarCat.AutoSize = true;
            lblBuscarCat.Font = new Font("Segoe UI", 9.5F);
            lblBuscarCat.ForeColor = Color.FromArgb(80, 95, 85);
            lblBuscarCat.Location = new Point(10, 4);
            lblBuscarCat.Name = "lblBuscarCat";
            lblBuscarCat.Size = new Size(108, 17);
            lblBuscarCat.TabIndex = 0;
            lblBuscarCat.Text = "Buscar categoría:";
            // 
            // UcCategorias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(panelVistaFormularioCat);
            Controls.Add(panelVistaListaCat);
            Name = "UcCategorias";
            Size = new Size(884, 487);
            panelVistaFormularioCat.ResumeLayout(false);
            panelVistaFormularioCat.PerformLayout();
            panelVistaListaCat.ResumeLayout(false);
            panelVistaListaCat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelVistaListaCat;
        private Label lblBuscarCat;
        private TextBox txtBuscarCategoria;
        private Button btnNuevaCategoria;
        private DataGridView dgvCategorias;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCategoriaSuperiorTexto;
        private DataGridViewTextBoxColumn colNombreClasificacion;
        private DataGridViewTextBoxColumn colDescripcion;
        private DataGridViewTextBoxColumn colEstadoTexto;
        private Button btnModificarCat;
        private Button btnCambiarEstadoCat;
        private Panel panelVistaFormularioCat;
        private Label lblNombreCat;
        private TextBox txtNombreCat;
        private Label lblCategoriaSuperiorCat;
        private ComboBox cboCategoriaSuperiorCat;
        private Label lblClasificacionCat;
        private ComboBox cboClasificacionCat;
        private Label lblDescripcionCat;
        private TextBox txtDescripcionCat;
        private Button btnGuardarCat;
        private Button btnCancelarCat;
        private Label lblReglaJerarquiaCat;
    }
}
