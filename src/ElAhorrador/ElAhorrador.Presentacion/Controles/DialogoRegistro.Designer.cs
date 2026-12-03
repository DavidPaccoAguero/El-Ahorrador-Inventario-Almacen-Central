namespace ElAhorrador.Presentacion.Controles
{
    partial class DialogoRegistro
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelDialogo = new TableLayoutPanel();
            panelCampos = new TableLayoutPanel();
            panelBotones = new FlowLayoutPanel();
            btnGuardar = new Button();
            btnCancelar = new Button();
            panelDialogo.SuspendLayout();
            panelBotones.SuspendLayout();
            SuspendLayout();
            //
            // panelDialogo
            //
            panelDialogo.AutoSize = true;
            panelDialogo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelDialogo.ColumnCount = 1;
            panelDialogo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelDialogo.Controls.Add(panelCampos, 0, 0);
            panelDialogo.Controls.Add(panelBotones, 0, 1);
            panelDialogo.Dock = DockStyle.Fill;
            panelDialogo.Location = new Point(0, 0);
            panelDialogo.Name = "panelDialogo";
            panelDialogo.Padding = new Padding(14);
            panelDialogo.RowCount = 2;
            panelDialogo.RowStyles.Add(new RowStyle());
            panelDialogo.RowStyles.Add(new RowStyle());
            panelDialogo.Size = new Size(563, 110);
            panelDialogo.TabIndex = 0;
            //
            // panelCampos
            //
            panelCampos.AutoSize = true;
            panelCampos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelCampos.ColumnCount = 2;
            panelCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245F));
            panelCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290F));
            panelCampos.Dock = DockStyle.Fill;
            panelCampos.Location = new Point(14, 14);
            panelCampos.Margin = new Padding(0);
            panelCampos.Name = "panelCampos";
            panelCampos.Size = new Size(535, 0);
            panelCampos.TabIndex = 0;
            //
            // panelBotones
            //
            panelBotones.AutoSize = true;
            panelBotones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Controls.Add(btnGuardar);
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.FlowDirection = FlowDirection.RightToLeft;
            panelBotones.Location = new Point(14, 14);
            panelBotones.Margin = new Padding(0, 8, 0, 0);
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(535, 35);
            panelBotones.TabIndex = 1;
            panelBotones.WrapContents = false;
            //
            // btnGuardar
            //
            btnGuardar.AutoSize = true;
            btnGuardar.Location = new Point(364, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Padding = new Padding(6, 1, 6, 1);
            btnGuardar.Size = new Size(81, 29);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnCancelar
            //
            btnCancelar.AutoSize = true;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(451, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Padding = new Padding(6, 1, 6, 1);
            btnCancelar.Size = new Size(81, 29);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            //
            // DialogoRegistro
            //
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            CancelButton = btnCancelar;
            ClientSize = new Size(563, 110);
            Controls.Add(panelDialogo);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DialogoRegistro";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registro";
            panelDialogo.ResumeLayout(false);
            panelDialogo.PerformLayout();
            panelBotones.ResumeLayout(false);
            panelBotones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel panelDialogo;
        private TableLayoutPanel panelCampos;
        private FlowLayoutPanel panelBotones;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
