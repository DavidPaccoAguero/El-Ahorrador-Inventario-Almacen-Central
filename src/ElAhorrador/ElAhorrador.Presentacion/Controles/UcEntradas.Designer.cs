namespace ElAhorrador.Presentacion.Controles
{
    partial class UcEntradas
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
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblConfirmacion = new Label();
            lblTipo = new Label();
            cboTipoEntrada = new ComboBox();
            lblProveedor = new Label();
            cboProveedor = new ComboBox();
            lblLocalOrigen = new Label();
            cboLocalOrigen = new ComboBox();
            lblFechaCorte = new Label();
            dtpFechaCorte = new DateTimePicker();
            lblConductor = new Label();
            txtConductor = new TextBox();
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            panelRenglon = new Panel();
            lblResumenIncidencia = new Label();
            txtObservacionIncidencia = new TextBox();
            lblObsIncidencia = new Label();
            btnAgregarProducto = new Button();
            dtpVencimiento = new DateTimePicker();
            lblVencimiento = new Label();
            chkVencimientoComprobado = new CheckBox();
            nudAceptada = new NumericUpDown();
            lblAceptada = new Label();
            nudRecibida = new NumericUpDown();
            lblRecibida = new Label();
            nudEsperada = new NumericUpDown();
            lblEsperada = new Label();
            txtLote = new TextBox();
            lblLote = new Label();
            cboExistencia = new ComboBox();
            lblExistencia = new Label();
            cboProducto = new ComboBox();
            lblProducto = new Label();
            dgvDetalles = new DataGridView();
            colRenglon = new DataGridViewTextBoxColumn();
            colDescripcionProducto = new DataGridViewTextBoxColumn();
            colUnidadControl = new DataGridViewTextBoxColumn();
            colCodigoUbicacion = new DataGridViewTextBoxColumn();
            colEsperadaTexto = new DataGridViewTextBoxColumn();
            colRecibidaTexto = new DataGridViewTextBoxColumn();
            colAceptadaTexto = new DataGridViewTextBoxColumn();
            colLoteTexto = new DataGridViewTextBoxColumn();
            colVencimientoTexto = new DataGridViewTextBoxColumn();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            btnQuitarRenglon = new Button();
            panelRenglon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAceptada).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRecibida).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEsperada).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblTitulo.Location = new Point(10, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(253, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar entradas";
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
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9.5F);
            lblTipo.ForeColor = Color.FromArgb(90, 105, 95);
            lblTipo.Location = new Point(10, 70);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(102, 17);
            lblTipo.TabIndex = 3;
            lblTipo.Text = "Tipo de entrada";
            // 
            // cboTipoEntrada
            // 
            cboTipoEntrada.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoEntrada.Font = new Font("Segoe UI", 10F);
            cboTipoEntrada.FormattingEnabled = true;
            cboTipoEntrada.Items.AddRange(new object[] { "Compra a proveedor", "Devolución de local" });
            cboTipoEntrada.Location = new Point(10, 90);
            cboTipoEntrada.Name = "cboTipoEntrada";
            cboTipoEntrada.Size = new Size(185, 25);
            cboTipoEntrada.TabIndex = 4;
            cboTipoEntrada.SelectedIndexChanged += cboTipoEntrada_SelectedIndexChanged;
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Font = new Font("Segoe UI", 9.5F);
            lblProveedor.ForeColor = Color.FromArgb(90, 105, 95);
            lblProveedor.Location = new Point(205, 70);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(69, 17);
            lblProveedor.TabIndex = 5;
            lblProveedor.Text = "Proveedor";
            // 
            // cboProveedor
            // 
            cboProveedor.Font = new Font("Segoe UI", 10F);
            cboProveedor.FormattingEnabled = true;
            cboProveedor.Location = new Point(205, 90);
            cboProveedor.MaxLength = 120;
            cboProveedor.Name = "cboProveedor";
            cboProveedor.Size = new Size(240, 25);
            cboProveedor.TabIndex = 6;
            // 
            // lblLocalOrigen
            // 
            lblLocalOrigen.AutoSize = true;
            lblLocalOrigen.Font = new Font("Segoe UI", 9.5F);
            lblLocalOrigen.ForeColor = Color.FromArgb(90, 105, 95);
            lblLocalOrigen.Location = new Point(455, 70);
            lblLocalOrigen.Name = "lblLocalOrigen";
            lblLocalOrigen.Size = new Size(99, 17);
            lblLocalOrigen.TabIndex = 7;
            lblLocalOrigen.Text = "Local de origen";
            // 
            // cboLocalOrigen
            // 
            cboLocalOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocalOrigen.Enabled = false;
            cboLocalOrigen.Font = new Font("Segoe UI", 10F);
            cboLocalOrigen.FormattingEnabled = true;
            cboLocalOrigen.Location = new Point(455, 90);
            cboLocalOrigen.Name = "cboLocalOrigen";
            cboLocalOrigen.Size = new Size(220, 25);
            cboLocalOrigen.TabIndex = 8;
            // 
            // lblFechaCorte
            // 
            lblFechaCorte.AutoSize = true;
            lblFechaCorte.Font = new Font("Segoe UI", 9.5F);
            lblFechaCorte.ForeColor = Color.FromArgb(90, 105, 95);
            lblFechaCorte.Location = new Point(685, 70);
            lblFechaCorte.Name = "lblFechaCorte";
            lblFechaCorte.Size = new Size(94, 17);
            lblFechaCorte.TabIndex = 9;
            lblFechaCorte.Text = "Fecha de corte";
            // 
            // dtpFechaCorte
            // 
            dtpFechaCorte.Font = new Font("Segoe UI", 10F);
            dtpFechaCorte.Enabled = false;
            dtpFechaCorte.Format = DateTimePickerFormat.Short;
            dtpFechaCorte.Location = new Point(685, 90);
            dtpFechaCorte.Name = "dtpFechaCorte";
            dtpFechaCorte.Size = new Size(185, 25);
            dtpFechaCorte.TabIndex = 10;
            // 
            // lblConductor
            // 
            lblConductor.AutoSize = true;
            lblConductor.Font = new Font("Segoe UI", 9.5F);
            lblConductor.ForeColor = Color.FromArgb(90, 105, 95);
            lblConductor.Location = new Point(10, 124);
            lblConductor.Name = "lblConductor";
            lblConductor.Size = new Size(69, 17);
            lblConductor.TabIndex = 11;
            lblConductor.Text = "Conductor";
            // 
            // txtConductor
            // 
            txtConductor.Font = new Font("Segoe UI", 10F);
            txtConductor.Location = new Point(10, 144);
            txtConductor.MaxLength = 120;
            txtConductor.Name = "txtConductor";
            txtConductor.Size = new Size(260, 25);
            txtConductor.TabIndex = 12;
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI", 9.5F);
            lblPlaca.ForeColor = Color.FromArgb(90, 105, 95);
            lblPlaca.Location = new Point(280, 124);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(38, 17);
            lblPlaca.TabIndex = 13;
            lblPlaca.Text = "Placa";
            // 
            // txtPlaca
            // 
            txtPlaca.CharacterCasing = CharacterCasing.Upper;
            txtPlaca.Font = new Font("Segoe UI", 10F);
            txtPlaca.Location = new Point(280, 144);
            txtPlaca.MaxLength = 15;
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(150, 25);
            txtPlaca.TabIndex = 14;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI", 9.5F);
            lblObservaciones.ForeColor = Color.FromArgb(90, 105, 95);
            lblObservaciones.Location = new Point(440, 124);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(94, 17);
            lblObservaciones.TabIndex = 15;
            lblObservaciones.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtObservaciones.Font = new Font("Segoe UI", 10F);
            txtObservaciones.Location = new Point(440, 144);
            txtObservaciones.MaxLength = 300;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(430, 25);
            txtObservaciones.TabIndex = 16;
            // 
            // panelRenglon
            // 
            panelRenglon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelRenglon.BackColor = Color.White;
            panelRenglon.Controls.Add(lblResumenIncidencia);
            panelRenglon.Controls.Add(txtObservacionIncidencia);
            panelRenglon.Controls.Add(lblObsIncidencia);
            panelRenglon.Controls.Add(btnAgregarProducto);
            panelRenglon.Controls.Add(dtpVencimiento);
            panelRenglon.Controls.Add(lblVencimiento);
            panelRenglon.Controls.Add(chkVencimientoComprobado);
            panelRenglon.Controls.Add(nudAceptada);
            panelRenglon.Controls.Add(lblAceptada);
            panelRenglon.Controls.Add(nudRecibida);
            panelRenglon.Controls.Add(lblRecibida);
            panelRenglon.Controls.Add(nudEsperada);
            panelRenglon.Controls.Add(lblEsperada);
            panelRenglon.Controls.Add(txtLote);
            panelRenglon.Controls.Add(lblLote);
            panelRenglon.Controls.Add(cboExistencia);
            panelRenglon.Controls.Add(lblExistencia);
            panelRenglon.Controls.Add(cboProducto);
            panelRenglon.Controls.Add(lblProducto);
            panelRenglon.Location = new Point(10, 182);
            panelRenglon.Name = "panelRenglon";
            panelRenglon.Size = new Size(860, 176);
            panelRenglon.TabIndex = 17;
            // 
            // lblResumenIncidencia
            // 
            lblResumenIncidencia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblResumenIncidencia.Font = new Font("Segoe UI", 9.5F);
            lblResumenIncidencia.ForeColor = Color.FromArgb(180, 85, 20);
            lblResumenIncidencia.Location = new Point(518, 141);
            lblResumenIncidencia.Name = "lblResumenIncidencia";
            lblResumenIncidencia.Size = new Size(328, 22);
            lblResumenIncidencia.TabIndex = 18;
            lblResumenIncidencia.Text = "Verificación física: conforme.";
            // 
            // txtObservacionIncidencia
            // 
            txtObservacionIncidencia.Font = new Font("Segoe UI", 10F);
            txtObservacionIncidencia.Location = new Point(14, 138);
            txtObservacionIncidencia.MaxLength = 300;
            txtObservacionIncidencia.Name = "txtObservacionIncidencia";
            txtObservacionIncidencia.Size = new Size(490, 25);
            txtObservacionIncidencia.TabIndex = 17;
            // 
            // lblObsIncidencia
            // 
            lblObsIncidencia.AutoSize = true;
            lblObsIncidencia.Font = new Font("Segoe UI", 9.5F);
            lblObsIncidencia.ForeColor = Color.FromArgb(90, 105, 95);
            lblObsIncidencia.Location = new Point(14, 118);
            lblObsIncidencia.Name = "lblObsIncidencia";
            lblObsIncidencia.Size = new Size(175, 17);
            lblObsIncidencia.TabIndex = 16;
            lblObsIncidencia.Text = "Observación de la recepción";
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAgregarProducto.BackColor = Color.White;
            btnAgregarProducto.Cursor = Cursors.Hand;
            btnAgregarProducto.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnAgregarProducto.FlatStyle = FlatStyle.Flat;
            btnAgregarProducto.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAgregarProducto.ForeColor = Color.FromArgb(35, 107, 78);
            btnAgregarProducto.Location = new Point(704, 80);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(142, 32);
            btnAgregarProducto.TabIndex = 15;
            btnAgregarProducto.Text = "+ Agregar producto";
            btnAgregarProducto.UseVisualStyleBackColor = false;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // dtpVencimiento
            // 
            dtpVencimiento.Font = new Font("Segoe UI", 10F);
            dtpVencimiento.Format = DateTimePickerFormat.Short;
            dtpVencimiento.Location = new Point(568, 84);
            dtpVencimiento.Name = "dtpVencimiento";
            dtpVencimiento.Size = new Size(125, 25);
            dtpVencimiento.TabIndex = 14;
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Font = new Font("Segoe UI", 9.5F);
            lblVencimiento.ForeColor = Color.FromArgb(90, 105, 95);
            lblVencimiento.Location = new Point(568, 64);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Size = new Size(78, 17);
            lblVencimiento.TabIndex = 13;
            lblVencimiento.Text = "Vencimiento";
            // 
            // chkVencimientoComprobado
            // 
            chkVencimientoComprobado.AutoSize = true;
            chkVencimientoComprobado.Checked = true;
            chkVencimientoComprobado.CheckState = CheckState.Checked;
            chkVencimientoComprobado.Font = new Font("Segoe UI", 9.5F);
            chkVencimientoComprobado.ForeColor = Color.FromArgb(90, 105, 95);
            chkVencimientoComprobado.Location = new Point(380, 86);
            chkVencimientoComprobado.Name = "chkVencimientoComprobado";
            chkVencimientoComprobado.Size = new Size(178, 21);
            chkVencimientoComprobado.TabIndex = 12;
            chkVencimientoComprobado.Text = "Vencimiento comprobado";
            chkVencimientoComprobado.UseVisualStyleBackColor = true;
            chkVencimientoComprobado.CheckedChanged += chkVencimientoComprobado_CheckedChanged;
            // 
            // nudAceptada
            // 
            nudAceptada.Font = new Font("Segoe UI", 10F);
            nudAceptada.Location = new Point(258, 84);
            nudAceptada.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudAceptada.Name = "nudAceptada";
            nudAceptada.Size = new Size(110, 25);
            nudAceptada.TabIndex = 11;
            nudAceptada.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudAceptada.ValueChanged += Cantidades_ValueChanged;
            // 
            // lblAceptada
            // 
            lblAceptada.AutoSize = true;
            lblAceptada.Font = new Font("Segoe UI", 9.5F);
            lblAceptada.ForeColor = Color.FromArgb(90, 105, 95);
            lblAceptada.Location = new Point(258, 64);
            lblAceptada.Name = "lblAceptada";
            lblAceptada.Size = new Size(63, 17);
            lblAceptada.TabIndex = 10;
            lblAceptada.Text = "Aceptada";
            // 
            // nudRecibida
            // 
            nudRecibida.Font = new Font("Segoe UI", 10F);
            nudRecibida.Location = new Point(136, 84);
            nudRecibida.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudRecibida.Minimum = 0m;
            nudRecibida.Name = "nudRecibida";
            nudRecibida.Size = new Size(110, 25);
            nudRecibida.TabIndex = 9;
            nudRecibida.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudRecibida.ValueChanged += Cantidades_ValueChanged;
            // 
            // lblRecibida
            // 
            lblRecibida.AutoSize = true;
            lblRecibida.Font = new Font("Segoe UI", 9.5F);
            lblRecibida.ForeColor = Color.FromArgb(90, 105, 95);
            lblRecibida.Location = new Point(136, 64);
            lblRecibida.Name = "lblRecibida";
            lblRecibida.Size = new Size(58, 17);
            lblRecibida.TabIndex = 8;
            lblRecibida.Text = "Recibida";
            // 
            // nudEsperada
            // 
            nudEsperada.Font = new Font("Segoe UI", 10F);
            nudEsperada.Location = new Point(14, 84);
            nudEsperada.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudEsperada.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudEsperada.Name = "nudEsperada";
            nudEsperada.Size = new Size(110, 25);
            nudEsperada.TabIndex = 7;
            nudEsperada.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudEsperada.ValueChanged += Cantidades_ValueChanged;
            // 
            // lblEsperada
            // 
            lblEsperada.AutoSize = true;
            lblEsperada.Font = new Font("Segoe UI", 9.5F);
            lblEsperada.ForeColor = Color.FromArgb(90, 105, 95);
            lblEsperada.Location = new Point(14, 64);
            lblEsperada.Name = "lblEsperada";
            lblEsperada.Size = new Size(63, 17);
            lblEsperada.TabIndex = 6;
            lblEsperada.Text = "Esperada";
            // 
            // txtLote
            // 
            txtLote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLote.Font = new Font("Segoe UI", 10F);
            txtLote.Location = new Point(638, 30);
            txtLote.MaxLength = 60;
            txtLote.Name = "txtLote";
            txtLote.Size = new Size(208, 25);
            txtLote.TabIndex = 5;
            // 
            // lblLote
            // 
            lblLote.AutoSize = true;
            lblLote.Font = new Font("Segoe UI", 9.5F);
            lblLote.ForeColor = Color.FromArgb(90, 105, 95);
            lblLote.Location = new Point(638, 10);
            lblLote.Name = "lblLote";
            lblLote.Size = new Size(191, 17);
            lblLote.TabIndex = 4;
            lblLote.Text = "Lote (vacío genera lote interno)";
            // 
            // cboExistencia
            // 
            cboExistencia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExistencia.Font = new Font("Segoe UI", 10F);
            cboExistencia.FormattingEnabled = true;
            cboExistencia.Location = new Point(316, 30);
            cboExistencia.Name = "cboExistencia";
            cboExistencia.Size = new Size(310, 25);
            cboExistencia.TabIndex = 3;
            cboExistencia.SelectedIndexChanged += cboExistencia_SelectedIndexChanged;
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Font = new Font("Segoe UI", 9.5F);
            lblExistencia.ForeColor = Color.FromArgb(90, 105, 95);
            lblExistencia.Location = new Point(316, 10);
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
            cboProducto.Size = new Size(290, 25);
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
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.BackgroundColor = Color.White;
            dgvDetalles.BorderStyle = BorderStyle.None;
            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvDetalles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDetalles.ColumnHeadersHeight = 36;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Columns.AddRange(new DataGridViewColumn[] { colRenglon, colDescripcionProducto, colUnidadControl, colCodigoUbicacion, colEsperadaTexto, colRecibidaTexto, colAceptadaTexto, colLoteTexto, colVencimientoTexto });
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 60, 52);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 245, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 77, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvDetalles.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDetalles.EnableHeadersVisualStyles = false;
            dgvDetalles.Font = new Font("Segoe UI", 10F);
            dgvDetalles.GridColor = Color.FromArgb(234, 238, 236);
            dgvDetalles.Location = new Point(10, 368);
            dgvDetalles.MultiSelect = false;
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.RowTemplate.Height = 34;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(860, 152);
            dgvDetalles.TabIndex = 18;
            //
            // colRenglon
            //
            colRenglon.DataPropertyName = "Renglon";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRenglon.DefaultCellStyle = dataGridViewCellStyle3;
            colRenglon.FillWeight = 35F;
            colRenglon.HeaderText = "#";
            colRenglon.Name = "colRenglon";
            colRenglon.ReadOnly = true;
            //
            // colDescripcionProducto
            //
            colDescripcionProducto.DataPropertyName = "DescripcionProducto";
            colDescripcionProducto.FillWeight = 160F;
            colDescripcionProducto.HeaderText = "Producto";
            colDescripcionProducto.Name = "colDescripcionProducto";
            colDescripcionProducto.ReadOnly = true;
            //
            // colUnidadControl
            //
            colUnidadControl.DataPropertyName = "UnidadControl";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colUnidadControl.DefaultCellStyle = dataGridViewCellStyle4;
            colUnidadControl.FillWeight = 65F;
            colUnidadControl.HeaderText = "Unidad";
            colUnidadControl.Name = "colUnidadControl";
            colUnidadControl.ReadOnly = true;
            //
            // colCodigoUbicacion
            //
            colCodigoUbicacion.DataPropertyName = "CodigoUbicacion";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCodigoUbicacion.DefaultCellStyle = dataGridViewCellStyle5;
            colCodigoUbicacion.FillWeight = 75F;
            colCodigoUbicacion.HeaderText = "Ubicación";
            colCodigoUbicacion.Name = "colCodigoUbicacion";
            colCodigoUbicacion.ReadOnly = true;
            //
            // colEsperadaTexto
            //
            colEsperadaTexto.DataPropertyName = "EsperadaTexto";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            colEsperadaTexto.DefaultCellStyle = dataGridViewCellStyle6;
            colEsperadaTexto.FillWeight = 65F;
            colEsperadaTexto.HeaderText = "Esperada";
            colEsperadaTexto.Name = "colEsperadaTexto";
            colEsperadaTexto.ReadOnly = true;
            //
            // colRecibidaTexto
            //
            colRecibidaTexto.DataPropertyName = "RecibidaTexto";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            colRecibidaTexto.DefaultCellStyle = dataGridViewCellStyle7;
            colRecibidaTexto.FillWeight = 65F;
            colRecibidaTexto.HeaderText = "Recibida";
            colRecibidaTexto.Name = "colRecibidaTexto";
            colRecibidaTexto.ReadOnly = true;
            //
            // colAceptadaTexto
            //
            colAceptadaTexto.DataPropertyName = "AceptadaTexto";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAceptadaTexto.DefaultCellStyle = dataGridViewCellStyle8;
            colAceptadaTexto.FillWeight = 65F;
            colAceptadaTexto.HeaderText = "Aceptada";
            colAceptadaTexto.Name = "colAceptadaTexto";
            colAceptadaTexto.ReadOnly = true;
            //
            // colLoteTexto
            //
            colLoteTexto.DataPropertyName = "LoteTexto";
            colLoteTexto.FillWeight = 85F;
            colLoteTexto.HeaderText = "Lote";
            colLoteTexto.Name = "colLoteTexto";
            colLoteTexto.ReadOnly = true;
            //
            // colVencimientoTexto
            //
            colVencimientoTexto.DataPropertyName = "VencimientoTexto";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colVencimientoTexto.DefaultCellStyle = dataGridViewCellStyle9;
            colVencimientoTexto.FillWeight = 85F;
            colVencimientoTexto.HeaderText = "Vencimiento";
            colVencimientoTexto.Name = "colVencimientoTexto";
            colVencimientoTexto.ReadOnly = true;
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
            btnConfirmar.Location = new Point(10, 530);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(155, 38);
            btnConfirmar.TabIndex = 19;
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
            btnCancelar.Location = new Point(175, 530);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(130, 38);
            btnCancelar.TabIndex = 20;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnQuitarRenglon
            // 
            btnQuitarRenglon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnQuitarRenglon.BackColor = Color.White;
            btnQuitarRenglon.Cursor = Cursors.Hand;
            btnQuitarRenglon.FlatStyle = FlatStyle.Flat;
            btnQuitarRenglon.Font = new Font("Segoe UI", 9.5F);
            btnQuitarRenglon.ForeColor = Color.FromArgb(60, 75, 68);
            btnQuitarRenglon.Location = new Point(730, 530);
            btnQuitarRenglon.Name = "btnQuitarRenglon";
            btnQuitarRenglon.Size = new Size(140, 38);
            btnQuitarRenglon.TabIndex = 21;
            btnQuitarRenglon.Text = "Quitar renglón";
            btnQuitarRenglon.UseVisualStyleBackColor = false;
            btnQuitarRenglon.Click += btnQuitarRenglon_Click;
            // 
            // UcEntradas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(btnQuitarRenglon);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(dgvDetalles);
            Controls.Add(panelRenglon);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(txtPlaca);
            Controls.Add(lblPlaca);
            Controls.Add(txtConductor);
            Controls.Add(lblConductor);
            Controls.Add(dtpFechaCorte);
            Controls.Add(lblFechaCorte);
            Controls.Add(cboLocalOrigen);
            Controls.Add(lblLocalOrigen);
            Controls.Add(cboProveedor);
            Controls.Add(lblProveedor);
            Controls.Add(cboTipoEntrada);
            Controls.Add(lblTipo);
            Controls.Add(lblConfirmacion);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Name = "UcEntradas";
            Size = new Size(884, 579);
            panelRenglon.ResumeLayout(false);
            panelRenglon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAceptada).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRecibida).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEsperada).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblConfirmacion;
        private Label lblTipo;
        private ComboBox cboTipoEntrada;
        private Label lblProveedor;
        private ComboBox cboProveedor;
        private Label lblLocalOrigen;
        private ComboBox cboLocalOrigen;
        private Label lblFechaCorte;
        private DateTimePicker dtpFechaCorte;
        private Label lblConductor;
        private TextBox txtConductor;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Panel panelRenglon;
        private Label lblProducto;
        private ComboBox cboProducto;
        private Label lblExistencia;
        private ComboBox cboExistencia;
        private Label lblLote;
        private TextBox txtLote;
        private Label lblEsperada;
        private NumericUpDown nudEsperada;
        private Label lblRecibida;
        private NumericUpDown nudRecibida;
        private Label lblAceptada;
        private NumericUpDown nudAceptada;
        private CheckBox chkVencimientoComprobado;
        private Label lblVencimiento;
        private DateTimePicker dtpVencimiento;
        private Button btnAgregarProducto;
        private Label lblObsIncidencia;
        private TextBox txtObservacionIncidencia;
        private Label lblResumenIncidencia;
        private DataGridView dgvDetalles;
        private DataGridViewTextBoxColumn colRenglon;
        private DataGridViewTextBoxColumn colDescripcionProducto;
        private DataGridViewTextBoxColumn colUnidadControl;
        private DataGridViewTextBoxColumn colCodigoUbicacion;
        private DataGridViewTextBoxColumn colEsperadaTexto;
        private DataGridViewTextBoxColumn colRecibidaTexto;
        private DataGridViewTextBoxColumn colAceptadaTexto;
        private DataGridViewTextBoxColumn colLoteTexto;
        private DataGridViewTextBoxColumn colVencimientoTexto;
        private Button btnConfirmar;
        private Button btnCancelar;
        private Button btnQuitarRenglon;
    }
}
