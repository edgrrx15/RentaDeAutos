using System.Data;

namespace topicos_autosbd.UsersControl
{
    partial class CocheCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelTarjeta = new SiticoneNetFrameworkUI.SiticonePanel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.lblPuertas = new System.Windows.Forms.Label();
            this.lblPlazas = new System.Windows.Forms.Label();
            this.lblMaletero = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.btnAlquilar = new Guna.UI2.WinForms.Guna2Button();
            this.btnEditar = new Guna.UI2.WinForms.Guna2Button();
            this.btnEliminar = new Guna.UI2.WinForms.Guna2Button();
            this.panelImagen = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.lblEstado = new System.Windows.Forms.Label();
            this.panelTarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelImagen)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTarjeta
            // 
            this.panelTarjeta.AcrylicTintColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelTarjeta.BackColor = System.Drawing.Color.Transparent;
            this.panelTarjeta.BorderAlignment = System.Drawing.Drawing2D.PenAlignment.Center;
            this.panelTarjeta.BorderDashPattern = null;
            this.panelTarjeta.BorderGradientEndColor = System.Drawing.Color.Purple;
            this.panelTarjeta.BorderGradientStartColor = System.Drawing.Color.Blue;
            this.panelTarjeta.BorderThickness = 2F;
            this.panelTarjeta.Controls.Add(this.lblEstado);
            this.panelTarjeta.Controls.Add(this.lblTitulo);
            this.panelTarjeta.Controls.Add(this.lblMatricula);
            this.panelTarjeta.Controls.Add(this.lblPuertas);
            this.panelTarjeta.Controls.Add(this.lblPlazas);
            this.panelTarjeta.Controls.Add(this.lblMaletero);
            this.panelTarjeta.Controls.Add(this.lblEdad);
            this.panelTarjeta.Controls.Add(this.btnAlquilar);
            this.panelTarjeta.Controls.Add(this.btnEditar);
            this.panelTarjeta.Controls.Add(this.btnEliminar);
            this.panelTarjeta.Controls.Add(this.panelImagen);
            this.panelTarjeta.CornerRadiusBottomLeft = 15F;
            this.panelTarjeta.CornerRadiusBottomRight = 15F;
            this.panelTarjeta.CornerRadiusTopLeft = 15F;
            this.panelTarjeta.CornerRadiusTopRight = 15F;
            this.panelTarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTarjeta.EnableAcrylicEffect = false;
            this.panelTarjeta.EnableMicaEffect = false;
            this.panelTarjeta.EnableRippleEffect = false;
            this.panelTarjeta.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelTarjeta.GradientColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.LightGray,
        System.Drawing.Color.Gray};
            this.panelTarjeta.GradientPositions = new float[] {
        0F,
        0.5F,
        1F};
            this.panelTarjeta.Location = new System.Drawing.Point(0, 0);
            this.panelTarjeta.Name = "panelTarjeta";
            this.panelTarjeta.Padding = new System.Windows.Forms.Padding(12);
            this.panelTarjeta.PatternStyle = System.Drawing.Drawing2D.HatchStyle.LargeGrid;
            this.panelTarjeta.RippleAlpha = 50;
            this.panelTarjeta.RippleAlphaDecrement = 3;
            this.panelTarjeta.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panelTarjeta.RippleMaxSize = 600F;
            this.panelTarjeta.RippleSpeed = 15F;
            this.panelTarjeta.ShowBorder = true;
            this.panelTarjeta.Size = new System.Drawing.Size(250, 383);
            this.panelTarjeta.TabIndex = 0;
            this.panelTarjeta.TabStop = true;
            this.panelTarjeta.TrackSystemTheme = false;
            this.panelTarjeta.UseBorderGradient = false;
            this.panelTarjeta.UseMultiGradient = false;
            this.panelTarjeta.UsePatternTexture = false;
            this.panelTarjeta.UseRadialGradient = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(10, 177);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(122, 19);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Marca Modelo";
            // 
            // lblMatricula
            // 
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatricula.ForeColor = System.Drawing.Color.Silver;
            this.lblMatricula.Location = new System.Drawing.Point(10, 202);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Size = new System.Drawing.Size(64, 14);
            this.lblMatricula.TabIndex = 3;
            this.lblMatricula.Text = "Matrícula:";
            // 
            // lblPuertas
            // 
            this.lblPuertas.AutoSize = true;
            this.lblPuertas.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuertas.ForeColor = System.Drawing.Color.Silver;
            this.lblPuertas.Location = new System.Drawing.Point(10, 227);
            this.lblPuertas.Name = "lblPuertas";
            this.lblPuertas.Size = new System.Drawing.Size(55, 14);
            this.lblPuertas.TabIndex = 4;
            this.lblPuertas.Text = "Puertas:";
            // 
            // lblPlazas
            // 
            this.lblPlazas.AutoSize = true;
            this.lblPlazas.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlazas.ForeColor = System.Drawing.Color.Silver;
            this.lblPlazas.Location = new System.Drawing.Point(116, 227);
            this.lblPlazas.Name = "lblPlazas";
            this.lblPlazas.Size = new System.Drawing.Size(48, 14);
            this.lblPlazas.TabIndex = 5;
            this.lblPlazas.Text = "Plazas:";
            // 
            // lblMaletero
            // 
            this.lblMaletero.AutoSize = true;
            this.lblMaletero.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaletero.ForeColor = System.Drawing.Color.Silver;
            this.lblMaletero.Location = new System.Drawing.Point(10, 252);
            this.lblMaletero.Name = "lblMaletero";
            this.lblMaletero.Size = new System.Drawing.Size(61, 14);
            this.lblMaletero.TabIndex = 6;
            this.lblMaletero.Text = "Maletero:";
            // 
            // lblEdad
            // 
            this.lblEdad.AutoSize = true;
            this.lblEdad.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEdad.ForeColor = System.Drawing.Color.Silver;
            this.lblEdad.Location = new System.Drawing.Point(116, 252);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new System.Drawing.Size(82, 14);
            this.lblEdad.TabIndex = 7;
            this.lblEdad.Text = "Edad Mínima:";
            // 
            // btnAlquilar
            // 
            this.btnAlquilar.BorderRadius = 10;
            this.btnAlquilar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlquilar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(117)))), ((int)(((byte)(252)))));
            this.btnAlquilar.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlquilar.ForeColor = System.Drawing.Color.White;
            this.btnAlquilar.Location = new System.Drawing.Point(14, 333);
            this.btnAlquilar.Margin = new System.Windows.Forms.Padding(8);
            this.btnAlquilar.Name = "btnAlquilar";
            this.btnAlquilar.Size = new System.Drawing.Size(220, 35);
            this.btnAlquilar.TabIndex = 8;
            this.btnAlquilar.Text = "Alquilar Auto";
            this.btnAlquilar.Click += new System.EventHandler(this.btnAlquilar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BorderRadius = 10;
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.btnEditar.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Image = global::topicos_autosbd.Properties.Resources.icons8_edit_28;
            this.btnEditar.Location = new System.Drawing.Point(14, 287);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(173, 35);
            this.btnEditar.TabIndex = 9;
            this.btnEditar.Text = "Editar Coche";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BorderRadius = 10;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(70)))), ((int)(((byte)(74)))));
            this.btnEliminar.Font = new System.Drawing.Font("SF Pro Text", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Image = global::topicos_autosbd.Properties.Resources.icons8_delete_29;
            this.btnEliminar.Location = new System.Drawing.Point(193, 287);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(41, 35);
            this.btnEliminar.TabIndex = 99;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // panelImagen
            // 
            this.panelImagen.FillColor = System.Drawing.Color.Transparent;
            this.panelImagen.ImageRotate = 0F;
            this.panelImagen.Location = new System.Drawing.Point(14, 12);
            this.panelImagen.Name = "panelImagen";
            this.panelImagen.Size = new System.Drawing.Size(221, 162);
            this.panelImagen.TabIndex = 100;
            this.panelImagen.TabStop = false;
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 8;
            this.guna2Elipse1.TargetControl = this.panelImagen;
            // 
            // lblEstado
            // 
            this.lblEstado.BackColor = System.Drawing.Color.Transparent;
            this.lblEstado.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblEstado.Location = new System.Drawing.Point(119, 202);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(112, 13);
            this.lblEstado.TabIndex = 11;
            this.lblEstado.Text = "DISPONIBLE";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CocheCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panelTarjeta);
            this.Margin = new System.Windows.Forms.Padding(15);
            this.Name = "CocheCard";
            this.Size = new System.Drawing.Size(250, 383);
            this.panelTarjeta.ResumeLayout(false);
            this.panelTarjeta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelImagen)).EndInit();
            this.ResumeLayout(false);

        }

        private SiticoneNetFrameworkUI.SiticonePanel panelTarjeta;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.Label lblPuertas;
        private System.Windows.Forms.Label lblPlazas;
        private System.Windows.Forms.Label lblMaletero;
        private System.Windows.Forms.Label lblEdad;
        private Guna.UI2.WinForms.Guna2Button btnAlquilar;
        private Guna.UI2.WinForms.Guna2Button btnEditar;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private Guna.UI2.WinForms.Guna2PictureBox panelImagen;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.Windows.Forms.Label lblEstado;
    }
}



