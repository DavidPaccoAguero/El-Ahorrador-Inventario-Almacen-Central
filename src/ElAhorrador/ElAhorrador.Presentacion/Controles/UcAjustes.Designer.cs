namespace ElAhorrador.Presentacion.Controles
{
    partial class UcAjustes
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
            lblConfirmacion = new Label();
            lblProducto = new Label();
            cboProducto = new ComboBox();
            lblExistencia = new Label();
            cboExistencia = new ComboBox();
            lblFechaCorte = new Label();
            dtpFechaCorte = new DateTimePicker();
            lblDireccion = new Label();
            cboDireccion = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblGrupoAfectado = new Label();
            cboGrupoAfectado = new ComboBox();
            lblReferencia = new Label();
            txtReferenciaOrigen = new TextBox();
            lblRenglon = new Label();
            nudRenglonOrigen = new NumericUpDown();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            panelNuevoGrupo = new Panel();
            dtpVencimientoNuevo = new DateTimePicker();
            lblVencimientoNuevo = new Label();
            chkVencimientoPendiente = new CheckBox();
            txtLoteNuevo = new TextBox();
            lblLoteNuevo = new Label();
            lblNuevoGrupoTitulo = new Label();
            lblEstadoPendiente = new Label();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRenglonOrigen).BeginInit();
            panelNuevoGrupo.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblTitulo.Location = new Point(10, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(230, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar ajustes";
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
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9.5F);
            lblProducto.ForeColor = Color.FromArgb(90, 105, 95);
            lblProducto.Location = new Point(10, 78);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(61, 17);
            lblProducto.TabIndex = 3;
            lblProducto.Text = "Producto";
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.Font = new Font("Segoe UI", 10F);
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(10, 98);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(275, 25);
            cboProducto.TabIndex = 4;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Font = new Font("Segoe UI", 9.5F);
            lblExistencia.ForeColor = Color.FromArgb(90, 105, 95);
            lblExistencia.Location = new Point(302, 78);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(119, 17);
            lblExistencia.TabIndex = 5;
            lblExistencia.Text = "Unidad y ubicación";
            // 
            // cboExistencia
            // 
            cboExistencia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExistencia.Font = new Font("Segoe UI", 10F);
            cboExistencia.FormattingEnabled = true;
            cboExistencia.Location = new Point(302, 98);
            cboExistencia.Name = "cboExistencia";
            cboExistencia.Size = new Size(340, 25);
            cboExistencia.TabIndex = 6;
            cboExistencia.SelectedIndexChanged += cboExistencia_SelectedIndexChanged;
            // 
            // lblFechaCorte
            // 
            lblFechaCorte.AutoSize = true;
            lblFechaCorte.Font = new Font("Segoe UI", 9.5F);
            lblFechaCorte.ForeColor = Color.FromArgb(90, 105, 95);
            lblFechaCorte.Location = new Point(660, 78);
            lblFechaCorte.Name = "lblFechaCorte";
            lblFechaCorte.Size = new Size(94, 17);
            lblFechaCorte.TabIndex = 7;
            lblFechaCorte.Text = "Fecha de corte";
            // 
            // dtpFechaCorte
            // 
            dtpFechaCorte.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpFechaCorte.Font = new Font("Segoe UI", 10F);
            dtpFechaCorte.Format = DateTimePickerFormat.Short;
            dtpFechaCorte.Location = new Point(660, 98);
            dtpFechaCorte.Name = "dtpFechaCorte";
            dtpFechaCorte.Size = new Size(210, 25);
            dtpFechaCorte.TabIndex = 8;
            dtpFechaCorte.ValueChanged += dtpFechaCorte_ValueChanged;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 9.5F);
            lblDireccion.ForeColor = Color.FromArgb(90, 105, 95);
            lblDireccion.Location = new Point(10, 144);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(62, 17);
            lblDireccion.TabIndex = 9;
            lblDireccion.Text = "Dirección";
            // 
            // cboDireccion
            // 
            cboDireccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDireccion.Font = new Font("Segoe UI", 10F);
            cboDireccion.FormattingEnabled = true;
            cboDireccion.Items.AddRange(new object[] { "Disminución", "Aumento" });
            cboDireccion.Location = new Point(10, 164);
            cboDireccion.Name = "cboDireccion";
            cboDireccion.Size = new Size(275, 25);
            cboDireccion.TabIndex = 10;
            cboDireccion.SelectedIndexChanged += cboDireccion_SelectedIndexChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9.5F);
            lblCantidad.ForeColor = Color.FromArgb(90, 105, 95);
            lblCantidad.Location = new Point(302, 144);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(60, 17);
            lblCantidad.TabIndex = 11;
            lblCantidad.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 10F);
            nudCantidad.Location = new Point(302, 164);
            nudCantidad.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(220, 25);
            nudCantidad.TabIndex = 12;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblGrupoAfectado
            // 
            lblGrupoAfectado.AutoSize = true;
            lblGrupoAfectado.Font = new Font("Segoe UI", 9.5F);
            lblGrupoAfectado.ForeColor = Color.FromArgb(90, 105, 95);
            lblGrupoAfectado.Location = new Point(540, 144);
            lblGrupoAfectado.Name = "lblGrupoAfectado";
            lblGrupoAfectado.Size = new Size(100, 17);
            lblGrupoAfectado.TabIndex = 13;
            lblGrupoAfectado.Text = "Grupo afectado";
            // 
            // cboGrupoAfectado
            // 
            cboGrupoAfectado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboGrupoAfectado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGrupoAfectado.Font = new Font("Segoe UI", 10F);
            cboGrupoAfectado.FormattingEnabled = true;
            cboGrupoAfectado.Location = new Point(540, 164);
            cboGrupoAfectado.Name = "cboGrupoAfectado";
            cboGrupoAfectado.Size = new Size(330, 25);
            cboGrupoAfectado.TabIndex = 14;
            // 
            // lblReferencia
            // 
            lblReferencia.AutoSize = true;
            lblReferencia.Font = new Font("Segoe UI", 9.5F);
            lblReferencia.ForeColor = Color.FromArgb(90, 105, 95);
            lblReferencia.Location = new Point(10, 210);
            lblReferencia.Name = "lblReferencia";
            lblReferencia.Size = new Size(130, 17);
            lblReferencia.TabIndex = 15;
            lblReferencia.Text = "Referencia de origen";
            // 
            // txtReferenciaOrigen
            // 
            txtReferenciaOrigen.CharacterCasing = CharacterCasing.Upper;
            txtReferenciaOrigen.Font = new Font("Segoe UI", 10F);
            txtReferenciaOrigen.Location = new Point(10, 230);
            txtReferenciaOrigen.MaxLength = 80;
            txtReferenciaOrigen.Name = "txtReferenciaOrigen";
            txtReferenciaOrigen.Size = new Size(275, 25);
            txtReferenciaOrigen.TabIndex = 16;
            // 
            // lblRenglon
            // 
            lblRenglon.AutoSize = true;
            lblRenglon.Font = new Font("Segoe UI", 9.5F);
            lblRenglon.ForeColor = Color.FromArgb(90, 105, 95);
            lblRenglon.Location = new Point(302, 210);
            lblRenglon.Name = "lblRenglon";
            lblRenglon.Size = new Size(117, 17);
            lblRenglon.TabIndex = 17;
            lblRenglon.Text = "Renglón de origen";
            // 
            // nudRenglonOrigen
            // 
            nudRenglonOrigen.Font = new Font("Segoe UI", 10F);
            nudRenglonOrigen.Location = new Point(302, 230);
            nudRenglonOrigen.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudRenglonOrigen.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRenglonOrigen.Name = "nudRenglonOrigen";
            nudRenglonOrigen.Size = new Size(220, 25);
            nudRenglonOrigen.TabIndex = 18;
            nudRenglonOrigen.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Font = new Font("Segoe UI", 9.5F);
            lblMotivo.ForeColor = Color.FromArgb(90, 105, 95);
            lblMotivo.Location = new Point(540, 210);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(49, 17);
            lblMotivo.TabIndex = 19;
            lblMotivo.Text = "Motivo";
            // 
            // txtMotivo
            // 
            txtMotivo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMotivo.Font = new Font("Segoe UI", 10F);
            txtMotivo.Location = new Point(540, 230);
            txtMotivo.MaxLength = 300;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(330, 25);
            txtMotivo.TabIndex = 20;
            // 
            // panelNuevoGrupo
            // 
            panelNuevoGrupo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelNuevoGrupo.BackColor = Color.White;
            panelNuevoGrupo.Controls.Add(dtpVencimientoNuevo);
            panelNuevoGrupo.Controls.Add(lblVencimientoNuevo);
            panelNuevoGrupo.Controls.Add(chkVencimientoPendiente);
            panelNuevoGrupo.Controls.Add(txtLoteNuevo);
            panelNuevoGrupo.Controls.Add(lblLoteNuevo);
            panelNuevoGrupo.Controls.Add(lblNuevoGrupoTitulo);
            panelNuevoGrupo.Enabled = false;
            panelNuevoGrupo.Location = new Point(10, 280);
            panelNuevoGrupo.Name = "panelNuevoGrupo";
            panelNuevoGrupo.Size = new Size(860, 106);
            panelNuevoGrupo.TabIndex = 21;
            // 
            // dtpVencimientoNuevo
            // 
            dtpVencimientoNuevo.Font = new Font("Segoe UI", 10F);
            dtpVencimientoNuevo.Format = DateTimePickerFormat.Short;
            dtpVencimientoNuevo.Location = new Point(550, 60);
            dtpVencimientoNuevo.Name = "dtpVencimientoNuevo";
            dtpVencimientoNuevo.Size = new Size(210, 25);
            dtpVencimientoNuevo.TabIndex = 5;
            // 
            // lblVencimientoNuevo
            // 
            lblVencimientoNuevo.AutoSize = true;
            lblVencimientoNuevo.Font = new Font("Segoe UI", 9.5F);
            lblVencimientoNuevo.ForeColor = Color.FromArgb(90, 105, 95);
            lblVencimientoNuevo.Location = new Point(550, 40);
            lblVencimientoNuevo.Name = "lblVencimientoNuevo";
            lblVencimientoNuevo.Size = new Size(133, 17);
            lblVencimientoNuevo.TabIndex = 4;
            lblVencimientoNuevo.Text = "Fecha de vencimiento";
            // 
            // chkVencimientoPendiente
            // 
            chkVencimientoPendiente.AutoSize = true;
            chkVencimientoPendiente.Font = new Font("Segoe UI", 9.5F);
            chkVencimientoPendiente.ForeColor = Color.FromArgb(90, 105, 95);
            chkVencimientoPendiente.Location = new Point(310, 62);
            chkVencimientoPendiente.Name = "chkVencimientoPendiente";
            chkVencimientoPendiente.Size = new Size(193, 21);
            chkVencimientoPendiente.TabIndex = 3;
            chkVencimientoPendiente.Text = "Dejar vencimiento pendiente";
            chkVencimientoPendiente.UseVisualStyleBackColor = true;
            chkVencimientoPendiente.CheckedChanged += chkVencimientoPendiente_CheckedChanged;
            // 
            // txtLoteNuevo
            // 
            txtLoteNuevo.Font = new Font("Segoe UI", 10F);
            txtLoteNuevo.Location = new Point(16, 60);
            txtLoteNuevo.MaxLength = 60;
            txtLoteNuevo.Name = "txtLoteNuevo";
            txtLoteNuevo.Size = new Size(270, 25);
            txtLoteNuevo.TabIndex = 2;
            // 
            // lblLoteNuevo
            // 
            lblLoteNuevo.AutoSize = true;
            lblLoteNuevo.Font = new Font("Segoe UI", 9.5F);
            lblLoteNuevo.ForeColor = Color.FromArgb(90, 105, 95);
            lblLoteNuevo.Location = new Point(16, 40);
            lblLoteNuevo.Name = "lblLoteNuevo";
            lblLoteNuevo.Size = new Size(207, 17);
            lblLoteNuevo.TabIndex = 1;
            lblLoteNuevo.Text = "Lote (vacío asigna código interno)";
            // 
            // lblNuevoGrupoTitulo
            // 
            lblNuevoGrupoTitulo.AutoSize = true;
            lblNuevoGrupoTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNuevoGrupoTitulo.ForeColor = Color.FromArgb(30, 45, 38);
            lblNuevoGrupoTitulo.Location = new Point(16, 12);
            lblNuevoGrupoTitulo.Name = "lblNuevoGrupoTitulo";
            lblNuevoGrupoTitulo.Size = new Size(304, 19);
            lblNuevoGrupoTitulo.TabIndex = 0;
            lblNuevoGrupoTitulo.Text = "Datos del nuevo grupo (solo para Aumento)";
            // 
            // lblEstadoPendiente
            // 
            lblEstadoPendiente.BackColor = Color.FromArgb(254, 243, 219);
            lblEstadoPendiente.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstadoPendiente.ForeColor = Color.FromArgb(154, 98, 16);
            lblEstadoPendiente.Location = new Point(10, 425);
            lblEstadoPendiente.Name = "lblEstadoPendiente";
            lblEstadoPendiente.Size = new Size(185, 30);
            lblEstadoPendiente.TabIndex = 22;
            lblEstadoPendiente.Text = "Pendiente de revisión";
            lblEstadoPendiente.TextAlign = ContentAlignment.MiddleCenter;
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
            btnConfirmar.Location = new Point(10, 520);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(155, 40);
            btnConfirmar.TabIndex = 23;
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
            btnCancelar.Location = new Point(175, 520);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(135, 40);
            btnCancelar.TabIndex = 24;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // UcAjustes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(lblEstadoPendiente);
            Controls.Add(panelNuevoGrupo);
            Controls.Add(txtMotivo);
            Controls.Add(lblMotivo);
            Controls.Add(nudRenglonOrigen);
            Controls.Add(lblRenglon);
            Controls.Add(txtReferenciaOrigen);
            Controls.Add(lblReferencia);
            Controls.Add(cboGrupoAfectado);
            Controls.Add(lblGrupoAfectado);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cboDireccion);
            Controls.Add(lblDireccion);
            Controls.Add(dtpFechaCorte);
            Controls.Add(lblFechaCorte);
            Controls.Add(cboExistencia);
            Controls.Add(lblExistencia);
            Controls.Add(cboProducto);
            Controls.Add(lblProducto);
            Controls.Add(lblConfirmacion);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Name = "UcAjustes";
            Size = new Size(884, 579);
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRenglonOrigen).EndInit();
            panelNuevoGrupo.ResumeLayout(false);
            panelNuevoGrupo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblConfirmacion;
        private Label lblProducto;
        private ComboBox cboProducto;
        private Label lblExistencia;
        private ComboBox cboExistencia;
        private Label lblFechaCorte;
        private DateTimePicker dtpFechaCorte;
        private Label lblDireccion;
        private ComboBox cboDireccion;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblGrupoAfectado;
        private ComboBox cboGrupoAfectado;
        private Label lblReferencia;
        private TextBox txtReferenciaOrigen;
        private Label lblRenglon;
        private NumericUpDown nudRenglonOrigen;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Panel panelNuevoGrupo;
        private Label lblNuevoGrupoTitulo;
        private Label lblLoteNuevo;
        private TextBox txtLoteNuevo;
        private CheckBox chkVencimientoPendiente;
        private Label lblVencimientoNuevo;
        private DateTimePicker dtpVencimientoNuevo;
        private Label lblEstadoPendiente;
        private Button btnConfirmar;
        private Button btnCancelar;
    }
}
