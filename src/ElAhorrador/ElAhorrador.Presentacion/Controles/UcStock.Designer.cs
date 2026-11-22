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
            lblGruposTitulo = new Label();
            dgvGrupos = new DataGridView();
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
            dgvExistencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExistencias.BackgroundColor = Color.White;
            dgvExistencias.BorderStyle = BorderStyle.None;
            dgvExistencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExistencias.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvExistencias.Location = new Point(10, 130);
            dgvExistencias.MultiSelect = false;
            dgvExistencias.Name = "dgvExistencias";
            dgvExistencias.ReadOnly = true;
            dgvExistencias.RowHeadersVisible = false;
            dgvExistencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExistencias.Size = new Size(860, 165);
            dgvExistencias.TabIndex = 10;
            dgvExistencias.SelectionChanged += dgvExistencias_SelectionChanged;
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
            // dgvGrupos
            // 
            dgvGrupos.AllowUserToAddRows = false;
            dgvGrupos.AllowUserToDeleteRows = false;
            dgvGrupos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGrupos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGrupos.BackgroundColor = Color.White;
            dgvGrupos.BorderStyle = BorderStyle.None;
            dgvGrupos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrupos.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvGrupos.Location = new Point(10, 336);
            dgvGrupos.MultiSelect = false;
            dgvGrupos.Name = "dgvGrupos";
            dgvGrupos.ReadOnly = true;
            dgvGrupos.RowHeadersVisible = false;
            dgvGrupos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGrupos.Size = new Size(860, 155);
            dgvGrupos.TabIndex = 12;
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
            panelEquivalencia.TabIndex = 13;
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
        private Label lblGruposTitulo;
        private DataGridView dgvGrupos;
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
