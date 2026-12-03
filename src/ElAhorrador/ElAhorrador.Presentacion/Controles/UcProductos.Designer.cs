namespace ElAhorrador.Presentacion.Controles
{
    partial class UcProductos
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
            panelVistaNuevoProducto = new Panel();
            lblAsociacionesDetalle = new Label();
            lblAsociacionesTitulo = new Label();
            lblCompatibilidad = new Label();
            lblProdCodigo = new Label();
            txtProdCodigo = new TextBox();
            lblProdNombre = new Label();
            txtProdNombre = new TextBox();
            lblProdCategoria = new Label();
            cboProdCategoria = new ComboBox();
            lblProdPresentacion = new Label();
            txtProdPresentacion = new TextBox();
            lblProdClasificacion = new Label();
            txtProdClasificacion = new TextBox();
            lblProdConservacion = new Label();
            cboProdConservacion = new ComboBox();
            lblProdDescripcion = new Label();
            txtProdDescripcion = new TextBox();
            lblProdUnidad = new Label();
            cboProdUnidadInicial = new ComboBox();
            lblProdUbicacion = new Label();
            cboProdUbicacionInicial = new ComboBox();
            chkProdLote = new CheckBox();
            chkProdVencimiento = new CheckBox();
            btnGuardarProducto = new Button();
            btnCancelarProducto = new Button();
            panelVistaProductos = new Panel();
            btnCambiarEstadoProducto = new Button();
            btnModificarProducto = new Button();
            btnNuevoProducto = new Button();
            lblBuscar = new Label();
            txtBuscarProducto = new TextBox();
            dgvProductos = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colNombreCategoria = new DataGridViewTextBoxColumn();
            colNombreClasificacion = new DataGridViewTextBoxColumn();
            colNombreConservacion = new DataGridViewTextBoxColumn();
            colEstadoTexto = new DataGridViewTextBoxColumn();
            panelVistaNuevoProducto.SuspendLayout();
            panelVistaProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // panelVistaNuevoProducto
            // 
            panelVistaNuevoProducto.BackColor = Color.FromArgb(245, 243, 238);
            panelVistaNuevoProducto.Controls.Add(lblAsociacionesDetalle);
            panelVistaNuevoProducto.Controls.Add(lblAsociacionesTitulo);
            panelVistaNuevoProducto.Controls.Add(lblCompatibilidad);
            panelVistaNuevoProducto.Controls.Add(lblProdCodigo);
            panelVistaNuevoProducto.Controls.Add(txtProdCodigo);
            panelVistaNuevoProducto.Controls.Add(lblProdNombre);
            panelVistaNuevoProducto.Controls.Add(txtProdNombre);
            panelVistaNuevoProducto.Controls.Add(lblProdCategoria);
            panelVistaNuevoProducto.Controls.Add(cboProdCategoria);
            panelVistaNuevoProducto.Controls.Add(lblProdPresentacion);
            panelVistaNuevoProducto.Controls.Add(txtProdPresentacion);
            panelVistaNuevoProducto.Controls.Add(lblProdClasificacion);
            panelVistaNuevoProducto.Controls.Add(txtProdClasificacion);
            panelVistaNuevoProducto.Controls.Add(lblProdConservacion);
            panelVistaNuevoProducto.Controls.Add(cboProdConservacion);
            panelVistaNuevoProducto.Controls.Add(lblProdDescripcion);
            panelVistaNuevoProducto.Controls.Add(txtProdDescripcion);
            panelVistaNuevoProducto.Controls.Add(lblProdUnidad);
            panelVistaNuevoProducto.Controls.Add(cboProdUnidadInicial);
            panelVistaNuevoProducto.Controls.Add(lblProdUbicacion);
            panelVistaNuevoProducto.Controls.Add(cboProdUbicacionInicial);
            panelVistaNuevoProducto.Controls.Add(chkProdLote);
            panelVistaNuevoProducto.Controls.Add(chkProdVencimiento);
            panelVistaNuevoProducto.Controls.Add(btnGuardarProducto);
            panelVistaNuevoProducto.Controls.Add(btnCancelarProducto);
            panelVistaNuevoProducto.Dock = DockStyle.Fill;
            panelVistaNuevoProducto.Location = new Point(0, 0);
            panelVistaNuevoProducto.Name = "panelVistaNuevoProducto";
            panelVistaNuevoProducto.Size = new Size(884, 487);
            panelVistaNuevoProducto.TabIndex = 1;
            panelVistaNuevoProducto.Visible = false;
            // 
            // lblAsociacionesDetalle
            // 
            lblAsociacionesDetalle.Font = new Font("Segoe UI", 9.5F);
            lblAsociacionesDetalle.ForeColor = Color.FromArgb(80, 95, 85);
            lblAsociacionesDetalle.Location = new Point(14, 218);
            lblAsociacionesDetalle.Name = "lblAsociacionesDetalle";
            lblAsociacionesDetalle.Size = new Size(556, 44);
            lblAsociacionesDetalle.TabIndex = 21;
            lblAsociacionesDetalle.Visible = false;
            // 
            // lblAsociacionesTitulo
            // 
            lblAsociacionesTitulo.AutoSize = true;
            lblAsociacionesTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAsociacionesTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblAsociacionesTitulo.Location = new Point(14, 196);
            lblAsociacionesTitulo.Name = "lblAsociacionesTitulo";
            lblAsociacionesTitulo.Size = new Size(215, 17);
            lblAsociacionesTitulo.TabIndex = 20;
            lblAsociacionesTitulo.Text = "Unidades y ubicaciones asociadas";
            lblAsociacionesTitulo.Visible = false;
            // 
            // lblCompatibilidad
            // 
            lblCompatibilidad.Font = new Font("Segoe UI", 9.5F);
            lblCompatibilidad.ForeColor = Color.FromArgb(35, 107, 78);
            lblCompatibilidad.Location = new Point(14, 272);
            lblCompatibilidad.Name = "lblCompatibilidad";
            lblCompatibilidad.Size = new Size(850, 44);
            lblCompatibilidad.TabIndex = 22;
            // 
            // lblProdCodigo
            // 
            lblProdCodigo.AutoSize = true;
            lblProdCodigo.Font = new Font("Segoe UI", 9.5F);
            lblProdCodigo.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdCodigo.Location = new Point(14, 10);
            lblProdCodigo.Name = "lblProdCodigo";
            lblProdCodigo.Size = new Size(51, 17);
            lblProdCodigo.TabIndex = 0;
            lblProdCodigo.Text = "Código";
            // 
            // txtProdCodigo
            // 
            txtProdCodigo.Font = new Font("Segoe UI", 10F);
            txtProdCodigo.Location = new Point(14, 30);
            txtProdCodigo.MaxLength = 30;
            txtProdCodigo.Name = "txtProdCodigo";
            txtProdCodigo.Size = new Size(250, 25);
            txtProdCodigo.TabIndex = 1;
            // 
            // lblProdNombre
            // 
            lblProdNombre.AutoSize = true;
            lblProdNombre.Font = new Font("Segoe UI", 9.5F);
            lblProdNombre.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdNombre.Location = new Point(290, 10);
            lblProdNombre.Name = "lblProdNombre";
            lblProdNombre.Size = new Size(57, 17);
            lblProdNombre.TabIndex = 2;
            lblProdNombre.Text = "Nombre";
            // 
            // txtProdNombre
            // 
            txtProdNombre.Font = new Font("Segoe UI", 10F);
            txtProdNombre.Location = new Point(290, 30);
            txtProdNombre.MaxLength = 120;
            txtProdNombre.Name = "txtProdNombre";
            txtProdNombre.Size = new Size(280, 25);
            txtProdNombre.TabIndex = 3;
            // 
            // lblProdCategoria
            // 
            lblProdCategoria.AutoSize = true;
            lblProdCategoria.Font = new Font("Segoe UI", 9.5F);
            lblProdCategoria.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdCategoria.Location = new Point(595, 10);
            lblProdCategoria.Name = "lblProdCategoria";
            lblProdCategoria.Size = new Size(65, 17);
            lblProdCategoria.TabIndex = 4;
            lblProdCategoria.Text = "Categoría";
            // 
            // cboProdCategoria
            // 
            cboProdCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboProdCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProdCategoria.Font = new Font("Segoe UI", 10F);
            cboProdCategoria.FormattingEnabled = true;
            cboProdCategoria.Location = new Point(595, 30);
            cboProdCategoria.Name = "cboProdCategoria";
            cboProdCategoria.Size = new Size(275, 25);
            cboProdCategoria.TabIndex = 5;
            cboProdCategoria.SelectedIndexChanged += cboProdCategoria_SelectedIndexChanged;
            // 
            // lblProdPresentacion
            // 
            lblProdPresentacion.AutoSize = true;
            lblProdPresentacion.Font = new Font("Segoe UI", 9.5F);
            lblProdPresentacion.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdPresentacion.Location = new Point(14, 72);
            lblProdPresentacion.Name = "lblProdPresentacion";
            lblProdPresentacion.Size = new Size(115, 17);
            lblProdPresentacion.TabIndex = 6;
            lblProdPresentacion.Text = "Presentación física";
            // 
            // txtProdPresentacion
            // 
            txtProdPresentacion.Font = new Font("Segoe UI", 10F);
            txtProdPresentacion.Location = new Point(14, 92);
            txtProdPresentacion.MaxLength = 120;
            txtProdPresentacion.Name = "txtProdPresentacion";
            txtProdPresentacion.Size = new Size(250, 25);
            txtProdPresentacion.TabIndex = 7;
            // 
            // lblProdClasificacion
            // 
            lblProdClasificacion.AutoSize = true;
            lblProdClasificacion.Font = new Font("Segoe UI", 9.5F);
            lblProdClasificacion.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdClasificacion.Location = new Point(290, 72);
            lblProdClasificacion.Name = "lblProdClasificacion";
            lblProdClasificacion.Size = new Size(147, 17);
            lblProdClasificacion.TabIndex = 8;
            lblProdClasificacion.Text = "Clasificación (heredada)";
            // 
            // txtProdClasificacion
            // 
            txtProdClasificacion.BackColor = Color.FromArgb(232, 240, 235);
            txtProdClasificacion.Font = new Font("Segoe UI", 10F);
            txtProdClasificacion.Location = new Point(290, 92);
            txtProdClasificacion.Name = "txtProdClasificacion";
            txtProdClasificacion.ReadOnly = true;
            txtProdClasificacion.Size = new Size(280, 25);
            txtProdClasificacion.TabIndex = 9;
            // 
            // lblProdConservacion
            // 
            lblProdConservacion.AutoSize = true;
            lblProdConservacion.Font = new Font("Segoe UI", 9.5F);
            lblProdConservacion.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdConservacion.Location = new Point(595, 72);
            lblProdConservacion.Name = "lblProdConservacion";
            lblProdConservacion.Size = new Size(86, 17);
            lblProdConservacion.TabIndex = 10;
            lblProdConservacion.Text = "Conservación";
            // 
            // cboProdConservacion
            // 
            cboProdConservacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboProdConservacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProdConservacion.Font = new Font("Segoe UI", 10F);
            cboProdConservacion.FormattingEnabled = true;
            cboProdConservacion.Location = new Point(595, 92);
            cboProdConservacion.Name = "cboProdConservacion";
            cboProdConservacion.Size = new Size(275, 25);
            cboProdConservacion.TabIndex = 11;
            cboProdConservacion.SelectedIndexChanged += cboProdConservacion_SelectedIndexChanged;
            // 
            // lblProdDescripcion
            // 
            lblProdDescripcion.AutoSize = true;
            lblProdDescripcion.Font = new Font("Segoe UI", 9.5F);
            lblProdDescripcion.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdDescripcion.Location = new Point(14, 134);
            lblProdDescripcion.Name = "lblProdDescripcion";
            lblProdDescripcion.Size = new Size(76, 17);
            lblProdDescripcion.TabIndex = 12;
            lblProdDescripcion.Text = "Descripción";
            // 
            // txtProdDescripcion
            // 
            txtProdDescripcion.Font = new Font("Segoe UI", 10F);
            txtProdDescripcion.Location = new Point(14, 154);
            txtProdDescripcion.MaxLength = 300;
            txtProdDescripcion.Name = "txtProdDescripcion";
            txtProdDescripcion.Size = new Size(556, 25);
            txtProdDescripcion.TabIndex = 13;
            // 
            // lblProdUnidad
            // 
            lblProdUnidad.AutoSize = true;
            lblProdUnidad.Font = new Font("Segoe UI", 9.5F);
            lblProdUnidad.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdUnidad.Location = new Point(14, 196);
            lblProdUnidad.Name = "lblProdUnidad";
            lblProdUnidad.Size = new Size(106, 17);
            lblProdUnidad.TabIndex = 14;
            lblProdUnidad.Text = "Unidad asociada";
            // 
            // cboProdUnidadInicial
            // 
            cboProdUnidadInicial.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProdUnidadInicial.Font = new Font("Segoe UI", 10F);
            cboProdUnidadInicial.FormattingEnabled = true;
            cboProdUnidadInicial.Location = new Point(14, 216);
            cboProdUnidadInicial.Name = "cboProdUnidadInicial";
            cboProdUnidadInicial.Size = new Size(250, 25);
            cboProdUnidadInicial.TabIndex = 15;
            // 
            // lblProdUbicacion
            // 
            lblProdUbicacion.AutoSize = true;
            lblProdUbicacion.Font = new Font("Segoe UI", 9.5F);
            lblProdUbicacion.ForeColor = Color.FromArgb(80, 95, 85);
            lblProdUbicacion.Location = new Point(290, 196);
            lblProdUbicacion.Name = "lblProdUbicacion";
            lblProdUbicacion.Size = new Size(121, 17);
            lblProdUbicacion.TabIndex = 16;
            lblProdUbicacion.Text = "Ubicación asociada";
            // 
            // cboProdUbicacionInicial
            // 
            cboProdUbicacionInicial.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProdUbicacionInicial.Font = new Font("Segoe UI", 10F);
            cboProdUbicacionInicial.FormattingEnabled = true;
            cboProdUbicacionInicial.Location = new Point(290, 216);
            cboProdUbicacionInicial.Name = "cboProdUbicacionInicial";
            cboProdUbicacionInicial.Size = new Size(280, 25);
            cboProdUbicacionInicial.TabIndex = 17;
            // 
            // chkProdLote
            // 
            chkProdLote.AutoSize = true;
            chkProdLote.Checked = true;
            chkProdLote.CheckState = CheckState.Checked;
            chkProdLote.Font = new Font("Segoe UI", 9.5F);
            chkProdLote.ForeColor = Color.FromArgb(80, 95, 85);
            chkProdLote.Location = new Point(595, 156);
            chkProdLote.Name = "chkProdLote";
            chkProdLote.Size = new Size(115, 21);
            chkProdLote.TabIndex = 18;
            chkProdLote.Text = "Control de lote";
            chkProdLote.UseVisualStyleBackColor = true;
            // 
            // chkProdVencimiento
            // 
            chkProdVencimiento.AutoSize = true;
            chkProdVencimiento.Checked = true;
            chkProdVencimiento.CheckState = CheckState.Checked;
            chkProdVencimiento.Font = new Font("Segoe UI", 9.5F);
            chkProdVencimiento.ForeColor = Color.FromArgb(80, 95, 85);
            chkProdVencimiento.Location = new Point(595, 218);
            chkProdVencimiento.Name = "chkProdVencimiento";
            chkProdVencimiento.Size = new Size(162, 21);
            chkProdVencimiento.TabIndex = 19;
            chkProdVencimiento.Text = "Control de vencimiento";
            chkProdVencimiento.UseVisualStyleBackColor = true;
            // 
            // btnGuardarProducto
            // 
            btnGuardarProducto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGuardarProducto.BackColor = Color.FromArgb(35, 107, 78);
            btnGuardarProducto.Cursor = Cursors.Hand;
            btnGuardarProducto.FlatAppearance.BorderSize = 0;
            btnGuardarProducto.FlatStyle = FlatStyle.Flat;
            btnGuardarProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardarProducto.ForeColor = Color.White;
            btnGuardarProducto.Location = new Point(14, 434);
            btnGuardarProducto.Name = "btnGuardarProducto";
            btnGuardarProducto.Size = new Size(150, 40);
            btnGuardarProducto.TabIndex = 23;
            btnGuardarProducto.Text = "Guardar";
            btnGuardarProducto.UseVisualStyleBackColor = false;
            btnGuardarProducto.Click += btnGuardarProducto_Click;
            // 
            // btnCancelarProducto
            // 
            btnCancelarProducto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelarProducto.BackColor = Color.White;
            btnCancelarProducto.Cursor = Cursors.Hand;
            btnCancelarProducto.FlatStyle = FlatStyle.Flat;
            btnCancelarProducto.Font = new Font("Segoe UI", 10F);
            btnCancelarProducto.ForeColor = Color.FromArgb(60, 75, 68);
            btnCancelarProducto.Location = new Point(178, 434);
            btnCancelarProducto.Name = "btnCancelarProducto";
            btnCancelarProducto.Size = new Size(140, 40);
            btnCancelarProducto.TabIndex = 24;
            btnCancelarProducto.Text = "Cancelar";
            btnCancelarProducto.UseVisualStyleBackColor = false;
            btnCancelarProducto.Click += btnCancelarProducto_Click;
            // 
            // panelVistaProductos
            // 
            panelVistaProductos.BackColor = Color.FromArgb(245, 243, 238);
            panelVistaProductos.Controls.Add(btnCambiarEstadoProducto);
            panelVistaProductos.Controls.Add(btnModificarProducto);
            panelVistaProductos.Controls.Add(btnNuevoProducto);
            panelVistaProductos.Controls.Add(lblBuscar);
            panelVistaProductos.Controls.Add(txtBuscarProducto);
            panelVistaProductos.Controls.Add(dgvProductos);
            panelVistaProductos.Dock = DockStyle.Fill;
            panelVistaProductos.Location = new Point(0, 0);
            panelVistaProductos.Name = "panelVistaProductos";
            panelVistaProductos.Size = new Size(884, 487);
            panelVistaProductos.TabIndex = 0;
            // 
            // btnCambiarEstadoProducto
            // 
            btnCambiarEstadoProducto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCambiarEstadoProducto.BackColor = Color.White;
            btnCambiarEstadoProducto.Cursor = Cursors.Hand;
            btnCambiarEstadoProducto.Enabled = false;
            btnCambiarEstadoProducto.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnCambiarEstadoProducto.FlatStyle = FlatStyle.Flat;
            btnCambiarEstadoProducto.Font = new Font("Segoe UI", 10F);
            btnCambiarEstadoProducto.ForeColor = Color.FromArgb(60, 75, 68);
            btnCambiarEstadoProducto.Location = new Point(162, 434);
            btnCambiarEstadoProducto.Name = "btnCambiarEstadoProducto";
            btnCambiarEstadoProducto.Size = new Size(140, 38);
            btnCambiarEstadoProducto.TabIndex = 5;
            btnCambiarEstadoProducto.Text = "Desactivar";
            btnCambiarEstadoProducto.UseVisualStyleBackColor = false;
            btnCambiarEstadoProducto.Click += btnCambiarEstadoProducto_Click;
            // 
            // btnModificarProducto
            // 
            btnModificarProducto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnModificarProducto.BackColor = Color.White;
            btnModificarProducto.Cursor = Cursors.Hand;
            btnModificarProducto.Enabled = false;
            btnModificarProducto.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnModificarProducto.FlatStyle = FlatStyle.Flat;
            btnModificarProducto.Font = new Font("Segoe UI", 10F);
            btnModificarProducto.ForeColor = Color.FromArgb(60, 75, 68);
            btnModificarProducto.Location = new Point(10, 434);
            btnModificarProducto.Name = "btnModificarProducto";
            btnModificarProducto.Size = new Size(140, 38);
            btnModificarProducto.TabIndex = 4;
            btnModificarProducto.Text = "Modificar";
            btnModificarProducto.UseVisualStyleBackColor = false;
            btnModificarProducto.Click += btnModificarProducto_Click;
            // 
            // btnNuevoProducto
            // 
            btnNuevoProducto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevoProducto.BackColor = Color.FromArgb(35, 107, 78);
            btnNuevoProducto.Cursor = Cursors.Hand;
            btnNuevoProducto.FlatAppearance.BorderSize = 0;
            btnNuevoProducto.FlatStyle = FlatStyle.Flat;
            btnNuevoProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNuevoProducto.ForeColor = Color.White;
            btnNuevoProducto.Location = new Point(710, 18);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.Size = new Size(160, 36);
            btnNuevoProducto.TabIndex = 2;
            btnNuevoProducto.Text = "+ Agregar";
            btnNuevoProducto.UseVisualStyleBackColor = false;
            btnNuevoProducto.Click += btnNuevoProducto_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9.5F);
            lblBuscar.ForeColor = Color.FromArgb(80, 95, 85);
            lblBuscar.Location = new Point(10, 4);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(181, 17);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar por código o nombre:";
            // 
            // txtBuscarProducto
            // 
            txtBuscarProducto.Font = new Font("Segoe UI", 10.5F);
            txtBuscarProducto.Location = new Point(10, 24);
            txtBuscarProducto.MaxLength = 120;
            txtBuscarProducto.Name = "txtBuscarProducto";
            txtBuscarProducto.Size = new Size(340, 26);
            txtBuscarProducto.TabIndex = 1;
            txtBuscarProducto.TextChanged += txtBuscarProducto_TextChanged;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductos.ColumnHeadersHeight = 36;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNombre, colNombreCategoria, colNombreClasificacion, colNombreConservacion, colEstadoTexto });
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 60, 52);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 245, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 77, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvProductos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.Font = new Font("Segoe UI", 10F);
            dgvProductos.GridColor = Color.FromArgb(234, 238, 236);
            dgvProductos.Location = new Point(10, 66);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.RowTemplate.Height = 34;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(860, 354);
            dgvProductos.TabIndex = 3;
            dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;
            //
            // colCodigo
            //
            colCodigo.DataPropertyName = "Codigo";
            colCodigo.FillWeight = 75F;
            colCodigo.HeaderText = "Código";
            colCodigo.Name = "colCodigo";
            colCodigo.ReadOnly = true;
            //
            // colNombre
            //
            colNombre.DataPropertyName = "Nombre";
            colNombre.FillWeight = 170F;
            colNombre.HeaderText = "Producto";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            //
            // colNombreCategoria
            //
            colNombreCategoria.DataPropertyName = "NombreCategoria";
            colNombreCategoria.FillWeight = 110F;
            colNombreCategoria.HeaderText = "Categoría";
            colNombreCategoria.Name = "colNombreCategoria";
            colNombreCategoria.ReadOnly = true;
            //
            // colNombreClasificacion
            //
            colNombreClasificacion.DataPropertyName = "NombreClasificacion";
            colNombreClasificacion.FillWeight = 115F;
            colNombreClasificacion.HeaderText = "Clasificación";
            colNombreClasificacion.Name = "colNombreClasificacion";
            colNombreClasificacion.ReadOnly = true;
            //
            // colNombreConservacion
            //
            colNombreConservacion.DataPropertyName = "NombreConservacion";
            colNombreConservacion.FillWeight = 95F;
            colNombreConservacion.HeaderText = "Conservación";
            colNombreConservacion.Name = "colNombreConservacion";
            colNombreConservacion.ReadOnly = true;
            //
            // colEstadoTexto
            //
            colEstadoTexto.DataPropertyName = "EstadoTexto";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colEstadoTexto.DefaultCellStyle = dataGridViewCellStyle3;
            colEstadoTexto.FillWeight = 70F;
            colEstadoTexto.HeaderText = "Estado";
            colEstadoTexto.Name = "colEstadoTexto";
            colEstadoTexto.ReadOnly = true;
            // 
            // UcProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(panelVistaNuevoProducto);
            Controls.Add(panelVistaProductos);
            Name = "UcProductos";
            Size = new Size(884, 487);
            panelVistaNuevoProducto.ResumeLayout(false);
            panelVistaNuevoProducto.PerformLayout();
            panelVistaProductos.ResumeLayout(false);
            panelVistaProductos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelVistaNuevoProducto;
        private Label lblAsociacionesTitulo;
        private Label lblAsociacionesDetalle;
        private Label lblCompatibilidad;
        private Label lblProdCodigo;
        private TextBox txtProdCodigo;
        private Label lblProdNombre;
        private TextBox txtProdNombre;
        private Label lblProdCategoria;
        private ComboBox cboProdCategoria;
        private Label lblProdPresentacion;
        private TextBox txtProdPresentacion;
        private Label lblProdClasificacion;
        private TextBox txtProdClasificacion;
        private Label lblProdConservacion;
        private ComboBox cboProdConservacion;
        private Label lblProdDescripcion;
        private TextBox txtProdDescripcion;
        private Label lblProdUnidad;
        private ComboBox cboProdUnidadInicial;
        private Label lblProdUbicacion;
        private ComboBox cboProdUbicacionInicial;
        private CheckBox chkProdLote;
        private CheckBox chkProdVencimiento;
        private Button btnGuardarProducto;
        private Button btnCancelarProducto;
        private Panel panelVistaProductos;
        private Button btnCambiarEstadoProducto;
        private Button btnModificarProducto;
        private Button btnNuevoProducto;
        private Label lblBuscar;
        private TextBox txtBuscarProducto;
        private DataGridView dgvProductos;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colNombreCategoria;
        private DataGridViewTextBoxColumn colNombreClasificacion;
        private DataGridViewTextBoxColumn colNombreConservacion;
        private DataGridViewTextBoxColumn colEstadoTexto;
    }
}
