namespace ElAhorrador.Presentacion.Controles
{
    partial class UcStock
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
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblFiltroProd = new Label();
            cboFiltroProducto = new ComboBox();
            lblFiltroUbi = new Label();
            cboFiltroUbicacion = new ComboBox();
            lblFechaCorte = new Label();
            dtpFechaCorte = new DateTimePicker();
            chkSoloConSaldo = new CheckBox();
            btnConsultar = new Button();
            dgvExistencias = new DataGridView();
            colProducto = new DataGridViewTextBoxColumn();
            colUnidad = new DataGridViewTextBoxColumn();
            colUbicacion = new DataGridViewTextBoxColumn();
            colRegistrada = new DataGridViewTextBoxColumn();
            colHabilitada = new DataGridViewTextBoxColumn();
            lblGruposTitulo = new Label();
            panelPaginacion = new FlowLayoutPanel();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            lblPagina = new Label();
            dgvGrupos = new DataGridView();
            colGrupoLote = new DataGridViewTextBoxColumn();
            colRecepcion = new DataGridViewTextBoxColumn();
            colVencimiento = new DataGridViewTextBoxColumn();
            colVerificacion = new DataGridViewTextBoxColumn();
            colCantidadGrupo = new DataGridViewTextBoxColumn();
            colCondicionDespacho = new DataGridViewTextBoxColumn();
            panelEquivalencia = new Panel();
            lblResultadoEq = new Label();
            btnVerEquivalencia = new Button();
            cboUnidadDestino = new ComboBox();
            lblDestEq = new Label();
            cboUnidadOrigen = new ComboBox();
            lblOrigEq = new Label();
            nudCantidadEq = new NumericUpDown();
            lblCantEq = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvExistencias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGrupos).BeginInit();
            panelPaginacion.SuspendLayout();
            panelEquivalencia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEq).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblTitulo.Location = new Point(10, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(211, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Consultar stock";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.FromArgb(90, 105, 95);
            lblSubtitulo.Location = new Point(12, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(106, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Datos del registro";
            // 
            // lblFiltroProd
            // 
            lblFiltroProd.AutoSize = true;
            lblFiltroProd.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblFiltroProd.ForeColor = Color.FromArgb(90, 105, 95);
            lblFiltroProd.Location = new Point(10, 70);
            lblFiltroProd.Name = "lblFiltroProd";
            lblFiltroProd.Size = new Size(59, 17);
            lblFiltroProd.TabIndex = 2;
            lblFiltroProd.Text = "Producto";
            // 
            // cboFiltroProducto
            // 
            cboFiltroProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroProducto.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cboFiltroProducto.FormattingEnabled = true;
            cboFiltroProducto.Location = new Point(10, 90);
            cboFiltroProducto.Name = "cboFiltroProducto";
            cboFiltroProducto.Size = new Size(240, 25);
            cboFiltroProducto.TabIndex = 3;
            // 
            // lblFiltroUbi
            // 
            lblFiltroUbi.AutoSize = true;
            lblFiltroUbi.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblFiltroUbi.ForeColor = Color.FromArgb(90, 105, 95);
            lblFiltroUbi.Location = new Point(260, 70);
            lblFiltroUbi.Name = "lblFiltroUbi";
            lblFiltroUbi.Size = new Size(63, 17);
            lblFiltroUbi.TabIndex = 4;
            lblFiltroUbi.Text = "Ubicación";
            // 
            // cboFiltroUbicacion
            // 
            cboFiltroUbicacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroUbicacion.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cboFiltroUbicacion.FormattingEnabled = true;
            cboFiltroUbicacion.Location = new Point(260, 90);
            cboFiltroUbicacion.Name = "cboFiltroUbicacion";
            cboFiltroUbicacion.Size = new Size(210, 25);
            cboFiltroUbicacion.TabIndex = 5;
            // 
            // lblFechaCorte
            // 
            lblFechaCorte.AutoSize = true;
            lblFechaCorte.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblFechaCorte.ForeColor = Color.FromArgb(90, 105, 95);
            lblFechaCorte.Location = new Point(480, 70);
            lblFechaCorte.Name = "lblFechaCorte";
            lblFechaCorte.Size = new Size(92, 17);
            lblFechaCorte.TabIndex = 6;
            lblFechaCorte.Text = "Fecha de corte";
            // 
            // dtpFechaCorte
            // 
            dtpFechaCorte.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dtpFechaCorte.Format = DateTimePickerFormat.Short;
            dtpFechaCorte.Location = new Point(480, 90);
            dtpFechaCorte.Name = "dtpFechaCorte";
            dtpFechaCorte.Size = new Size(125, 25);
            dtpFechaCorte.TabIndex = 7;
            // 
            // chkSoloConSaldo
            // 
            chkSoloConSaldo.AutoSize = true;
            chkSoloConSaldo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkSoloConSaldo.ForeColor = Color.FromArgb(90, 105, 95);
            chkSoloConSaldo.Location = new Point(615, 93);
            chkSoloConSaldo.Name = "chkSoloConSaldo";
            chkSoloConSaldo.Size = new Size(112, 21);
            chkSoloConSaldo.TabIndex = 8;
            chkSoloConSaldo.Text = "Solo con saldo";
            chkSoloConSaldo.UseVisualStyleBackColor = true;
            chkSoloConSaldo.CheckedChanged += chkSoloConSaldo_CheckedChanged;
            // 
            // btnConsultar
            // 
            btnConsultar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConsultar.BackColor = Color.FromArgb(35, 107, 78);
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatAppearance.BorderSize = 0;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Location = new Point(735, 86);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(135, 32);
            btnConsultar.TabIndex = 9;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // dgvExistencias
            // 
            dgvExistencias.AllowUserToAddRows = false;
            dgvExistencias.AllowUserToDeleteRows = false;
            dgvExistencias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvExistencias.AutoGenerateColumns = false;
            dgvExistencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExistencias.BackgroundColor = Color.White;
            dgvExistencias.BorderStyle = BorderStyle.None;
            dgvExistencias.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvExistencias.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(30, 45, 38);
            dgvExistencias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvExistencias.ColumnHeadersHeight = 36;
            dgvExistencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExistencias.Columns.AddRange(colProducto, colUnidad, colUbicacion, colRegistrada, colHabilitada);
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 60, 52);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 245, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 77, 59);
            dgvExistencias.DefaultCellStyle = dataGridViewCellStyle2;
            dgvExistencias.EnableHeadersVisualStyles = false;
            dgvExistencias.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvExistencias.GridColor = Color.FromArgb(234, 238, 236);
            dgvExistencias.Location = new Point(10, 130);
            dgvExistencias.MultiSelect = false;
            dgvExistencias.Name = "dgvExistencias";
            dgvExistencias.ReadOnly = true;
            dgvExistencias.RowHeadersVisible = false;
            dgvExistencias.RowTemplate.Height = 34;
            dgvExistencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExistencias.Size = new Size(860, 165);
            dgvExistencias.TabIndex = 10;
            dgvExistencias.SelectionChanged += dgvExistencias_SelectionChanged;
            //
            // colProducto
            //
            colProducto.DataPropertyName = "NombreProducto";
            colProducto.FillWeight = 210F;
            colProducto.HeaderText = "Producto";
            colProducto.Name = "colProducto";
            colProducto.ReadOnly = true;
            //
            // colUnidad
            //
            colUnidad.DataPropertyName = "UnidadControl";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colUnidad.DefaultCellStyle = dataGridViewCellStyle3;
            colUnidad.FillWeight = 85F;
            colUnidad.HeaderText = "Unidad";
            colUnidad.Name = "colUnidad";
            colUnidad.ReadOnly = true;
            //
            // colUbicacion
            //
            colUbicacion.DataPropertyName = "CodigoUbicacion";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colUbicacion.DefaultCellStyle = dataGridViewCellStyle4;
            colUbicacion.FillWeight = 90F;
            colUbicacion.HeaderText = "Ubicación";
            colUbicacion.Name = "colUbicacion";
            colUbicacion.ReadOnly = true;
            //
            // colRegistrada
            //
            colRegistrada.DataPropertyName = "RegistradaTexto";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            colRegistrada.DefaultCellStyle = dataGridViewCellStyle5;
            colRegistrada.FillWeight = 90F;
            colRegistrada.HeaderText = "Registrada";
            colRegistrada.Name = "colRegistrada";
            colRegistrada.ReadOnly = true;
            //
            // colHabilitada
            //
            colHabilitada.DataPropertyName = "HabilitadaTexto";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHabilitada.DefaultCellStyle = dataGridViewCellStyle6;
            colHabilitada.FillWeight = 90F;
            colHabilitada.HeaderText = "Habilitada";
            colHabilitada.Name = "colHabilitada";
            colHabilitada.ReadOnly = true;
            // 
            // lblGruposTitulo
            // 
            lblGruposTitulo.AutoSize = true;
            lblGruposTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGruposTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblGruposTitulo.Location = new Point(10, 305);
            lblGruposTitulo.Name = "lblGruposTitulo";
            lblGruposTitulo.Size = new Size(138, 25);
            lblGruposTitulo.TabIndex = 11;
            lblGruposTitulo.Text = "Grupos · unidad";
            //
            // panelPaginacion
            //
            panelPaginacion.AutoSize = true;
            panelPaginacion.Controls.Add(btnAnterior);
            panelPaginacion.Controls.Add(btnSiguiente);
            panelPaginacion.Controls.Add(lblPagina);
            panelPaginacion.Location = new Point(280, 299);
            panelPaginacion.Name = "panelPaginacion";
            panelPaginacion.Size = new Size(260, 29);
            panelPaginacion.TabIndex = 12;
            panelPaginacion.WrapContents = false;
            //
            // btnAnterior
            //
            btnAnterior.AutoSize = true;
            btnAnterior.Enabled = false;
            btnAnterior.Location = new Point(3, 3);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(75, 23);
            btnAnterior.TabIndex = 0;
            btnAnterior.Text = "Anterior";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            //
            // btnSiguiente
            //
            btnSiguiente.AutoSize = true;
            btnSiguiente.Enabled = false;
            btnSiguiente.Location = new Point(84, 3);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(75, 23);
            btnSiguiente.TabIndex = 1;
            btnSiguiente.Text = "Siguiente";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            //
            // lblPagina
            //
            lblPagina.AutoSize = true;
            lblPagina.Location = new Point(170, 7);
            lblPagina.Margin = new Padding(8, 7, 0, 0);
            lblPagina.Name = "lblPagina";
            lblPagina.Size = new Size(90, 15);
            lblPagina.TabIndex = 2;
            lblPagina.Text = "Página 1 de 1";
            // 
            // dgvGrupos
            // 
            dgvGrupos.AllowUserToAddRows = false;
            dgvGrupos.AllowUserToDeleteRows = false;
            dgvGrupos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGrupos.AutoGenerateColumns = false;
            dgvGrupos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGrupos.BackgroundColor = Color.White;
            dgvGrupos.BorderStyle = BorderStyle.None;
            dgvGrupos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGrupos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(30, 45, 38);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(232, 240, 235);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(30, 45, 38);
            dgvGrupos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvGrupos.ColumnHeadersHeight = 36;
            dgvGrupos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrupos.Columns.AddRange(colGrupoLote, colRecepcion, colVencimiento, colVerificacion, colCantidadGrupo, colCondicionDespacho);
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(45, 60, 52);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(238, 245, 241);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(24, 77, 59);
            dgvGrupos.DefaultCellStyle = dataGridViewCellStyle8;
            dgvGrupos.EnableHeadersVisualStyles = false;
            dgvGrupos.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvGrupos.GridColor = Color.FromArgb(234, 238, 236);
            dgvGrupos.Location = new Point(10, 336);
            dgvGrupos.MultiSelect = false;
            dgvGrupos.Name = "dgvGrupos";
            dgvGrupos.ReadOnly = true;
            dgvGrupos.RowHeadersVisible = false;
            dgvGrupos.RowTemplate.Height = 34;
            dgvGrupos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGrupos.Size = new Size(860, 155);
            dgvGrupos.TabIndex = 13;
            //
            // colGrupoLote
            //
            colGrupoLote.DataPropertyName = "GrupoLote";
            colGrupoLote.FillWeight = 130F;
            colGrupoLote.HeaderText = "Grupo / lote";
            colGrupoLote.Name = "colGrupoLote";
            colGrupoLote.ReadOnly = true;
            //
            // colRecepcion
            //
            colRecepcion.DataPropertyName = "RecepcionTexto";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRecepcion.DefaultCellStyle = dataGridViewCellStyle9;
            colRecepcion.FillWeight = 90F;
            colRecepcion.HeaderText = "Recepción";
            colRecepcion.Name = "colRecepcion";
            colRecepcion.ReadOnly = true;
            //
            // colVencimiento
            //
            colVencimiento.DataPropertyName = "VencimientoTexto";
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colVencimiento.DefaultCellStyle = dataGridViewCellStyle10;
            colVencimiento.FillWeight = 95F;
            colVencimiento.HeaderText = "Vencimiento";
            colVencimiento.Name = "colVencimiento";
            colVencimiento.ReadOnly = true;
            //
            // colVerificacion
            //
            colVerificacion.DataPropertyName = "VerificacionTexto";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colVerificacion.DefaultCellStyle = dataGridViewCellStyle11;
            colVerificacion.FillWeight = 95F;
            colVerificacion.HeaderText = "Verificación";
            colVerificacion.Name = "colVerificacion";
            colVerificacion.ReadOnly = true;
            //
            // colCantidadGrupo
            //
            colCantidadGrupo.DataPropertyName = "CantidadTexto";
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCantidadGrupo.DefaultCellStyle = dataGridViewCellStyle12;
            colCantidadGrupo.FillWeight = 80F;
            colCantidadGrupo.HeaderText = "Cantidad";
            colCantidadGrupo.Name = "colCantidadGrupo";
            colCantidadGrupo.ReadOnly = true;
            //
            // colCondicionDespacho
            //
            colCondicionDespacho.DataPropertyName = "CondicionDespacho";
            colCondicionDespacho.FillWeight = 155F;
            colCondicionDespacho.HeaderText = "Condición";
            colCondicionDespacho.Name = "colCondicionDespacho";
            colCondicionDespacho.ReadOnly = true;
            // 
            // panelEquivalencia
            // 
            panelEquivalencia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelEquivalencia.BackColor = Color.White;
            panelEquivalencia.Controls.Add(lblResultadoEq);
            panelEquivalencia.Controls.Add(btnVerEquivalencia);
            panelEquivalencia.Controls.Add(cboUnidadDestino);
            panelEquivalencia.Controls.Add(lblDestEq);
            panelEquivalencia.Controls.Add(cboUnidadOrigen);
            panelEquivalencia.Controls.Add(lblOrigEq);
            panelEquivalencia.Controls.Add(nudCantidadEq);
            panelEquivalencia.Controls.Add(lblCantEq);
            panelEquivalencia.Location = new Point(10, 502);
            panelEquivalencia.Name = "panelEquivalencia";
            panelEquivalencia.Size = new Size(860, 68);
            panelEquivalencia.TabIndex = 14;
            // 
            // lblCantEq
            // 
            lblCantEq.AutoSize = true;
            lblCantEq.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblCantEq.ForeColor = Color.FromArgb(90, 105, 95);
            lblCantEq.Location = new Point(14, 10);
            lblCantEq.Name = "lblCantEq";
            lblCantEq.Size = new Size(55, 15);
            lblCantEq.TabIndex = 0;
            lblCantEq.Text = "Cantidad";
            // 
            // nudCantidadEq
            // 
            nudCantidadEq.DecimalPlaces = 3;
            nudCantidadEq.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            nudCantidadEq.Location = new Point(14, 29);
            nudCantidadEq.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudCantidadEq.Name = "nudCantidadEq";
            nudCantidadEq.Size = new Size(95, 25);
            nudCantidadEq.TabIndex = 1;
            nudCantidadEq.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblOrigEq
            // 
            lblOrigEq.AutoSize = true;
            lblOrigEq.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblOrigEq.ForeColor = Color.FromArgb(90, 105, 95);
            lblOrigEq.Location = new Point(120, 10);
            lblOrigEq.Name = "lblOrigEq";
            lblOrigEq.Size = new Size(84, 15);
            lblOrigEq.TabIndex = 2;
            lblOrigEq.Text = "Unidad origen";
            // 
            // cboUnidadOrigen
            // 
            cboUnidadOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnidadOrigen.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cboUnidadOrigen.FormattingEnabled = true;
            cboUnidadOrigen.Location = new Point(120, 29);
            cboUnidadOrigen.Name = "cboUnidadOrigen";
            cboUnidadOrigen.Size = new Size(135, 25);
            cboUnidadOrigen.TabIndex = 3;
            // 
            // lblDestEq
            // 
            lblDestEq.AutoSize = true;
            lblDestEq.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblDestEq.ForeColor = Color.FromArgb(90, 105, 95);
            lblDestEq.Location = new Point(265, 10);
            lblDestEq.Name = "lblDestEq";
            lblDestEq.Size = new Size(88, 15);
            lblDestEq.TabIndex = 4;
            lblDestEq.Text = "Unidad destino";
            // 
            // cboUnidadDestino
            // 
            cboUnidadDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnidadDestino.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cboUnidadDestino.FormattingEnabled = true;
            cboUnidadDestino.Location = new Point(265, 29);
            cboUnidadDestino.Name = "cboUnidadDestino";
            cboUnidadDestino.Size = new Size(135, 25);
            cboUnidadDestino.TabIndex = 5;
            // 
            // btnVerEquivalencia
            // 
            btnVerEquivalencia.BackColor = Color.White;
            btnVerEquivalencia.Cursor = Cursors.Hand;
            btnVerEquivalencia.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 205);
            btnVerEquivalencia.FlatStyle = FlatStyle.Flat;
            btnVerEquivalencia.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnVerEquivalencia.ForeColor = Color.FromArgb(60, 75, 68);
            btnVerEquivalencia.Location = new Point(412, 26);
            btnVerEquivalencia.Name = "btnVerEquivalencia";
            btnVerEquivalencia.Size = new Size(135, 30);
            btnVerEquivalencia.TabIndex = 6;
            btnVerEquivalencia.Text = "Ver equivalencia";
            btnVerEquivalencia.UseVisualStyleBackColor = false;
            btnVerEquivalencia.Click += btnVerEquivalencia_Click;
            // 
            // lblResultadoEq
            // 
            lblResultadoEq.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblResultadoEq.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblResultadoEq.ForeColor = Color.FromArgb(90, 105, 95);
            lblResultadoEq.Location = new Point(558, 16);
            lblResultadoEq.Name = "lblResultadoEq";
            lblResultadoEq.Size = new Size(290, 42);
            lblResultadoEq.TabIndex = 7;
            lblResultadoEq.Text = "Equivalencia informativa entre unidades de masa o volumen.";
            // 
            // UcStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(panelPaginacion);
            Controls.Add(panelEquivalencia);
            Controls.Add(dgvGrupos);
            Controls.Add(lblGruposTitulo);
            Controls.Add(dgvExistencias);
            Controls.Add(btnConsultar);
            Controls.Add(chkSoloConSaldo);
            Controls.Add(dtpFechaCorte);
            Controls.Add(lblFechaCorte);
            Controls.Add(cboFiltroUbicacion);
            Controls.Add(lblFiltroUbi);
            Controls.Add(cboFiltroProducto);
            Controls.Add(lblFiltroProd);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Name = "UcStock";
            Size = new Size(884, 579);
            ((System.ComponentModel.ISupportInitialize)dgvExistencias).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGrupos).EndInit();
            panelPaginacion.ResumeLayout(false);
            panelPaginacion.PerformLayout();
            panelEquivalencia.ResumeLayout(false);
            panelEquivalencia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidadEq).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblFiltroProd;
        private ComboBox cboFiltroProducto;
        private Label lblFiltroUbi;
        private ComboBox cboFiltroUbicacion;
        private Label lblFechaCorte;
        private DateTimePicker dtpFechaCorte;
        private CheckBox chkSoloConSaldo;
        private Button btnConsultar;
        private DataGridView dgvExistencias;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewTextBoxColumn colUnidad;
        private DataGridViewTextBoxColumn colUbicacion;
        private DataGridViewTextBoxColumn colRegistrada;
        private DataGridViewTextBoxColumn colHabilitada;
        private Label lblGruposTitulo;
        private FlowLayoutPanel panelPaginacion;
        private Button btnAnterior;
        private Button btnSiguiente;
        private Label lblPagina;
        private DataGridView dgvGrupos;
        private DataGridViewTextBoxColumn colGrupoLote;
        private DataGridViewTextBoxColumn colRecepcion;
        private DataGridViewTextBoxColumn colVencimiento;
        private DataGridViewTextBoxColumn colVerificacion;
        private DataGridViewTextBoxColumn colCantidadGrupo;
        private DataGridViewTextBoxColumn colCondicionDespacho;
        private Panel panelEquivalencia;
        private Label lblCantEq;
        private NumericUpDown nudCantidadEq;
        private Label lblOrigEq;
        private ComboBox cboUnidadOrigen;
        private Label lblDestEq;
        private ComboBox cboUnidadDestino;
        private Button btnVerEquivalencia;
        private Label lblResultadoEq;
    }
}
