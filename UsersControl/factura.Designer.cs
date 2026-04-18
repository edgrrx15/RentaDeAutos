namespace topicos_autosbd.UsersControl
{
    partial class factura
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.siticoneSearch = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.btnRefrescar = new Guna.UI2.WinForms.Guna2Button();
            this.panelContent = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2VScrollBar1 = new Guna.UI2.WinForms.Guna2VScrollBar();
            this.flowTickets = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTop.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblTitulo);
            this.panelTop.Controls.Add(this.siticoneSearch);
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(12);
            this.panelTop.Size = new System.Drawing.Size(900, 72);
            this.panelTop.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("SF Pro Display", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(24, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(276, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Historial de Facturas";
            // 
            // siticoneSearch
            // 
            this.siticoneSearch.AccessibleDescription = "A customizable text input field.";
            this.siticoneSearch.AccessibleName = "Text Box";
            this.siticoneSearch.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.siticoneSearch.BackColor = System.Drawing.Color.Transparent;
            this.siticoneSearch.BlinkCount = 3;
            this.siticoneSearch.BlinkShadow = false;
            this.siticoneSearch.BorderColor1 = System.Drawing.Color.Transparent;
            this.siticoneSearch.BorderColor2 = System.Drawing.Color.Transparent;
            this.siticoneSearch.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.siticoneSearch.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.siticoneSearch.CanShake = true;
            this.siticoneSearch.ContinuousBlink = false;
            this.siticoneSearch.CornerRadiusBottomLeft = 15;
            this.siticoneSearch.CornerRadiusBottomRight = 15;
            this.siticoneSearch.CornerRadiusTopLeft = 15;
            this.siticoneSearch.CornerRadiusTopRight = 15;
            this.siticoneSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.siticoneSearch.CursorBlinkRate = 500;
            this.siticoneSearch.CursorColor = System.Drawing.Color.LightGray;
            this.siticoneSearch.CursorHeight = 26;
            this.siticoneSearch.CursorOffset = 0;
            this.siticoneSearch.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.siticoneSearch.CursorWidth = 1;
            this.siticoneSearch.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.siticoneSearch.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.siticoneSearch.DisabledTextColor = System.Drawing.Color.Gray;
            this.siticoneSearch.EnableDropShadow = false;
            this.siticoneSearch.FillColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.siticoneSearch.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.siticoneSearch.FillGradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.siticoneSearch.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siticoneSearch.ForeColor = System.Drawing.Color.DimGray;
            this.siticoneSearch.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.siticoneSearch.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.siticoneSearch.IsEnabled = true;
            this.siticoneSearch.Location = new System.Drawing.Point(315, 17);
            this.siticoneSearch.Margin = new System.Windows.Forms.Padding(24);
            this.siticoneSearch.Name = "siticoneSearch";
            this.siticoneSearch.PlaceholderColor = System.Drawing.Color.Gray;
            this.siticoneSearch.PlaceholderText = "Buscar por cliente, factura, matrícula...";
            this.siticoneSearch.ReadOnlyBorderColor1 = System.Drawing.Color.Black;
            this.siticoneSearch.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.siticoneSearch.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.siticoneSearch.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.siticoneSearch.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.siticoneSearch.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.siticoneSearch.ShadowAnimationDuration = 1;
            this.siticoneSearch.ShadowBlur = 10;
            this.siticoneSearch.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.siticoneSearch.Size = new System.Drawing.Size(310, 37);
            this.siticoneSearch.SolidBorderColor = System.Drawing.Color.LightSlateGray;
            this.siticoneSearch.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.siticoneSearch.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.siticoneSearch.SolidFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.siticoneSearch.TabIndex = 2;
            this.siticoneSearch.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.siticoneSearch.TrackSystemTheme = true;
            this.siticoneSearch.ValidationErrorMessage = "Invalid input.";
            this.siticoneSearch.ValidationFunction = null;
            this.siticoneSearch.TextChanged += new System.EventHandler(this.siticoneSearch_TextChanged);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.BorderRadius = 10;
            this.btnRefrescar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefrescar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(117)))), ((int)(((byte)(252)))));
            this.btnRefrescar.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefrescar.ForeColor = System.Drawing.Color.White;
            this.btnRefrescar.Location = new System.Drawing.Point(746, 17);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(130, 37);
            this.btnRefrescar.TabIndex = 1;
            this.btnRefrescar.Text = "↺  Refrescar";
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.guna2VScrollBar1);
            this.panelContent.Controls.Add(this.flowTickets);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 72);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(24);
            this.panelContent.Size = new System.Drawing.Size(900, 528);
            this.panelContent.TabIndex = 0;
            // 
            // guna2VScrollBar1
            // 
            this.guna2VScrollBar1.BindingContainer = this.flowTickets;
            this.guna2VScrollBar1.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2VScrollBar1.FillColor = System.Drawing.Color.Transparent;
            this.guna2VScrollBar1.HoverState.ThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(95)))));
            this.guna2VScrollBar1.InUpdate = false;
            this.guna2VScrollBar1.LargeChange = 10;
            this.guna2VScrollBar1.Location = new System.Drawing.Point(858, 24);
            this.guna2VScrollBar1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.guna2VScrollBar1.Name = "guna2VScrollBar1";
            this.guna2VScrollBar1.ScrollbarSize = 18;
            this.guna2VScrollBar1.Size = new System.Drawing.Size(18, 480);
            this.guna2VScrollBar1.TabIndex = 4;
            this.guna2VScrollBar1.ThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(75)))));
            // 
            // flowTickets
            // 
            this.flowTickets.AutoScroll = true;
            this.flowTickets.BackColor = System.Drawing.Color.Transparent;
            this.flowTickets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowTickets.Location = new System.Drawing.Point(24, 24);
            this.flowTickets.Name = "flowTickets";
            this.flowTickets.Size = new System.Drawing.Size(852, 480);
            this.flowTickets.TabIndex = 3;
            // 
            // factura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTop);
            this.Name = "factura";
            this.Size = new System.Drawing.Size(900, 600);
            this.Load += new System.EventHandler(this.factura_Load);
            this.panelTop.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private SiticoneNetFrameworkUI.SiticoneTextBox siticoneSearch;
        private Guna.UI2.WinForms.Guna2Button btnRefrescar;
        private Guna.UI2.WinForms.Guna2Panel panelContent;
        private Guna.UI2.WinForms.Guna2VScrollBar guna2VScrollBar1;
        private System.Windows.Forms.FlowLayoutPanel flowTickets;
    }
}
