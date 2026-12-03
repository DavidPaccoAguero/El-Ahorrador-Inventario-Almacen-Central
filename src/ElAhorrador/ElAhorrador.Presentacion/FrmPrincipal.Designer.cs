namespace ElAhorrador.Presentacion
{
    partial class FrmPrincipal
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
            panelMenu = new Panel();
            lblLogo = new Label();
            btnInicio = new Button();
            btnEntradas = new Button();
            btnStock = new Button();
            btnSalidas = new Button();
            btnAjustes = new Button();
            btnPerdidas = new Button();
            btnCatalogos = new Button();
            btnAdministracion = new Button();
            lblUsuario = new Label();
            btnCerrarSesion = new Button();
            panelSuperior = new Panel();
            lblFechaHora = new Label();
            lblEncabezado = new Label();
            panelContenido = new Panel();
            panelMenu.SuspendLayout();
            panelSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(24, 77, 59);
            panelMenu.Controls.Add(lblLogo);
            panelMenu.Controls.Add(btnInicio);
            panelMenu.Controls.Add(btnEntradas);
            panelMenu.Controls.Add(btnStock);
            panelMenu.Controls.Add(btnSalidas);
            panelMenu.Controls.Add(btnAjustes);
            panelMenu.Controls.Add(btnPerdidas);
            panelMenu.Controls.Add(btnCatalogos);
            panelMenu.Controls.Add(btnAdministracion);
            panelMenu.Controls.Add(lblUsuario);
            panelMenu.Controls.Add(btnCerrarSesion);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(230, 681);
            panelMenu.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(20, 22);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(153, 40);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "EL AHORRADOR\r\nALMACÉN CENTRAL";
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.FromArgb(35, 107, 78);
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 10F);
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(15, 94);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(200, 40);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "  Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnEntradas
            // 
            btnEntradas.BackColor = Color.FromArgb(24, 77, 59);
            btnEntradas.Cursor = Cursors.Hand;
            btnEntradas.FlatAppearance.BorderSize = 0;
            btnEntradas.FlatStyle = FlatStyle.Flat;
            btnEntradas.Font = new Font("Segoe UI", 10F);
            btnEntradas.ForeColor = Color.White;
            btnEntradas.Location = new Point(15, 141);
            btnEntradas.Name = "btnEntradas";
            btnEntradas.Size = new Size(200, 40);
            btnEntradas.TabIndex = 2;
            btnEntradas.Text = "  Entradas";
            btnEntradas.TextAlign = ContentAlignment.MiddleLeft;
            btnEntradas.UseVisualStyleBackColor = false;
            btnEntradas.Click += btnEntradas_Click;
            // 
            // btnStock
            // 
            btnStock.BackColor = Color.FromArgb(24, 77, 59);
            btnStock.Cursor = Cursors.Hand;
            btnStock.FlatAppearance.BorderSize = 0;
            btnStock.FlatStyle = FlatStyle.Flat;
            btnStock.Font = new Font("Segoe UI", 10F);
            btnStock.ForeColor = Color.White;
            btnStock.Location = new Point(15, 187);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(200, 40);
            btnStock.TabIndex = 3;
            btnStock.Text = "  Stock";
            btnStock.TextAlign = ContentAlignment.MiddleLeft;
            btnStock.UseVisualStyleBackColor = false;
            btnStock.Click += btnStock_Click;
            // 
            // btnSalidas
            // 
            btnSalidas.BackColor = Color.FromArgb(24, 77, 59);
            btnSalidas.Cursor = Cursors.Hand;
            btnSalidas.FlatAppearance.BorderSize = 0;
            btnSalidas.FlatStyle = FlatStyle.Flat;
            btnSalidas.Font = new Font("Segoe UI", 10F);
            btnSalidas.ForeColor = Color.White;
            btnSalidas.Location = new Point(15, 233);
            btnSalidas.Name = "btnSalidas";
            btnSalidas.Size = new Size(200, 40);
            btnSalidas.TabIndex = 4;
            btnSalidas.Text = "  Salidas";
            btnSalidas.TextAlign = ContentAlignment.MiddleLeft;
            btnSalidas.UseVisualStyleBackColor = false;
            btnSalidas.Click += btnSalidas_Click;
            // 
            // btnAjustes
            // 
            btnAjustes.BackColor = Color.FromArgb(24, 77, 59);
            btnAjustes.Cursor = Cursors.Hand;
            btnAjustes.FlatAppearance.BorderSize = 0;
            btnAjustes.FlatStyle = FlatStyle.Flat;
            btnAjustes.Font = new Font("Segoe UI", 10F);
            btnAjustes.ForeColor = Color.White;
            btnAjustes.Location = new Point(15, 279);
            btnAjustes.Name = "btnAjustes";
            btnAjustes.Size = new Size(200, 40);
            btnAjustes.TabIndex = 5;
            btnAjustes.Text = "  Ajustes";
            btnAjustes.TextAlign = ContentAlignment.MiddleLeft;
            btnAjustes.UseVisualStyleBackColor = false;
            btnAjustes.Click += btnAjustes_Click;
            // 
            // btnPerdidas
            // 
            btnPerdidas.BackColor = Color.FromArgb(24, 77, 59);
            btnPerdidas.Cursor = Cursors.Hand;
            btnPerdidas.FlatAppearance.BorderSize = 0;
            btnPerdidas.FlatStyle = FlatStyle.Flat;
            btnPerdidas.Font = new Font("Segoe UI", 10F);
            btnPerdidas.ForeColor = Color.White;
            btnPerdidas.Location = new Point(15, 325);
            btnPerdidas.Name = "btnPerdidas";
            btnPerdidas.Size = new Size(200, 40);
            btnPerdidas.TabIndex = 6;
            btnPerdidas.Text = "  Pérdidas";
            btnPerdidas.TextAlign = ContentAlignment.MiddleLeft;
            btnPerdidas.UseVisualStyleBackColor = false;
            btnPerdidas.Click += btnPerdidas_Click;
            // 
            // btnCatalogos
            // 
            btnCatalogos.BackColor = Color.FromArgb(24, 77, 59);
            btnCatalogos.Cursor = Cursors.Hand;
            btnCatalogos.FlatAppearance.BorderSize = 0;
            btnCatalogos.FlatStyle = FlatStyle.Flat;
            btnCatalogos.Font = new Font("Segoe UI", 10F);
            btnCatalogos.ForeColor = Color.White;
            btnCatalogos.Location = new Point(15, 371);
            btnCatalogos.Name = "btnCatalogos";
            btnCatalogos.Size = new Size(200, 40);
            btnCatalogos.TabIndex = 7;
            btnCatalogos.Text = "  Catálogos";
            btnCatalogos.TextAlign = ContentAlignment.MiddleLeft;
            btnCatalogos.UseVisualStyleBackColor = false;
            btnCatalogos.Click += btnCatalogos_Click;
            // 
            // btnAdministracion
            //
            btnAdministracion.BackColor = Color.FromArgb(24, 77, 59);
            btnAdministracion.Cursor = Cursors.Hand;
            btnAdministracion.FlatAppearance.BorderSize = 0;
            btnAdministracion.FlatStyle = FlatStyle.Flat;
            btnAdministracion.Font = new Font("Segoe UI", 10F);
            btnAdministracion.ForeColor = Color.White;
            btnAdministracion.Location = new Point(15, 419);
            btnAdministracion.Name = "btnAdministracion";
            btnAdministracion.Size = new Size(200, 40);
            btnAdministracion.TabIndex = 8;
            btnAdministracion.Text = "  Administración";
            btnAdministracion.TextAlign = ContentAlignment.MiddleLeft;
            btnAdministracion.UseVisualStyleBackColor = false;
            btnAdministracion.Click += btnAdministracion_Click;
            //
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9.5F);
            lblUsuario.ForeColor = Color.FromArgb(215, 230, 222);
            lblUsuario.Location = new Point(20, 565);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(53, 34);
            lblUsuario.TabIndex = 9;
            lblUsuario.Text = "Usuario\r\nRol";
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCerrarSesion.BackColor = Color.FromArgb(35, 107, 78);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(20, 620);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(190, 36);
            btnCerrarSesion.TabIndex = 10;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // panelSuperior
            // 
            panelSuperior.BackColor = Color.White;
            panelSuperior.Controls.Add(lblFechaHora);
            panelSuperior.Controls.Add(lblEncabezado);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(230, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(934, 52);
            panelSuperior.TabIndex = 1;
            // 
            // lblFechaHora
            // 
            lblFechaHora.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFechaHora.Font = new Font("Segoe UI", 9.5F);
            lblFechaHora.ForeColor = Color.FromArgb(115, 128, 120);
            lblFechaHora.Location = new Point(730, 16);
            lblFechaHora.Name = "lblFechaHora";
            lblFechaHora.Size = new Size(180, 19);
            lblFechaHora.TabIndex = 1;
            lblFechaHora.Text = "Fecha";
            lblFechaHora.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblEncabezado
            // 
            lblEncabezado.AutoSize = true;
            lblEncabezado.Font = new Font("Segoe UI", 10.5F);
            lblEncabezado.ForeColor = Color.FromArgb(50, 65, 58);
            lblEncabezado.Location = new Point(25, 15);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(109, 19);
            lblEncabezado.TabIndex = 0;
            lblEncabezado.Text = "Almacén Central";
            // 
            // panelContenido
            // 
            panelContenido.AutoScroll = true;
            panelContenido.BackColor = Color.FromArgb(245, 243, 238);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(230, 52);
            panelContenido.Name = "panelContenido";
            panelContenido.Padding = new Padding(25);
            panelContenido.Size = new Size(934, 629);
            panelContenido.TabIndex = 2;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 238);
            ClientSize = new Size(1164, 681);
            Controls.Add(panelContenido);
            Controls.Add(panelSuperior);
            Controls.Add(panelMenu);
            MinimumSize = new Size(1100, 660);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "El Ahorrador - Gestión de inventarios y control de almacén";
            FormClosing += FrmPrincipal_FormClosing;
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Label lblLogo;
        private Button btnInicio;
        private Button btnEntradas;
        private Button btnStock;
        private Button btnSalidas;
        private Button btnAjustes;
        private Button btnPerdidas;
        private Button btnCatalogos;
        private Button btnAdministracion;
        private Label lblUsuario;
        private Button btnCerrarSesion;
        private Panel panelSuperior;
        private Label lblEncabezado;
        private Label lblFechaHora;
        private Panel panelContenido;
    }
}
