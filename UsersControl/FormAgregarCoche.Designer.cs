namespace topicos_autosbd.UsersControl
{
    partial class FormAgregarCoche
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
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.lblTituloForm = new System.Windows.Forms.Label();
            this.txtMatricula = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtMarca = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtModelo = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtPuertas = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtPlazas = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtMaletero = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtEdad = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtColor = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtGrupo = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.picFotoCoche = new System.Windows.Forms.PictureBox();
            this.btnElegirFoto = new Guna.UI2.WinForms.Guna2Button();
            this.cmbEstado = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnCerrar = new Guna.UI2.WinForms.Guna2Button();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picFotoCoche)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 15;
            this.guna2Elipse1.TargetControl = this;
            // 
            // lblTituloForm
            // 
            this.lblTituloForm.AutoSize = true;
            this.lblTituloForm.Font = new System.Drawing.Font("SF Pro Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloForm.ForeColor = System.Drawing.Color.White;
            this.lblTituloForm.Location = new System.Drawing.Point(23, 20);
            this.lblTituloForm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloForm.Name = "lblTituloForm";
            this.lblTituloForm.Size = new System.Drawing.Size(151, 25);
            this.lblTituloForm.TabIndex = 0;
            this.lblTituloForm.Text = "Nuevo Coche";
            // 
            // txtMatricula
            // 
            this.txtMatricula.AccessibleDescription = "A customizable text input field.";
            this.txtMatricula.AccessibleName = "Text Box";
            this.txtMatricula.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtMatricula.BackColor = System.Drawing.Color.Transparent;
            this.txtMatricula.BlinkCount = 3;
            this.txtMatricula.BlinkShadow = false;
            this.txtMatricula.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtMatricula.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtMatricula.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMatricula.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMatricula.CanShake = true;
            this.txtMatricula.ContinuousBlink = false;
            this.txtMatricula.CornerRadiusBottomLeft = 10;
            this.txtMatricula.CornerRadiusBottomRight = 10;
            this.txtMatricula.CornerRadiusTopLeft = 10;
            this.txtMatricula.CornerRadiusTopRight = 10;
            this.txtMatricula.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMatricula.CursorBlinkRate = 500;
            this.txtMatricula.CursorColor = System.Drawing.Color.Black;
            this.txtMatricula.CursorHeight = 26;
            this.txtMatricula.CursorOffset = 0;
            this.txtMatricula.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtMatricula.CursorWidth = 1;
            this.txtMatricula.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMatricula.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtMatricula.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtMatricula.EnableDropShadow = false;
            this.txtMatricula.FillColor1 = System.Drawing.Color.White;
            this.txtMatricula.FillColor2 = System.Drawing.Color.White;
            this.txtMatricula.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatricula.ForeColor = System.Drawing.Color.White;
            this.txtMatricula.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtMatricula.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtMatricula.IsEnabled = true;
            this.txtMatricula.Location = new System.Drawing.Point(29, 70);
            this.txtMatricula.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtMatricula.Name = "txtMatricula";
            this.txtMatricula.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtMatricula.PlaceholderText = "Matrícula";
            this.txtMatricula.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtMatricula.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtMatricula.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtMatricula.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtMatricula.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtMatricula.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMatricula.ShadowAnimationDuration = 1;
            this.txtMatricula.ShadowBlur = 10;
            this.txtMatricula.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtMatricula.Size = new System.Drawing.Size(210, 36);
            this.txtMatricula.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtMatricula.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMatricula.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtMatricula.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtMatricula.TabIndex = 12;
            this.txtMatricula.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtMatricula.ValidationErrorMessage = "Invalid input.";
            this.txtMatricula.ValidationFunction = null;
            // 
            // txtMarca
            // 
            this.txtMarca.AccessibleDescription = "A customizable text input field.";
            this.txtMarca.AccessibleName = "Text Box";
            this.txtMarca.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtMarca.BackColor = System.Drawing.Color.Transparent;
            this.txtMarca.BlinkCount = 3;
            this.txtMarca.BlinkShadow = false;
            this.txtMarca.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtMarca.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtMarca.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMarca.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMarca.CanShake = true;
            this.txtMarca.ContinuousBlink = false;
            this.txtMarca.CornerRadiusBottomLeft = 10;
            this.txtMarca.CornerRadiusBottomRight = 10;
            this.txtMarca.CornerRadiusTopLeft = 10;
            this.txtMarca.CornerRadiusTopRight = 10;
            this.txtMarca.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMarca.CursorBlinkRate = 500;
            this.txtMarca.CursorColor = System.Drawing.Color.Black;
            this.txtMarca.CursorHeight = 26;
            this.txtMarca.CursorOffset = 0;
            this.txtMarca.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtMarca.CursorWidth = 1;
            this.txtMarca.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMarca.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtMarca.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtMarca.EnableDropShadow = false;
            this.txtMarca.FillColor1 = System.Drawing.Color.White;
            this.txtMarca.FillColor2 = System.Drawing.Color.White;
            this.txtMarca.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMarca.ForeColor = System.Drawing.Color.White;
            this.txtMarca.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtMarca.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtMarca.IsEnabled = true;
            this.txtMarca.Location = new System.Drawing.Point(251, 70);
            this.txtMarca.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtMarca.PlaceholderText = "Marca";
            this.txtMarca.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtMarca.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtMarca.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtMarca.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtMarca.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtMarca.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMarca.ShadowAnimationDuration = 1;
            this.txtMarca.ShadowBlur = 10;
            this.txtMarca.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtMarca.Size = new System.Drawing.Size(210, 36);
            this.txtMarca.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtMarca.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMarca.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtMarca.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtMarca.TabIndex = 11;
            this.txtMarca.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtMarca.ValidationErrorMessage = "Invalid input.";
            this.txtMarca.ValidationFunction = null;
            // 
            // txtModelo
            // 
            this.txtModelo.AccessibleDescription = "A customizable text input field.";
            this.txtModelo.AccessibleName = "Text Box";
            this.txtModelo.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtModelo.BackColor = System.Drawing.Color.Transparent;
            this.txtModelo.BlinkCount = 3;
            this.txtModelo.BlinkShadow = false;
            this.txtModelo.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtModelo.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtModelo.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtModelo.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtModelo.CanShake = true;
            this.txtModelo.ContinuousBlink = false;
            this.txtModelo.CornerRadiusBottomLeft = 10;
            this.txtModelo.CornerRadiusBottomRight = 10;
            this.txtModelo.CornerRadiusTopLeft = 10;
            this.txtModelo.CornerRadiusTopRight = 10;
            this.txtModelo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtModelo.CursorBlinkRate = 500;
            this.txtModelo.CursorColor = System.Drawing.Color.Black;
            this.txtModelo.CursorHeight = 26;
            this.txtModelo.CursorOffset = 0;
            this.txtModelo.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtModelo.CursorWidth = 1;
            this.txtModelo.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtModelo.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtModelo.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtModelo.EnableDropShadow = false;
            this.txtModelo.FillColor1 = System.Drawing.Color.White;
            this.txtModelo.FillColor2 = System.Drawing.Color.White;
            this.txtModelo.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModelo.ForeColor = System.Drawing.Color.White;
            this.txtModelo.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtModelo.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtModelo.IsEnabled = true;
            this.txtModelo.Location = new System.Drawing.Point(29, 120);
            this.txtModelo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtModelo.PlaceholderText = "Modelo";
            this.txtModelo.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtModelo.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtModelo.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtModelo.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtModelo.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtModelo.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtModelo.ShadowAnimationDuration = 1;
            this.txtModelo.ShadowBlur = 10;
            this.txtModelo.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtModelo.Size = new System.Drawing.Size(432, 36);
            this.txtModelo.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtModelo.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtModelo.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtModelo.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtModelo.TabIndex = 10;
            this.txtModelo.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtModelo.ValidationErrorMessage = "Invalid input.";
            this.txtModelo.ValidationFunction = null;
            // 
            // txtPuertas
            // 
            this.txtPuertas.AccessibleDescription = "A customizable text input field.";
            this.txtPuertas.AccessibleName = "Text Box";
            this.txtPuertas.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtPuertas.BackColor = System.Drawing.Color.Transparent;
            this.txtPuertas.BlinkCount = 3;
            this.txtPuertas.BlinkShadow = false;
            this.txtPuertas.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtPuertas.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtPuertas.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPuertas.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPuertas.CanShake = true;
            this.txtPuertas.ContinuousBlink = false;
            this.txtPuertas.CornerRadiusBottomLeft = 10;
            this.txtPuertas.CornerRadiusBottomRight = 10;
            this.txtPuertas.CornerRadiusTopLeft = 10;
            this.txtPuertas.CornerRadiusTopRight = 10;
            this.txtPuertas.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPuertas.CursorBlinkRate = 500;
            this.txtPuertas.CursorColor = System.Drawing.Color.Black;
            this.txtPuertas.CursorHeight = 26;
            this.txtPuertas.CursorOffset = 0;
            this.txtPuertas.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtPuertas.CursorWidth = 1;
            this.txtPuertas.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPuertas.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtPuertas.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtPuertas.EnableDropShadow = false;
            this.txtPuertas.FillColor1 = System.Drawing.Color.White;
            this.txtPuertas.FillColor2 = System.Drawing.Color.White;
            this.txtPuertas.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPuertas.ForeColor = System.Drawing.Color.White;
            this.txtPuertas.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtPuertas.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtPuertas.IsEnabled = true;
            this.txtPuertas.Location = new System.Drawing.Point(29, 170);
            this.txtPuertas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtPuertas.Name = "txtPuertas";
            this.txtPuertas.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtPuertas.PlaceholderText = "Puertas";
            this.txtPuertas.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtPuertas.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtPuertas.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtPuertas.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtPuertas.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPuertas.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPuertas.ShadowAnimationDuration = 1;
            this.txtPuertas.ShadowBlur = 10;
            this.txtPuertas.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtPuertas.Size = new System.Drawing.Size(210, 36);
            this.txtPuertas.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtPuertas.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPuertas.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtPuertas.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtPuertas.TabIndex = 9;
            this.txtPuertas.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtPuertas.ValidationErrorMessage = "Invalid input.";
            this.txtPuertas.ValidationFunction = null;
            // 
            // txtPlazas
            // 
            this.txtPlazas.AccessibleDescription = "A customizable text input field.";
            this.txtPlazas.AccessibleName = "Text Box";
            this.txtPlazas.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtPlazas.BackColor = System.Drawing.Color.Transparent;
            this.txtPlazas.BlinkCount = 3;
            this.txtPlazas.BlinkShadow = false;
            this.txtPlazas.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtPlazas.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtPlazas.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPlazas.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPlazas.CanShake = true;
            this.txtPlazas.ContinuousBlink = false;
            this.txtPlazas.CornerRadiusBottomLeft = 10;
            this.txtPlazas.CornerRadiusBottomRight = 10;
            this.txtPlazas.CornerRadiusTopLeft = 10;
            this.txtPlazas.CornerRadiusTopRight = 10;
            this.txtPlazas.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPlazas.CursorBlinkRate = 500;
            this.txtPlazas.CursorColor = System.Drawing.Color.Black;
            this.txtPlazas.CursorHeight = 26;
            this.txtPlazas.CursorOffset = 0;
            this.txtPlazas.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtPlazas.CursorWidth = 1;
            this.txtPlazas.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPlazas.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtPlazas.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtPlazas.EnableDropShadow = false;
            this.txtPlazas.FillColor1 = System.Drawing.Color.White;
            this.txtPlazas.FillColor2 = System.Drawing.Color.White;
            this.txtPlazas.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlazas.ForeColor = System.Drawing.Color.White;
            this.txtPlazas.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtPlazas.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtPlazas.IsEnabled = true;
            this.txtPlazas.Location = new System.Drawing.Point(251, 170);
            this.txtPlazas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtPlazas.Name = "txtPlazas";
            this.txtPlazas.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtPlazas.PlaceholderText = "Plazas";
            this.txtPlazas.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtPlazas.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtPlazas.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtPlazas.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtPlazas.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPlazas.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPlazas.ShadowAnimationDuration = 1;
            this.txtPlazas.ShadowBlur = 10;
            this.txtPlazas.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtPlazas.Size = new System.Drawing.Size(210, 36);
            this.txtPlazas.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtPlazas.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPlazas.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtPlazas.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtPlazas.TabIndex = 8;
            this.txtPlazas.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtPlazas.ValidationErrorMessage = "Invalid input.";
            this.txtPlazas.ValidationFunction = null;
            // 
            // txtMaletero
            // 
            this.txtMaletero.AccessibleDescription = "A customizable text input field.";
            this.txtMaletero.AccessibleName = "Text Box";
            this.txtMaletero.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtMaletero.BackColor = System.Drawing.Color.Transparent;
            this.txtMaletero.BlinkCount = 3;
            this.txtMaletero.BlinkShadow = false;
            this.txtMaletero.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtMaletero.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtMaletero.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMaletero.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMaletero.CanShake = true;
            this.txtMaletero.ContinuousBlink = false;
            this.txtMaletero.CornerRadiusBottomLeft = 10;
            this.txtMaletero.CornerRadiusBottomRight = 10;
            this.txtMaletero.CornerRadiusTopLeft = 10;
            this.txtMaletero.CornerRadiusTopRight = 10;
            this.txtMaletero.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMaletero.CursorBlinkRate = 500;
            this.txtMaletero.CursorColor = System.Drawing.Color.Black;
            this.txtMaletero.CursorHeight = 26;
            this.txtMaletero.CursorOffset = 0;
            this.txtMaletero.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtMaletero.CursorWidth = 1;
            this.txtMaletero.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMaletero.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtMaletero.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtMaletero.EnableDropShadow = false;
            this.txtMaletero.FillColor1 = System.Drawing.Color.White;
            this.txtMaletero.FillColor2 = System.Drawing.Color.White;
            this.txtMaletero.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaletero.ForeColor = System.Drawing.Color.White;
            this.txtMaletero.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtMaletero.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtMaletero.IsEnabled = true;
            this.txtMaletero.Location = new System.Drawing.Point(29, 220);
            this.txtMaletero.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtMaletero.Name = "txtMaletero";
            this.txtMaletero.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtMaletero.PlaceholderText = "Maletero (L)";
            this.txtMaletero.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtMaletero.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtMaletero.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtMaletero.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtMaletero.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtMaletero.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMaletero.ShadowAnimationDuration = 1;
            this.txtMaletero.ShadowBlur = 10;
            this.txtMaletero.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtMaletero.Size = new System.Drawing.Size(210, 36);
            this.txtMaletero.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtMaletero.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtMaletero.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtMaletero.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtMaletero.TabIndex = 7;
            this.txtMaletero.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtMaletero.ValidationErrorMessage = "Invalid input.";
            this.txtMaletero.ValidationFunction = null;
            // 
            // txtEdad
            // 
            this.txtEdad.AccessibleDescription = "A customizable text input field.";
            this.txtEdad.AccessibleName = "Text Box";
            this.txtEdad.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtEdad.BackColor = System.Drawing.Color.Transparent;
            this.txtEdad.BlinkCount = 3;
            this.txtEdad.BlinkShadow = false;
            this.txtEdad.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtEdad.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtEdad.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtEdad.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtEdad.CanShake = true;
            this.txtEdad.ContinuousBlink = false;
            this.txtEdad.CornerRadiusBottomLeft = 10;
            this.txtEdad.CornerRadiusBottomRight = 10;
            this.txtEdad.CornerRadiusTopLeft = 10;
            this.txtEdad.CornerRadiusTopRight = 10;
            this.txtEdad.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEdad.CursorBlinkRate = 500;
            this.txtEdad.CursorColor = System.Drawing.Color.Black;
            this.txtEdad.CursorHeight = 26;
            this.txtEdad.CursorOffset = 0;
            this.txtEdad.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtEdad.CursorWidth = 1;
            this.txtEdad.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtEdad.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtEdad.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtEdad.EnableDropShadow = false;
            this.txtEdad.FillColor1 = System.Drawing.Color.White;
            this.txtEdad.FillColor2 = System.Drawing.Color.White;
            this.txtEdad.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEdad.ForeColor = System.Drawing.Color.White;
            this.txtEdad.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtEdad.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtEdad.IsEnabled = true;
            this.txtEdad.Location = new System.Drawing.Point(251, 220);
            this.txtEdad.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtEdad.PlaceholderText = "Edad Mínima";
            this.txtEdad.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtEdad.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtEdad.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtEdad.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtEdad.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtEdad.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtEdad.ShadowAnimationDuration = 1;
            this.txtEdad.ShadowBlur = 10;
            this.txtEdad.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtEdad.Size = new System.Drawing.Size(210, 36);
            this.txtEdad.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtEdad.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtEdad.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtEdad.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtEdad.TabIndex = 6;
            this.txtEdad.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtEdad.ValidationErrorMessage = "Invalid input.";
            this.txtEdad.ValidationFunction = null;
            // 
            // txtColor
            // 
            this.txtColor.AccessibleDescription = "A customizable text input field.";
            this.txtColor.AccessibleName = "Text Box";
            this.txtColor.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtColor.BackColor = System.Drawing.Color.Transparent;
            this.txtColor.BlinkCount = 3;
            this.txtColor.BlinkShadow = false;
            this.txtColor.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtColor.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtColor.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtColor.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtColor.CanShake = true;
            this.txtColor.ContinuousBlink = false;
            this.txtColor.CornerRadiusBottomLeft = 10;
            this.txtColor.CornerRadiusBottomRight = 10;
            this.txtColor.CornerRadiusTopLeft = 10;
            this.txtColor.CornerRadiusTopRight = 10;
            this.txtColor.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtColor.CursorBlinkRate = 500;
            this.txtColor.CursorColor = System.Drawing.Color.Black;
            this.txtColor.CursorHeight = 26;
            this.txtColor.CursorOffset = 0;
            this.txtColor.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtColor.CursorWidth = 1;
            this.txtColor.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtColor.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtColor.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtColor.EnableDropShadow = false;
            this.txtColor.FillColor1 = System.Drawing.Color.White;
            this.txtColor.FillColor2 = System.Drawing.Color.White;
            this.txtColor.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColor.ForeColor = System.Drawing.Color.White;
            this.txtColor.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtColor.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtColor.IsEnabled = true;
            this.txtColor.Location = new System.Drawing.Point(29, 270);
            this.txtColor.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtColor.Name = "txtColor";
            this.txtColor.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtColor.PlaceholderText = "Color";
            this.txtColor.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtColor.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtColor.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtColor.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtColor.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtColor.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtColor.ShadowAnimationDuration = 1;
            this.txtColor.ShadowBlur = 10;
            this.txtColor.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtColor.Size = new System.Drawing.Size(210, 36);
            this.txtColor.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtColor.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtColor.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtColor.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtColor.TabIndex = 5;
            this.txtColor.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtColor.ValidationErrorMessage = "Invalid input.";
            this.txtColor.ValidationFunction = null;
            // 
            // txtGrupo
            // 
            this.txtGrupo.AccessibleDescription = "A customizable text input field.";
            this.txtGrupo.AccessibleName = "Text Box";
            this.txtGrupo.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtGrupo.BackColor = System.Drawing.Color.Transparent;
            this.txtGrupo.BlinkCount = 3;
            this.txtGrupo.BlinkShadow = false;
            this.txtGrupo.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtGrupo.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtGrupo.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtGrupo.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtGrupo.CanShake = true;
            this.txtGrupo.ContinuousBlink = false;
            this.txtGrupo.CornerRadiusBottomLeft = 10;
            this.txtGrupo.CornerRadiusBottomRight = 10;
            this.txtGrupo.CornerRadiusTopLeft = 10;
            this.txtGrupo.CornerRadiusTopRight = 10;
            this.txtGrupo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGrupo.CursorBlinkRate = 500;
            this.txtGrupo.CursorColor = System.Drawing.Color.Black;
            this.txtGrupo.CursorHeight = 26;
            this.txtGrupo.CursorOffset = 0;
            this.txtGrupo.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtGrupo.CursorWidth = 1;
            this.txtGrupo.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtGrupo.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtGrupo.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtGrupo.EnableDropShadow = false;
            this.txtGrupo.FillColor1 = System.Drawing.Color.White;
            this.txtGrupo.FillColor2 = System.Drawing.Color.White;
            this.txtGrupo.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGrupo.ForeColor = System.Drawing.Color.White;
            this.txtGrupo.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtGrupo.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtGrupo.IsEnabled = true;
            this.txtGrupo.Location = new System.Drawing.Point(251, 270);
            this.txtGrupo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtGrupo.Name = "txtGrupo";
            this.txtGrupo.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtGrupo.PlaceholderText = "ID Grupo";
            this.txtGrupo.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtGrupo.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtGrupo.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtGrupo.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtGrupo.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtGrupo.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtGrupo.ShadowAnimationDuration = 1;
            this.txtGrupo.ShadowBlur = 10;
            this.txtGrupo.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtGrupo.Size = new System.Drawing.Size(210, 36);
            this.txtGrupo.SolidBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtGrupo.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtGrupo.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtGrupo.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.txtGrupo.TabIndex = 4;
            this.txtGrupo.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtGrupo.ValidationErrorMessage = "Invalid input.";
            this.txtGrupo.ValidationFunction = null;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BorderRadius = 10;
            this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(150)))), ((int)(((byte)(75)))));
            this.btnGuardar.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(251, 480);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(210, 40);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // picFotoCoche
            // 
            this.picFotoCoche.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.picFotoCoche.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFotoCoche.Location = new System.Drawing.Point(29, 370);
            this.picFotoCoche.Name = "picFotoCoche";
            this.picFotoCoche.Size = new System.Drawing.Size(140, 85);
            this.picFotoCoche.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFotoCoche.TabIndex = 11;
            this.picFotoCoche.TabStop = false;
            // 
            // btnElegirFoto
            // 
            this.btnElegirFoto.BorderRadius = 6;
            this.btnElegirFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnElegirFoto.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.btnElegirFoto.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnElegirFoto.ForeColor = System.Drawing.Color.White;
            this.btnElegirFoto.Location = new System.Drawing.Point(180, 395);
            this.btnElegirFoto.Name = "btnElegirFoto";
            this.btnElegirFoto.Size = new System.Drawing.Size(120, 35);
            this.btnElegirFoto.TabIndex = 12;
            this.btnElegirFoto.Text = "Subir Imagen";
            this.btnElegirFoto.Click += new System.EventHandler(this.btnElegirFoto_Click);
            // 
            // cmbEstado
            // 
            this.cmbEstado.BackColor = System.Drawing.Color.Transparent;
            this.cmbEstado.BorderColor = System.Drawing.Color.Transparent;
            this.cmbEstado.BorderRadius = 8;
            this.cmbEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.cmbEstado.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEstado.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEstado.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Bold);
            this.cmbEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.cmbEstado.ItemHeight = 30;
            this.cmbEstado.Items.AddRange(new object[] {
            "Disponible",
            "Mantenimiento",
            "Alquilado"});
            this.cmbEstado.Location = new System.Drawing.Point(251, 320);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(210, 36);
            this.cmbEstado.TabIndex = 13;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BorderRadius = 10;
            this.btnCerrar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.btnCerrar.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(29, 480);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(210, 40);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "Cancelar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // FormAgregarCoche
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(490, 560);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.picFotoCoche);
            this.Controls.Add(this.btnElegirFoto);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.txtGrupo);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtMaletero);
            this.Controls.Add(this.txtPlazas);
            this.Controls.Add(this.txtPuertas);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.txtMarca);
            this.Controls.Add(this.txtMatricula);
            this.Controls.Add(this.lblTituloForm);
            this.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FormAgregarCoche";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Agregar Coche";
            this.Load += new System.EventHandler(this.FormAgregarCoche_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picFotoCoche)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private System.Windows.Forms.Label lblTituloForm;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtMatricula;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtMarca;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtModelo;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtPuertas;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtPlazas;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtMaletero;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtEdad;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtColor;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtGrupo;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private System.Windows.Forms.PictureBox picFotoCoche;
        private Guna.UI2.WinForms.Guna2Button btnElegirFoto;
        private Guna.UI2.WinForms.Guna2ComboBox cmbEstado;
        private Guna.UI2.WinForms.Guna2Button btnCerrar;
    }
}




