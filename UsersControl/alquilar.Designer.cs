namespace topicos_autosbd.UsersControl
{
    partial class alquilar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelBase = new Guna.UI2.WinForms.Guna2Panel();
            this.panelIzq = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.picCoche = new System.Windows.Forms.PictureBox();
            this.lblCoche = new System.Windows.Forms.Label();
            this.lblPlacas = new System.Windows.Forms.Label();
            this.panelDer = new Guna.UI2.WinForms.Guna2Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPreciodia = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtDuracion = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.cmbCliente = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbSeguro = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTotalTit = new System.Windows.Forms.Label();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.btnProcesar = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Elipse3 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.panelBase.SuspendLayout();
            this.panelIzq.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCoche)).BeginInit();
            this.panelDer.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBase
            // 
            this.panelBase.BackColor = System.Drawing.Color.Transparent;
            this.panelBase.Controls.Add(this.panelIzq);
            this.panelBase.Controls.Add(this.panelDer);
            this.panelBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBase.Location = new System.Drawing.Point(0, 0);
            this.panelBase.Name = "panelBase";
            this.panelBase.Size = new System.Drawing.Size(900, 600);
            this.panelBase.TabIndex = 0;
            // 
            // panelIzq
            // 
            this.panelIzq.BorderRadius = 15;
            this.panelIzq.Controls.Add(this.lblDescripcion);
            this.panelIzq.Controls.Add(this.picCoche);
            this.panelIzq.Controls.Add(this.lblCoche);
            this.panelIzq.Controls.Add(this.lblPlacas);
            this.panelIzq.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.panelIzq.Location = new System.Drawing.Point(50, 50);
            this.panelIzq.Name = "panelIzq";
            this.panelIzq.Size = new System.Drawing.Size(350, 500);
            this.panelIzq.TabIndex = 0;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.BackColor = System.Drawing.Color.Transparent;
            this.lblDescripcion.Font = new System.Drawing.Font("SF Pro Text", 12F);
            this.lblDescripcion.ForeColor = System.Drawing.Color.Gray;
            this.lblDescripcion.Location = new System.Drawing.Point(20, 330);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(310, 25);
            this.lblDescripcion.TabIndex = 3;
            this.lblDescripcion.Text = "No Disponible";
            // 
            // picCoche
            // 
            this.picCoche.Location = new System.Drawing.Point(20, 20);
            this.picCoche.Name = "picCoche";
            this.picCoche.Size = new System.Drawing.Size(310, 200);
            this.picCoche.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCoche.TabIndex = 0;
            this.picCoche.TabStop = false;
            // 
            // lblCoche
            // 
            this.lblCoche.BackColor = System.Drawing.Color.Transparent;
            this.lblCoche.Font = new System.Drawing.Font("SF Pro Display", 18F, System.Drawing.FontStyle.Bold);
            this.lblCoche.ForeColor = System.Drawing.Color.White;
            this.lblCoche.Location = new System.Drawing.Point(20, 240);
            this.lblCoche.Name = "lblCoche";
            this.lblCoche.Size = new System.Drawing.Size(310, 35);
            this.lblCoche.TabIndex = 1;
            this.lblCoche.Text = "Seleccione Vehículo";
            // 
            // lblPlacas
            // 
            this.lblPlacas.BackColor = System.Drawing.Color.Transparent;
            this.lblPlacas.Font = new System.Drawing.Font("SF Pro Text", 12F);
            this.lblPlacas.ForeColor = System.Drawing.Color.Gray;
            this.lblPlacas.Location = new System.Drawing.Point(20, 290);
            this.lblPlacas.Name = "lblPlacas";
            this.lblPlacas.Size = new System.Drawing.Size(310, 25);
            this.lblPlacas.TabIndex = 2;
            this.lblPlacas.Text = "No Disponible";
            // 
            // panelDer
            // 
            this.panelDer.BorderRadius = 15;
            this.panelDer.Controls.Add(this.label3);
            this.panelDer.Controls.Add(this.txtPreciodia);
            this.panelDer.Controls.Add(this.txtDuracion);
            this.panelDer.Controls.Add(this.guna2Button1);
            this.panelDer.Controls.Add(this.label2);
            this.panelDer.Controls.Add(this.label1);
            this.panelDer.Controls.Add(this.lblTitulo);
            this.panelDer.Controls.Add(this.cmbCliente);
            this.panelDer.Controls.Add(this.cmbSeguro);
            this.panelDer.Controls.Add(this.lblTotalTit);
            this.panelDer.Controls.Add(this.lblTotalVal);
            this.panelDer.Controls.Add(this.btnProcesar);
            this.panelDer.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(26)))));
            this.panelDer.Location = new System.Drawing.Point(430, 50);
            this.panelDer.Name = "panelDer";
            this.panelDer.Size = new System.Drawing.Size(400, 500);
            this.panelDer.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("SF Pro Display", 12F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(21, 240);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 22);
            this.label3.TabIndex = 19;
            this.label3.Text = "Tipo de Seguro";
            // 
            // txtPreciodia
            // 
            this.txtPreciodia.AccessibleDescription = "A customizable text input field.";
            this.txtPreciodia.AccessibleName = "Text Box";
            this.txtPreciodia.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtPreciodia.BackColor = System.Drawing.Color.Transparent;
            this.txtPreciodia.BlinkCount = 3;
            this.txtPreciodia.BlinkShadow = false;
            this.txtPreciodia.BorderColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtPreciodia.BorderColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtPreciodia.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtPreciodia.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtPreciodia.CanShake = true;
            this.txtPreciodia.ContinuousBlink = false;
            this.txtPreciodia.CornerRadiusBottomLeft = 8;
            this.txtPreciodia.CornerRadiusBottomRight = 8;
            this.txtPreciodia.CornerRadiusTopLeft = 8;
            this.txtPreciodia.CornerRadiusTopRight = 8;
            this.txtPreciodia.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPreciodia.CursorBlinkRate = 500;
            this.txtPreciodia.CursorColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(228)))));
            this.txtPreciodia.CursorHeight = 26;
            this.txtPreciodia.CursorOffset = 0;
            this.txtPreciodia.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtPreciodia.CursorWidth = 1;
            this.txtPreciodia.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPreciodia.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtPreciodia.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtPreciodia.EnableDropShadow = false;
            this.txtPreciodia.FillColor1 = System.Drawing.Color.Pink;
            this.txtPreciodia.FillColor2 = System.Drawing.Color.Transparent;
            this.txtPreciodia.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreciodia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(228)))));
            this.txtPreciodia.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtPreciodia.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtPreciodia.IsEnabled = true;
            this.txtPreciodia.Location = new System.Drawing.Point(186, 180);
            this.txtPreciodia.Margin = new System.Windows.Forms.Padding(3, 12, 3, 12);
            this.txtPreciodia.Name = "txtPreciodia";
            this.txtPreciodia.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.txtPreciodia.PlaceholderText = "Costo por dia";
            this.txtPreciodia.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtPreciodia.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtPreciodia.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtPreciodia.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtPreciodia.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPreciodia.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPreciodia.ShadowAnimationDuration = 1;
            this.txtPreciodia.ShadowBlur = 10;
            this.txtPreciodia.ShadowColor = System.Drawing.Color.Transparent;
            this.txtPreciodia.Size = new System.Drawing.Size(189, 40);
            this.txtPreciodia.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtPreciodia.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPreciodia.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtPreciodia.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this.txtPreciodia.TabIndex = 18;
            this.txtPreciodia.TextPadding = new System.Windows.Forms.Padding(13, 1, 13, 1);
            this.txtPreciodia.TrackSystemTheme = true;
            this.txtPreciodia.ValidationErrorMessage = "Invalid input.";
            this.txtPreciodia.ValidationFunction = null;
            // 
            // txtDuracion
            // 
            this.txtDuracion.AccessibleDescription = "A customizable text input field.";
            this.txtDuracion.AccessibleName = "Text Box";
            this.txtDuracion.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtDuracion.BackColor = System.Drawing.Color.Transparent;
            this.txtDuracion.BlinkCount = 3;
            this.txtDuracion.BlinkShadow = false;
            this.txtDuracion.BorderColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtDuracion.BorderColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtDuracion.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtDuracion.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtDuracion.CanShake = true;
            this.txtDuracion.ContinuousBlink = false;
            this.txtDuracion.CornerRadiusBottomLeft = 8;
            this.txtDuracion.CornerRadiusBottomRight = 8;
            this.txtDuracion.CornerRadiusTopLeft = 8;
            this.txtDuracion.CornerRadiusTopRight = 8;
            this.txtDuracion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDuracion.CursorBlinkRate = 500;
            this.txtDuracion.CursorColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(228)))));
            this.txtDuracion.CursorHeight = 26;
            this.txtDuracion.CursorOffset = 0;
            this.txtDuracion.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtDuracion.CursorWidth = 1;
            this.txtDuracion.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDuracion.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtDuracion.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtDuracion.EnableDropShadow = false;
            this.txtDuracion.FillColor1 = System.Drawing.Color.Pink;
            this.txtDuracion.FillColor2 = System.Drawing.Color.Transparent;
            this.txtDuracion.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDuracion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(228)))));
            this.txtDuracion.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtDuracion.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtDuracion.IsEnabled = true;
            this.txtDuracion.Location = new System.Drawing.Point(25, 180);
            this.txtDuracion.Margin = new System.Windows.Forms.Padding(3, 12, 3, 12);
            this.txtDuracion.Name = "txtDuracion";
            this.txtDuracion.PlaceholderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.txtDuracion.PlaceholderText = "Dias a alquilar";
            this.txtDuracion.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtDuracion.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtDuracion.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtDuracion.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtDuracion.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtDuracion.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtDuracion.ShadowAnimationDuration = 1;
            this.txtDuracion.ShadowBlur = 10;
            this.txtDuracion.ShadowColor = System.Drawing.Color.Transparent;
            this.txtDuracion.Size = new System.Drawing.Size(146, 40);
            this.txtDuracion.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtDuracion.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtDuracion.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtDuracion.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this.txtDuracion.TabIndex = 17;
            this.txtDuracion.TextPadding = new System.Windows.Forms.Padding(13, 1, 13, 1);
            this.txtDuracion.TrackSystemTheme = true;
            this.txtDuracion.ValidationErrorMessage = "Invalid input.";
            this.txtDuracion.ValidationFunction = null;
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 8;
            this.guna2Button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this.guna2Button1.Font = new System.Drawing.Font("SF Pro Text", 7F, System.Drawing.FontStyle.Bold);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Image = global::topicos_autosbd.Properties.Resources.icons8_add_29;
            this.guna2Button1.Location = new System.Drawing.Point(340, 75);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.PressedColor = System.Drawing.Color.DimGray;
            this.guna2Button1.Size = new System.Drawing.Size(35, 36);
            this.guna2Button1.TabIndex = 10;
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("SF Pro Display", 12F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(184, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 22);
            this.label2.TabIndex = 9;
            this.label2.Text = "Costo por Dia";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("SF Pro Display", 12F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(21, 146);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 22);
            this.label1.TabIndex = 8;
            this.label1.Text = "Dias";
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("SF Pro Display", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(18, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(325, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Checkout Alquiler";
            // 
            // cmbCliente
            // 
            this.cmbCliente.BackColor = System.Drawing.Color.Transparent;
            this.cmbCliente.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.cmbCliente.BorderRadius = 8;
            this.cmbCliente.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCliente.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this.cmbCliente.FocusedColor = System.Drawing.Color.Empty;
            this.cmbCliente.Font = new System.Drawing.Font("SF Pro Text", 10F);
            this.cmbCliente.ForeColor = System.Drawing.Color.White;
            this.cmbCliente.ItemHeight = 30;
            this.cmbCliente.Location = new System.Drawing.Point(25, 75);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(307, 36);
            this.cmbCliente.TabIndex = 1;
            // 
            // cmbSeguro
            // 
            this.cmbSeguro.BackColor = System.Drawing.Color.Transparent;
            this.cmbSeguro.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.cmbSeguro.BorderRadius = 8;
            this.cmbSeguro.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSeguro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeguro.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this.cmbSeguro.FocusedColor = System.Drawing.Color.Empty;
            this.cmbSeguro.Font = new System.Drawing.Font("SF Pro Text", 10F);
            this.cmbSeguro.ForeColor = System.Drawing.Color.White;
            this.cmbSeguro.ItemHeight = 30;
            this.cmbSeguro.Items.AddRange(new object[] {
            "1 - Básico",
            "2 - Amplio",
            "3 - Premium"});
            this.cmbSeguro.Location = new System.Drawing.Point(25, 269);
            this.cmbSeguro.Name = "cmbSeguro";
            this.cmbSeguro.Size = new System.Drawing.Size(350, 36);
            this.cmbSeguro.StartIndex = 0;
            this.cmbSeguro.TabIndex = 4;
            this.cmbSeguro.SelectedIndexChanged += new System.EventHandler(this.calcularTotal);
            // 
            // lblTotalTit
            // 
            this.lblTotalTit.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTit.Font = new System.Drawing.Font("SF Pro Text", 12F);
            this.lblTotalTit.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalTit.Location = new System.Drawing.Point(21, 320);
            this.lblTotalTit.Name = "lblTotalTit";
            this.lblTotalTit.Size = new System.Drawing.Size(120, 25);
            this.lblTotalTit.TabIndex = 5;
            this.lblTotalTit.Text = "Total a Pagar:";
            // 
            // lblTotalVal
            // 
            this.lblTotalVal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalVal.Font = new System.Drawing.Font("SF Pro Display", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalVal.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblTotalVal.Location = new System.Drawing.Point(25, 345);
            this.lblTotalVal.Name = "lblTotalVal";
            this.lblTotalVal.Size = new System.Drawing.Size(250, 46);
            this.lblTotalVal.TabIndex = 6;
            this.lblTotalVal.Text = "$0.00 MXN";
            this.lblTotalVal.UseCompatibleTextRendering = true;
            // 
            // btnProcesar
            // 
            this.btnProcesar.BorderRadius = 8;
            this.btnProcesar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(117)))), ((int)(((byte)(252)))));
            this.btnProcesar.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold);
            this.btnProcesar.ForeColor = System.Drawing.Color.White;
            this.btnProcesar.Location = new System.Drawing.Point(25, 410);
            this.btnProcesar.Name = "btnProcesar";
            this.btnProcesar.Size = new System.Drawing.Size(350, 50);
            this.btnProcesar.TabIndex = 7;
            this.btnProcesar.Text = "Procesar Factura";
            this.btnProcesar.Click += new System.EventHandler(this.btnProcesar_Click);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 15;
            this.guna2Elipse1.TargetControl = this.panelIzq;
            // 
            // guna2Elipse2
            // 
            this.guna2Elipse2.BorderRadius = 15;
            this.guna2Elipse2.TargetControl = this.panelDer;
            // 
            // guna2Elipse3
            // 
            this.guna2Elipse3.BorderRadius = 7;
            this.guna2Elipse3.TargetControl = this.picCoche;
            // 
            // alquilar
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panelBase);
            this.Name = "alquilar";
            this.Size = new System.Drawing.Size(900, 600);
            this.Load += new System.EventHandler(this.alquilar_Load);
            this.panelBase.ResumeLayout(false);
            this.panelIzq.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCoche)).EndInit();
            this.panelDer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel panelBase;
        private Guna.UI2.WinForms.Guna2Panel panelIzq;
        private Guna.UI2.WinForms.Guna2Panel panelDer;
        public System.Windows.Forms.PictureBox picCoche;
        public System.Windows.Forms.Label lblCoche;
        public System.Windows.Forms.Label lblPlacas;
        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCliente;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSeguro;
        private System.Windows.Forms.Label lblTotalTit;
        private System.Windows.Forms.Label lblTotalVal;
        private Guna.UI2.WinForms.Guna2Button btnProcesar;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtDuracion;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtPreciodia;
        public System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label label3;
    }
}




