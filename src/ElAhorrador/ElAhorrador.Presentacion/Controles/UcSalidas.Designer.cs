namespace ElAhorrador.Presentacion.Controles
{
    partial class UcSalidas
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblConfirmacion = new Label();
            lblLocalDestino = new Label();
            cboLocalDestino = new ComboBox();
            lblResponsable = new Label();
            txtResponsable = new TextBox();
            lblFechaCorte = new Label();
            dtpFechaCorte = new DateTimePicker();
            lblConductor = new Label();
            txtConductor = new TextBox();
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            panelItem = new Panel();
            lblInfoPropuesta = new Label();
            btnAgregarProducto = new Button();
            btnGenerarPropuesta = new Button();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            cboExistencia = new ComboBox();
            lblExistencia = new Label();
            cboProducto = new ComboBox();
            lblProducto = new Label();
            dgvDetallesSalida = new DataGridView();
            colDescripcionProducto = new DataGridViewTextBoxColumn();
            colUnidadControl = new DataGridViewTextBoxColumn();
            colCodigoUbicacion = new DataGridViewTextBoxColumn();
            colCantidadTexto = new DataGridViewTextBoxColumn();
            colCriterioRotacion = new DataGridViewTextBoxColumn();
            lblPropuestaTitulo = new Label();
            dgvAsignaciones = new DataGridView();
            colGrupoLote = new DataGridViewTextBoxColumn();
            colVencimientoTexto = new DataGridViewTextBoxColumn();
            colHabilitadaTexto = new DataGridViewTextBoxColumn();
            colAsignadaTexto = new DataGridViewTextBoxColumn();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            btnQuitarItem = new Button();
            panelItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesSalida).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblTitulo.Location = new Point(10, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(228, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar salidas";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(90, 105, 95);
            lblSubtitulo.Location = new Point(12, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(114, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Datos del registro";
            // 
            // lblConfirmacion
            // 
            lblConfirmacion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblConfirmacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfirmacion.ForeColor = Color.FromArgb(35, 107, 78);
            lblConfirmacion.Location = new Point(690, 16);
            lblConfirmacion.Name = "lblConfirmacion";
            lblConfirmacion.Size = new Size(180, 19);
            lblConfirmacion.TabIndex = 2;
            lblConfirmacion.Text = "Confirmación N° 1";
            lblConfirmacion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLocalDestino
            // 
            lblLocalDestino.AutoSize = true;
            lblLocalDestino.Font = new Font("Segoe UI", 9.5F);
            lblLocalDestino.ForeColor = Color.FromArgb(90, 105, 95);
            lblLocalDestino.Location = new Point(10, 68);
            lblLocalDestino.Name = "lblLocalDestino";
            lblLocalDestino.Size = new Size(104, 17);
            lblLocalDestino.TabIndex = 3;
            lblLocalDestino.Text = "Local de destino";
            // 
            // cboLocalDestino
            // 
            cboLocalDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocalDestino.Font = new Font("Segoe UI", 10F);
            cboLocalDestino.FormattingEnabled = true;
            cboLocalDestino.Location = new Point(10, 88);
            cboLocalDestino.Name = "cboLocalDestino";
            cboLocalDestino.Size = new Size(255, 25);
            cboLocalDestino.TabIndex = 4;
            // 
            // lblResponsable
            // 
            lblResponsable.AutoSize = true;
            lblResponsable.Font = new Font("Segoe UI", 9.5F);
            lblResponsable.ForeColor = Color.FromArgb(90, 105, 95);
            lblResponsable.Location = new Point(280, 68);
            lblResponsable.Name = "lblResponsable";
            lblResponsable.Size = new Size(163, 17);
            lblResponsable.TabIndex = 5;
            lblResponsable.Text = "Responsable de recepción";
            // 
            // txtResponsable
            // 
            txtResponsable.Font = new Font("Segoe UI", 10F);
            txtResponsable.Location = new Point(280, 88);
            txtResponsable.MaxLength = 120;
            txtResponsable.Name = "txtResponsable";
            txtResponsable.Size = new Size(340, 25);
            txtResponsable.TabIndex = 6;
            // 
            // lblFechaCorte
            // 
            lblFechaCorte.AutoSize = true;
            lblFechaCorte.Font = new Font("Segoe UI", 9.5F);
            lblFechaCorte.ForeColor = Color.FromArgb(90, 105, 95);
            lblFechaCorte.Location = new Point(635, 68);
            lblFechaCorte.Name = "lblFechaCorte";
            lblFechaCorte.Size = new Size(94, 17);
            lblFechaCorte.TabIndex = 7;
            lblFechaCorte.Text = "Fecha de corte";
            // 
            // dtpFechaCorte
            // 
            dtpFechaCorte.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpFechaCorte.Font = new Font("Segoe UI", 10F);
            dtpFechaCorte.Enabled = false;
            dtpFechaCorte.Format = DateTimePickerFormat.Short;
            dtpFechaCorte.Location = new Point(635, 88);
            dtpFechaCorte.Name = "dtpFechaCorte";
            dtpFechaCorte.Size = new Size(235, 25);
            dtpFechaCorte.TabIndex = 8;
            dtpFechaCorte.ValueChanged += dtpFechaCorte_ValueChanged;
            // 
            // lblConductor
            // 
            lblConductor.AutoSize = true;
            lblConductor.Font = new Font("Segoe UI", 9.5F);
            lblConductor.ForeColor = Color.FromArgb(90, 105, 95);
            lblConductor.Location = new Point(10, 120);
            lblConductor.Name = "lblConductor";
            lblConductor.Size = new Size(69, 17);
            lblConductor.TabIndex = 9;
            lblConductor.Text = "Conductor";
            // 
            // txtConductor
            // 
            txtConductor.Font = new Font("Segoe UI", 10F);
            txtConductor.Location = new Point(10, 140);
            txtConductor.MaxLength = 120;
            txtConductor.Name = "txtConductor";
            txtConductor.Size = new Size(360, 25);
            txtConductor.TabIndex = 10;
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI", 9.5F);
            lblPlaca.ForeColor = Color.FromArgb(90, 105, 95);
            lblPlaca.Location = new Point(385, 120);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(38, 17);
            lblPlaca.TabIndex = 11;
            lblPlaca.Text = "Placa";
            // 
            // txtPlaca
            // 
            txtPlaca.CharacterCasing = CharacterCasing.Upper;
            txtPlaca.Font = new Font("Segoe UI", 10F);
            txtPlaca.Location = new Point(385, 140);
            txtPlaca.MaxLength = 15;
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(235, 25);
            txtPlaca.TabIndex = 12;
            // 
            // panelItem
            // 
            panelItem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelItem.BackColor = Color.White;
            panelItem.Controls.Add(lblInfoPropuesta);
            panelItem.Controls.Add(btnAgregarProducto);
            panelItem.Controls.Add(btnGenerarPropuesta);
            panelItem.Controls.Add(nudCantidad);
            panelItem.Controls.Add(lblCantidad);
            panelItem.Controls.Add(cboExistencia);
            panelItem.Controls.Add(lblExistencia);
            panelItem.Controls.Add(cboProducto);
            panelItem.Controls.Add(lblProducto);
            panelItem.Location = new Point(10, 176);
            panelItem.Name = "panelItem";
            panelItem.Size = new Size(860, 102);
            panelItem.TabIndex = 13;
            // 
            // lblInfoPropuesta
            // 
            lblInfoPropuesta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblInfoPropuesta.Font = new Font("Segoe UI", 9F);
            lblInfoPropuesta.ForeColor = Color.FromArgb(90, 105, 95);
            lblInfoPropuesta.Location = new Point(14, 66);
            lblInfoPropuesta.Name = "lblInfoPropuesta";
            lblInfoPropuesta.Size = new Size(834, 24);
            lblInfoPropuesta.TabIndex = 8;
            lblInfoPropuesta.Text = "Seleccione un producto, indique la cantidad solicitada y presione 'Generar propuesta'.";
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAgregarProducto.BackColor = Color.White;
            btnAgregarProducto.Cursor = Cursors.Hand;
            btnAgregarProducto.Enabled = false;
            btnAgregarProducto.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnAgregarProducto.FlatStyle = FlatStyle.Flat;
            btnAgregarProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregarProducto.ForeColor = Color.FromArgb(35, 107, 78);
            btnAgregarProducto.Location = new Point(726, 27);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(122, 30);
            btnAgregarProducto.TabIndex = 7;
            btnAgregarProducto.Text = "+ Agregar producto";
            btnAgregarProducto.UseVisualStyleBackColor = false;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // btnGenerarPropuesta
            // 
            btnGenerarPropuesta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGenerarPropuesta.BackColor = Color.White;
            btnGenerarPropuesta.Cursor = Cursors.Hand;
            btnGenerarPropuesta.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnGenerarPropuesta.FlatStyle = FlatStyle.Flat;
            btnGenerarPropuesta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerarPropuesta.ForeColor = Color.FromArgb(35, 107, 78);
            btnGenerarPropuesta.Location = new Point(598, 27);
            btnGenerarPropuesta.Name = "btnGenerarPropuesta";
            btnGenerarPropuesta.Size = new Size(122, 30);
            btnGenerarPropuesta.TabIndex = 6;
            btnGenerarPropuesta.Text = "Generar propuesta";
            btnGenerarPropuesta.UseVisualStyleBackColor = false;
            btnGenerarPropuesta.Click += btnGenerarPropuesta_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 10F);
            nudCantidad.Location = new Point(496, 30);
            nudCantidad.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(92, 25);
            nudCantidad.TabIndex = 5;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9.5F);
            lblCantidad.ForeColor = Color.FromArgb(90, 105, 95);
            lblCantidad.Location = new Point(496, 10);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(119, 17);
            lblCantidad.TabIndex = 4;
            lblCantidad.Text = "Cantidad solicitada";
            // 
            // cboExistencia
            // 
            cboExistencia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExistencia.Font = new Font("Segoe UI", 10F);
            cboExistencia.FormattingEnabled = true;
            cboExistencia.Location = new Point(260, 30);
            cboExistencia.Name = "cboExistencia";
            cboExistencia.Size = new Size(225, 25);
            cboExistencia.TabIndex = 3;
            cboExistencia.SelectedIndexChanged += cboExistencia_SelectedIndexChanged;
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Font = new Font("Segoe UI", 9.5F);
            lblExistencia.ForeColor = Color.FromArgb(90, 105, 95);
            lblExistencia.Location = new Point(260, 10);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(119, 17);
            lblExistencia.TabIndex = 2;
            lblExistencia.Text = "Unidad y ubicación";
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.Font = new Font("Segoe UI", 10F);
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(14, 30);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(235, 25);
            cboProducto.TabIndex = 1;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9.5F);
            lblProducto.ForeColor = Color.FromArgb(90, 105, 95);
            lblProducto.Location = new Point(14, 10);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(61, 17);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto";
            // 
            // dgvDetallesSalida
            // 
            dgvDetallesSalida.AllowUserToAddRows = false;
            dgvDetallesSalida.AllowUserToDeleteRows = false;
            dgvDetallesSalida.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetallesSalida.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetallesSalida.BackgroundColor = Color.White;
            dgvDetallesSalida.BorderStyle = BorderStyle.None;
            dgvDetallesSalida.AutoGenerateColumns = false;
            dgvDetallesSalida.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetallesSalida.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvDetallesSalida.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDetallesSalida.ColumnHeadersHeight = 36;
            dgvDetallesSalida.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesSalida.Columns.AddRange(new DataGridViewColumn[] { colDescripcionProducto, colUnidadControl, colCodigoUbicacion, colCantidadTexto, colCriterioRotacion });
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 60, 52);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 245, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 77, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvDetallesSalida.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDetallesSalida.EnableHeadersVisualStyles = false;
            dgvDetallesSalida.Font = new Font("Segoe UI", 10F);
            dgvDetallesSalida.GridColor = Color.FromArgb(234, 238, 236);
            dgvDetallesSalida.Location = new Point(10, 286);
            dgvDetallesSalida.MultiSelect = false;
            dgvDetallesSalida.Name = "dgvDetallesSalida";
            dgvDetallesSalida.ReadOnly = true;
            dgvDetallesSalida.RowHeadersVisible = false;
            dgvDetallesSalida.RowTemplate.Height = 34;
            dgvDetallesSalida.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetallesSalida.Size = new Size(860, 96);
            dgvDetallesSalida.TabIndex = 14;
            //
            // colDescripcionProducto
            //
            colDescripcionProducto.DataPropertyName = "DescripcionProducto";
            colDescripcionProducto.FillWeight = 220F;
            colDescripcionProducto.HeaderText = "Producto";
            colDescripcionProducto.Name = "colDescripcionProducto";
            colDescripcionProducto.ReadOnly = true;
            //
            // colUnidadControl
            //
            colUnidadControl.DataPropertyName = "UnidadControl";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colUnidadControl.DefaultCellStyle = dataGridViewCellStyle3;
            colUnidadControl.FillWeight = 80F;
            colUnidadControl.HeaderText = "Unidad";
            colUnidadControl.Name = "colUnidadControl";
            colUnidadControl.ReadOnly = true;
            //
            // colCodigoUbicacion
            //
            colCodigoUbicacion.DataPropertyName = "CodigoUbicacion";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCodigoUbicacion.DefaultCellStyle = dataGridViewCellStyle4;
            colCodigoUbicacion.FillWeight = 85F;
            colCodigoUbicacion.HeaderText = "Ubicación";
            colCodigoUbicacion.Name = "colCodigoUbicacion";
            colCodigoUbicacion.ReadOnly = true;
            //
            // colCantidadTexto
            //
            colCantidadTexto.DataPropertyName = "CantidadTexto";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCantidadTexto.DefaultCellStyle = dataGridViewCellStyle5;
            colCantidadTexto.FillWeight = 80F;
            colCantidadTexto.HeaderText = "Cantidad";
            colCantidadTexto.Name = "colCantidadTexto";
            colCantidadTexto.ReadOnly = true;
            //
            // colCriterioRotacion
            //
            colCriterioRotacion.DataPropertyName = "CriterioRotacion";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCriterioRotacion.DefaultCellStyle = dataGridViewCellStyle6;
            colCriterioRotacion.FillWeight = 75F;
            colCriterioRotacion.HeaderText = "Rotación";
            colCriterioRotacion.Name = "colCriterioRotacion";
            colCriterioRotacion.ReadOnly = true;
            // 
            // lblPropuestaTitulo
            // 
            lblPropuestaTitulo.AutoSize = true;
            lblPropuestaTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPropuestaTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblPropuestaTitulo.Location = new Point(10, 390);
            lblPropuestaTitulo.Name = "lblPropuestaTitulo";
            lblPropuestaTitulo.Size = new Size(145, 25);
            lblPropuestaTitulo.TabIndex = 15;
            lblPropuestaTitulo.Text = "Propuesta FEFO";
            // 
            // dgvAsignaciones
            // 
            dgvAsignaciones.AllowUserToAddRows = false;
            dgvAsignaciones.AllowUserToDeleteRows = false;
            dgvAsignaciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAsignaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAsignaciones.BackgroundColor = Color.White;
            dgvAsignaciones.BorderStyle = BorderStyle.None;
            dgvAsignaciones.AutoGenerateColumns = false;
            dgvAsignaciones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAsignaciones.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvAsignaciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvAsignaciones.ColumnHeadersHeight = 36;
            dgvAsignaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsignaciones.Columns.AddRange(new DataGridViewColumn[] { colGrupoLote, colVencimientoTexto, colHabilitadaTexto, colAsignadaTexto });
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(45, 60, 52);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(238, 245, 241);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(24, 77, 59);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvAsignaciones.DefaultCellStyle = dataGridViewCellStyle8;
            dgvAsignaciones.EnableHeadersVisualStyles = false;
            dgvAsignaciones.Font = new Font("Segoe UI", 10F);
            dgvAsignaciones.GridColor = Color.FromArgb(234, 238, 236);
            dgvAsignaciones.Location = new Point(10, 420);
            dgvAsignaciones.MultiSelect = false;
            dgvAsignaciones.Name = "dgvAsignaciones";
            dgvAsignaciones.ReadOnly = true;
            dgvAsignaciones.RowHeadersVisible = false;
            dgvAsignaciones.RowTemplate.Height = 34;
            dgvAsignaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignaciones.Size = new Size(860, 102);
            dgvAsignaciones.TabIndex = 16;
            //
            // colGrupoLote
            //
            colGrupoLote.DataPropertyName = "GrupoLote";
            colGrupoLote.FillWeight = 170F;
            colGrupoLote.HeaderText = "Grupo / lote";
            colGrupoLote.Name = "colGrupoLote";
            colGrupoLote.ReadOnly = true;
            //
            // colVencimientoTexto
            //
            colVencimientoTexto.DataPropertyName = "VencimientoTexto";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colVencimientoTexto.DefaultCellStyle = dataGridViewCellStyle9;
            colVencimientoTexto.FillWeight = 110F;
            colVencimientoTexto.HeaderText = "Vencimiento";
            colVencimientoTexto.Name = "colVencimientoTexto";
            colVencimientoTexto.ReadOnly = true;
            //
            // colHabilitadaTexto
            //
            colHabilitadaTexto.DataPropertyName = "HabilitadaTexto";
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHabilitadaTexto.DefaultCellStyle = dataGridViewCellStyle10;
            colHabilitadaTexto.FillWeight = 95F;
            colHabilitadaTexto.HeaderText = "Habilitada";
            colHabilitadaTexto.Name = "colHabilitadaTexto";
            colHabilitadaTexto.ReadOnly = true;
            //
            // colAsignadaTexto
            //
            colAsignadaTexto.DataPropertyName = "AsignadaTexto";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAsignadaTexto.DefaultCellStyle = dataGridViewCellStyle11;
            colAsignadaTexto.FillWeight = 95F;
            colAsignadaTexto.HeaderText = "Asignada";
            colAsignadaTexto.Name = "colAsignadaTexto";
            colAsignadaTexto.ReadOnly = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnConfirmar.BackColor = Color.FromArgb(35, 107, 78);
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(10, 532);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(155, 38);
            btnConfirmar.TabIndex = 17;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelar.BackColor = Color.White;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.ForeColor = Color.FromArgb(60, 75, 68);
            btnCancelar.Location = new Point(175, 532);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(130, 38);
            btnCancelar.TabIndex = 18;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnQuitarItem
            // 
            btnQuitarItem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnQuitarItem.BackColor = Color.White;
            btnQuitarItem.Cursor = Cursors.Hand;
            btnQuitarItem.FlatStyle = FlatStyle.Flat;
            btnQuitarItem.Font = new Font("Segoe UI", 9.5F);
            btnQuitarItem.ForeColor = Color.FromArgb(60, 75, 68);
            btnQuitarItem.Location = new Point(730, 532);
            btnQuitarItem.Name = "btnQuitarItem";
            btnQuitarItem.Size = new Size(140, 38);
            btnQuitarItem.TabIndex = 19;
            btnQuitarItem.Text = "Quitar ítem";
            btnQuitarItem.UseVisualStyleBackColor = false;
            btnQuitarItem.Click += btnQuitarItem_Click;
            // 
            // UcSalidas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(btnQuitarItem);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(dgvAsignaciones);
            Controls.Add(lblPropuestaTitulo);
            Controls.Add(dgvDetallesSalida);
            Controls.Add(panelItem);
            Controls.Add(txtPlaca);
            Controls.Add(lblPlaca);
            Controls.Add(txtConductor);
            Controls.Add(lblConductor);
            Controls.Add(dtpFechaCorte);
            Controls.Add(lblFechaCorte);
            Controls.Add(txtResponsable);
            Controls.Add(lblResponsable);
            Controls.Add(cboLocalDestino);
            Controls.Add(lblLocalDestino);
            Controls.Add(lblConfirmacion);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Name = "UcSalidas";
            Size = new Size(884, 579);
            panelItem.ResumeLayout(false);
            panelItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesSalida).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblConfirmacion;
        private Label lblLocalDestino;
        private ComboBox cboLocalDestino;
        private Label lblResponsable;
        private TextBox txtResponsable;
        private Label lblFechaCorte;
        private DateTimePicker dtpFechaCorte;
        private Label lblConductor;
        private TextBox txtConductor;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private Panel panelItem;
        private Label lblProducto;
        private ComboBox cboProducto;
        private Label lblExistencia;
        private ComboBox cboExistencia;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Button btnGenerarPropuesta;
        private Button btnAgregarProducto;
        private Label lblInfoPropuesta;
        private DataGridView dgvDetallesSalida;
        private Label lblPropuestaTitulo;
        private DataGridView dgvAsignaciones;
        private DataGridViewTextBoxColumn colDescripcionProducto;
        private DataGridViewTextBoxColumn colUnidadControl;
        private DataGridViewTextBoxColumn colCodigoUbicacion;
        private DataGridViewTextBoxColumn colCantidadTexto;
        private DataGridViewTextBoxColumn colCriterioRotacion;
        private DataGridViewTextBoxColumn colGrupoLote;
        private DataGridViewTextBoxColumn colVencimientoTexto;
        private DataGridViewTextBoxColumn colHabilitadaTexto;
        private DataGridViewTextBoxColumn colAsignadaTexto;
        private Button btnConfirmar;
        private Button btnCancelar;
        private Button btnQuitarItem;
    }
}
