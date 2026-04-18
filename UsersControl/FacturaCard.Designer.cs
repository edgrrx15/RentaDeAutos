namespace topicos_autosbd.UsersControl
{
    partial class FacturaCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblFacturaId = new System.Windows.Forms.Label();
            this.sep1 = new System.Windows.Forms.Panel();
            this.lblFechaKey = new System.Windows.Forms.Label();
            this.lblFechaValor = new System.Windows.Forms.Label();
            this.sep2 = new System.Windows.Forms.Panel();
            this.lblClienteKey = new System.Windows.Forms.Label();
            this.lblClienteValor = new System.Windows.Forms.Label();
            this.lblCurpKey = new System.Windows.Forms.Label();
            this.lblCurpValor = new System.Windows.Forms.Label();
            this.lblTarjetaKey = new System.Windows.Forms.Label();
            this.lblTarjetaValor = new System.Windows.Forms.Label();
            this.sep3 = new System.Windows.Forms.Panel();
            this.lblVehiculoKey = new System.Windows.Forms.Label();
            this.lblVehiculoValor = new System.Windows.Forms.Label();
            this.lblMatriculaKey = new System.Windows.Forms.Label();
            this.lblMatriculaValor = new System.Windows.Forms.Label();
            this.sep4 = new System.Windows.Forms.Panel();
            this.lblDiasKey = new System.Windows.Forms.Label();
            this.lblDiasValor = new System.Windows.Forms.Label();
            this.lblCostoDiaKey = new System.Windows.Forms.Label();
            this.lblCostoDiaValor = new System.Windows.Forms.Label();
            this.lblSeguroKey = new System.Windows.Forms.Label();
            this.lblSeguroValor = new System.Windows.Forms.Label();
            this.sep5 = new System.Windows.Forms.Panel();
            this.lblTotalKey = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.sep6 = new System.Windows.Forms.Panel();
            this.btnImprimir = new Guna.UI2.WinForms.Guna2Button();
            this.btnEliminar = new Guna.UI2.WinForms.Guna2Button();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCard
            // 
            this.panelCard.BackColor = System.Drawing.Color.Transparent;
            this.panelCard.BorderRadius = 12;
            this.panelCard.Controls.Add(this.lblFacturaId);
            this.panelCard.Controls.Add(this.sep1);
            this.panelCard.Controls.Add(this.lblFechaKey);
            this.panelCard.Controls.Add(this.lblFechaValor);
            this.panelCard.Controls.Add(this.sep2);
            this.panelCard.Controls.Add(this.lblClienteKey);
            this.panelCard.Controls.Add(this.lblClienteValor);
            this.panelCard.Controls.Add(this.lblCurpKey);
            this.panelCard.Controls.Add(this.lblCurpValor);
            this.panelCard.Controls.Add(this.lblTarjetaKey);
            this.panelCard.Controls.Add(this.lblTarjetaValor);
            this.panelCard.Controls.Add(this.sep3);
            this.panelCard.Controls.Add(this.lblVehiculoKey);
            this.panelCard.Controls.Add(this.lblVehiculoValor);
            this.panelCard.Controls.Add(this.lblMatriculaKey);
            this.panelCard.Controls.Add(this.lblMatriculaValor);
            this.panelCard.Controls.Add(this.sep4);
            this.panelCard.Controls.Add(this.lblDiasKey);
            this.panelCard.Controls.Add(this.lblDiasValor);
            this.panelCard.Controls.Add(this.lblCostoDiaKey);
            this.panelCard.Controls.Add(this.lblCostoDiaValor);
            this.panelCard.Controls.Add(this.lblSeguroKey);
            this.panelCard.Controls.Add(this.lblSeguroValor);
            this.panelCard.Controls.Add(this.sep5);
            this.panelCard.Controls.Add(this.lblTotalKey);
            this.panelCard.Controls.Add(this.lblTotal);
            this.panelCard.Controls.Add(this.lblEstado);
            this.panelCard.Controls.Add(this.sep6);
            this.panelCard.Controls.Add(this.btnImprimir);
            this.panelCard.Controls.Add(this.btnEliminar);
            this.panelCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(22)))), ((int)(((byte)(24)))), ((int)(((byte)(32)))));
            this.panelCard.Location = new System.Drawing.Point(0, 0);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(320, 460);
            this.panelCard.TabIndex = 0;
            // 
            // lblFacturaId
            // 
            this.lblFacturaId.BackColor = System.Drawing.Color.Transparent;
            this.lblFacturaId.Font = new System.Drawing.Font("SF Pro Display", 13F, System.Drawing.FontStyle.Bold);
            this.lblFacturaId.ForeColor = System.Drawing.Color.White;
            this.lblFacturaId.Location = new System.Drawing.Point(3, 17);
            this.lblFacturaId.Name = "lblFacturaId";
            this.lblFacturaId.Size = new System.Drawing.Size(305, 24);
            this.lblFacturaId.TabIndex = 0;
            this.lblFacturaId.Text = "  FACTURA #0";
            // 
            // sep1
            // 
            this.sep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.sep1.Location = new System.Drawing.Point(12, 44);
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(296, 1);
            this.sep1.TabIndex = 1;
            // 
            // lblFechaKey
            // 
            this.lblFechaKey.BackColor = System.Drawing.Color.Transparent;
            this.lblFechaKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblFechaKey.ForeColor = System.Drawing.Color.Gray;
            this.lblFechaKey.Location = new System.Drawing.Point(12, 52);
            this.lblFechaKey.Name = "lblFechaKey";
            this.lblFechaKey.Size = new System.Drawing.Size(100, 16);
            this.lblFechaKey.TabIndex = 2;
            this.lblFechaKey.Text = "Fecha:";
            // 
            // lblFechaValor
            // 
            this.lblFechaValor.AutoEllipsis = true;
            this.lblFechaValor.BackColor = System.Drawing.Color.Transparent;
            this.lblFechaValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFechaValor.ForeColor = System.Drawing.Color.White;
            this.lblFechaValor.Location = new System.Drawing.Point(115, 52);
            this.lblFechaValor.Name = "lblFechaValor";
            this.lblFechaValor.Size = new System.Drawing.Size(190, 16);
            this.lblFechaValor.TabIndex = 3;
            this.lblFechaValor.Text = "01/01/2026 09:00";
            // 
            // sep2
            // 
            this.sep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.sep2.Location = new System.Drawing.Point(12, 76);
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(296, 1);
            this.sep2.TabIndex = 4;
            // 
            // lblClienteKey
            // 
            this.lblClienteKey.BackColor = System.Drawing.Color.Transparent;
            this.lblClienteKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblClienteKey.ForeColor = System.Drawing.Color.Gray;
            this.lblClienteKey.Location = new System.Drawing.Point(12, 84);
            this.lblClienteKey.Name = "lblClienteKey";
            this.lblClienteKey.Size = new System.Drawing.Size(100, 16);
            this.lblClienteKey.TabIndex = 5;
            this.lblClienteKey.Text = "Cliente:";
            // 
            // lblClienteValor
            // 
            this.lblClienteValor.AutoEllipsis = true;
            this.lblClienteValor.BackColor = System.Drawing.Color.Transparent;
            this.lblClienteValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblClienteValor.ForeColor = System.Drawing.Color.White;
            this.lblClienteValor.Location = new System.Drawing.Point(115, 84);
            this.lblClienteValor.Name = "lblClienteValor";
            this.lblClienteValor.Size = new System.Drawing.Size(190, 16);
            this.lblClienteValor.TabIndex = 6;
            this.lblClienteValor.Text = "Nombre Cliente";
            // 
            // lblCurpKey
            // 
            this.lblCurpKey.BackColor = System.Drawing.Color.Transparent;
            this.lblCurpKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblCurpKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblCurpKey.Location = new System.Drawing.Point(12, 106);
            this.lblCurpKey.Name = "lblCurpKey";
            this.lblCurpKey.Size = new System.Drawing.Size(100, 16);
            this.lblCurpKey.TabIndex = 7;
            this.lblCurpKey.Text = "CURP:";
            // 
            // lblCurpValor
            // 
            this.lblCurpValor.AutoEllipsis = true;
            this.lblCurpValor.BackColor = System.Drawing.Color.Transparent;
            this.lblCurpValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCurpValor.ForeColor = System.Drawing.Color.LightGray;
            this.lblCurpValor.Location = new System.Drawing.Point(115, 106);
            this.lblCurpValor.Name = "lblCurpValor";
            this.lblCurpValor.Size = new System.Drawing.Size(190, 16);
            this.lblCurpValor.TabIndex = 8;
            this.lblCurpValor.Text = "CURP00000000";
            // 
            // lblTarjetaKey
            // 
            this.lblTarjetaKey.BackColor = System.Drawing.Color.Transparent;
            this.lblTarjetaKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblTarjetaKey.ForeColor = System.Drawing.Color.Gray;
            this.lblTarjetaKey.Location = new System.Drawing.Point(12, 128);
            this.lblTarjetaKey.Name = "lblTarjetaKey";
            this.lblTarjetaKey.Size = new System.Drawing.Size(100, 16);
            this.lblTarjetaKey.TabIndex = 9;
            this.lblTarjetaKey.Text = "Tarjeta:";
            // 
            // lblTarjetaValor
            // 
            this.lblTarjetaValor.AutoEllipsis = true;
            this.lblTarjetaValor.BackColor = System.Drawing.Color.Transparent;
            this.lblTarjetaValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTarjetaValor.ForeColor = System.Drawing.Color.LightGray;
            this.lblTarjetaValor.Location = new System.Drawing.Point(115, 128);
            this.lblTarjetaValor.Name = "lblTarjetaValor";
            this.lblTarjetaValor.Size = new System.Drawing.Size(190, 16);
            this.lblTarjetaValor.TabIndex = 10;
            this.lblTarjetaValor.Text = "VISA **** 1234";
            // 
            // sep3
            // 
            this.sep3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.sep3.Location = new System.Drawing.Point(12, 152);
            this.sep3.Name = "sep3";
            this.sep3.Size = new System.Drawing.Size(296, 1);
            this.sep3.TabIndex = 11;
            // 
            // lblVehiculoKey
            // 
            this.lblVehiculoKey.BackColor = System.Drawing.Color.Transparent;
            this.lblVehiculoKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblVehiculoKey.ForeColor = System.Drawing.Color.Gray;
            this.lblVehiculoKey.Location = new System.Drawing.Point(12, 160);
            this.lblVehiculoKey.Name = "lblVehiculoKey";
            this.lblVehiculoKey.Size = new System.Drawing.Size(100, 16);
            this.lblVehiculoKey.TabIndex = 12;
            this.lblVehiculoKey.Text = "Vehiculo:";
            // 
            // lblVehiculoValor
            // 
            this.lblVehiculoValor.AutoEllipsis = true;
            this.lblVehiculoValor.BackColor = System.Drawing.Color.Transparent;
            this.lblVehiculoValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblVehiculoValor.ForeColor = System.Drawing.Color.White;
            this.lblVehiculoValor.Location = new System.Drawing.Point(115, 160);
            this.lblVehiculoValor.Name = "lblVehiculoValor";
            this.lblVehiculoValor.Size = new System.Drawing.Size(190, 16);
            this.lblVehiculoValor.TabIndex = 13;
            this.lblVehiculoValor.Text = "Marca Modelo";
            // 
            // lblMatriculaKey
            // 
            this.lblMatriculaKey.BackColor = System.Drawing.Color.Transparent;
            this.lblMatriculaKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblMatriculaKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblMatriculaKey.Location = new System.Drawing.Point(12, 182);
            this.lblMatriculaKey.Name = "lblMatriculaKey";
            this.lblMatriculaKey.Size = new System.Drawing.Size(100, 16);
            this.lblMatriculaKey.TabIndex = 14;
            this.lblMatriculaKey.Text = "Matricula:";
            // 
            // lblMatriculaValor
            // 
            this.lblMatriculaValor.AutoEllipsis = true;
            this.lblMatriculaValor.BackColor = System.Drawing.Color.Transparent;
            this.lblMatriculaValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMatriculaValor.ForeColor = System.Drawing.Color.LightGray;
            this.lblMatriculaValor.Location = new System.Drawing.Point(115, 182);
            this.lblMatriculaValor.Name = "lblMatriculaValor";
            this.lblMatriculaValor.Size = new System.Drawing.Size(190, 16);
            this.lblMatriculaValor.TabIndex = 15;
            this.lblMatriculaValor.Text = "ABC-123";
            // 
            // sep4
            // 
            this.sep4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.sep4.Location = new System.Drawing.Point(12, 206);
            this.sep4.Name = "sep4";
            this.sep4.Size = new System.Drawing.Size(296, 1);
            this.sep4.TabIndex = 16;
            // 
            // lblDiasKey
            // 
            this.lblDiasKey.BackColor = System.Drawing.Color.Transparent;
            this.lblDiasKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblDiasKey.ForeColor = System.Drawing.Color.Gray;
            this.lblDiasKey.Location = new System.Drawing.Point(12, 214);
            this.lblDiasKey.Name = "lblDiasKey";
            this.lblDiasKey.Size = new System.Drawing.Size(100, 16);
            this.lblDiasKey.TabIndex = 17;
            this.lblDiasKey.Text = "Dias:";
            // 
            // lblDiasValor
            // 
            this.lblDiasValor.BackColor = System.Drawing.Color.Transparent;
            this.lblDiasValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDiasValor.ForeColor = System.Drawing.Color.White;
            this.lblDiasValor.Location = new System.Drawing.Point(115, 214);
            this.lblDiasValor.Name = "lblDiasValor";
            this.lblDiasValor.Size = new System.Drawing.Size(190, 16);
            this.lblDiasValor.TabIndex = 18;
            this.lblDiasValor.Text = "5 dias";
            // 
            // lblCostoDiaKey
            // 
            this.lblCostoDiaKey.BackColor = System.Drawing.Color.Transparent;
            this.lblCostoDiaKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblCostoDiaKey.ForeColor = System.Drawing.Color.Gray;
            this.lblCostoDiaKey.Location = new System.Drawing.Point(12, 236);
            this.lblCostoDiaKey.Name = "lblCostoDiaKey";
            this.lblCostoDiaKey.Size = new System.Drawing.Size(100, 16);
            this.lblCostoDiaKey.TabIndex = 19;
            this.lblCostoDiaKey.Text = "Costo/dia:";
            // 
            // lblCostoDiaValor
            // 
            this.lblCostoDiaValor.BackColor = System.Drawing.Color.Transparent;
            this.lblCostoDiaValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCostoDiaValor.ForeColor = System.Drawing.Color.White;
            this.lblCostoDiaValor.Location = new System.Drawing.Point(115, 236);
            this.lblCostoDiaValor.Name = "lblCostoDiaValor";
            this.lblCostoDiaValor.Size = new System.Drawing.Size(190, 16);
            this.lblCostoDiaValor.TabIndex = 20;
            this.lblCostoDiaValor.Text = "$0.00 MXN";
            // 
            // lblSeguroKey
            // 
            this.lblSeguroKey.BackColor = System.Drawing.Color.Transparent;
            this.lblSeguroKey.Font = new System.Drawing.Font("SF Pro Text", 8F);
            this.lblSeguroKey.ForeColor = System.Drawing.Color.Gray;
            this.lblSeguroKey.Location = new System.Drawing.Point(12, 258);
            this.lblSeguroKey.Name = "lblSeguroKey";
            this.lblSeguroKey.Size = new System.Drawing.Size(100, 16);
            this.lblSeguroKey.TabIndex = 21;
            this.lblSeguroKey.Text = "Seguro:";
            // 
            // lblSeguroValor
            // 
            this.lblSeguroValor.AutoEllipsis = true;
            this.lblSeguroValor.BackColor = System.Drawing.Color.Transparent;
            this.lblSeguroValor.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSeguroValor.ForeColor = System.Drawing.Color.White;
            this.lblSeguroValor.Location = new System.Drawing.Point(115, 258);
            this.lblSeguroValor.Name = "lblSeguroValor";
            this.lblSeguroValor.Size = new System.Drawing.Size(190, 16);
            this.lblSeguroValor.TabIndex = 22;
            this.lblSeguroValor.Text = "1 - Basico";
            // 
            // sep5
            // 
            this.sep5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.sep5.Location = new System.Drawing.Point(12, 282);
            this.sep5.Name = "sep5";
            this.sep5.Size = new System.Drawing.Size(296, 1);
            this.sep5.TabIndex = 23;
            // 
            // lblTotalKey
            // 
            this.lblTotalKey.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalKey.Font = new System.Drawing.Font("SF Pro Text", 7.5F);
            this.lblTotalKey.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalKey.Location = new System.Drawing.Point(12, 290);
            this.lblTotalKey.Name = "lblTotalKey";
            this.lblTotalKey.Size = new System.Drawing.Size(130, 14);
            this.lblTotalKey.TabIndex = 24;
            this.lblTotalKey.Text = "TOTAL A PAGAR";
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("SF Pro Display", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblTotal.Location = new System.Drawing.Point(12, 304);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(296, 34);
            this.lblTotal.TabIndex = 25;
            this.lblTotal.Text = "$0.00";
            this.lblTotal.UseCompatibleTextRendering = true;
            // 
            // lblEstado
            // 
            this.lblEstado.BackColor = System.Drawing.Color.Transparent;
            this.lblEstado.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblEstado.Location = new System.Drawing.Point(12, 340);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(296, 16);
            this.lblEstado.TabIndex = 26;
            this.lblEstado.Text = "● PAGADO";
            this.lblEstado.UseCompatibleTextRendering = true;
            // 
            // sep6
            // 
            this.sep6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.sep6.Location = new System.Drawing.Point(12, 364);
            this.sep6.Name = "sep6";
            this.sep6.Size = new System.Drawing.Size(296, 1);
            this.sep6.TabIndex = 27;
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.Transparent;
            this.btnImprimir.BorderColor = System.Drawing.Color.Transparent;
            this.btnImprimir.BorderRadius = 8;
            this.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(58)))));
            this.btnImprimir.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Image = global::topicos_autosbd.Properties.Resources.guardarr;
            this.btnImprimir.Location = new System.Drawing.Point(12, 372);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(296, 34);
            this.btnImprimir.TabIndex = 28;
            this.btnImprimir.Text = "Imprimir / ver PDF";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Transparent;
            this.btnEliminar.BorderRadius = 8;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnEliminar.Font = new System.Drawing.Font("SF Pro Text", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Image = global::topicos_autosbd.Properties.Resources.icons8_delete_29;
            this.btnEliminar.Location = new System.Drawing.Point(12, 414);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(296, 34);
            this.btnEliminar.TabIndex = 29;
            this.btnEliminar.Text = "Eliminar Factura";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // FacturaCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panelCard);
            this.Margin = new System.Windows.Forms.Padding(12);
            this.MaximumSize = new System.Drawing.Size(320, 460);
            this.MinimumSize = new System.Drawing.Size(320, 460);
            this.Name = "FacturaCard";
            this.Size = new System.Drawing.Size(320, 460);
            this.panelCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel panelCard;
        private System.Windows.Forms.Label lblFacturaId;
        private System.Windows.Forms.Panel sep1;
        private System.Windows.Forms.Label lblFechaKey;
        private System.Windows.Forms.Label lblFechaValor;
        private System.Windows.Forms.Panel sep2;
        private System.Windows.Forms.Label lblClienteKey;
        private System.Windows.Forms.Label lblClienteValor;
        private System.Windows.Forms.Label lblCurpKey;
        private System.Windows.Forms.Label lblCurpValor;
        private System.Windows.Forms.Label lblTarjetaKey;
        private System.Windows.Forms.Label lblTarjetaValor;
        private System.Windows.Forms.Panel sep3;
        private System.Windows.Forms.Label lblVehiculoKey;
        private System.Windows.Forms.Label lblVehiculoValor;
        private System.Windows.Forms.Label lblMatriculaKey;
        private System.Windows.Forms.Label lblMatriculaValor;
        private System.Windows.Forms.Panel sep4;
        private System.Windows.Forms.Label lblDiasKey;
        private System.Windows.Forms.Label lblDiasValor;
        private System.Windows.Forms.Label lblCostoDiaKey;
        private System.Windows.Forms.Label lblCostoDiaValor;
        private System.Windows.Forms.Label lblSeguroKey;
        private System.Windows.Forms.Label lblSeguroValor;
        private System.Windows.Forms.Panel sep5;
        private System.Windows.Forms.Label lblTotalKey;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Panel sep6;
        private Guna.UI2.WinForms.Guna2Button btnImprimir;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
    }
}
