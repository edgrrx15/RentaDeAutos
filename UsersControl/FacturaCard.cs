using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using topicos_autosbd.Helpers;

namespace topicos_autosbd.UsersControl
{
    public partial class FacturaCard : UserControl
    {
        public int IdFactura { get; private set; }

        public event EventHandler ImprimirClicked;
        public event EventHandler EliminarClicked;

        public FacturaCard()
        {
            InitializeComponent();
            // Doble buffer para eliminar parpadeo al renderizar
            this.SetStyle(
                System.Windows.Forms.ControlStyles.OptimizedDoubleBuffer |
                System.Windows.Forms.ControlStyles.AllPaintingInWmPaint |
                System.Windows.Forms.ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        public void CargarDatos(DataRow row, bool esReciente = false)
        {
            // ── ID ──────────────────────────────────────────────────────
            IdFactura = ToInt(row["ID_FACTURA"]);
            lblFacturaId.Text = $"  FACTURA #{IdFactura}";

            // ── Fecha ────────────────────────────────────────────────────
            if (row["FECHA"] != DBNull.Value)
            {
                if (DateTime.TryParse(row["FECHA"].ToString(), out DateTime fecha))
                    lblFechaValor.Text = fecha.ToString("dd/MM/yyyy  HH:mm");
                else
                    lblFechaValor.Text = row["FECHA"].ToString();
            }
            else
            {
                lblFechaValor.Text = "—";
            }

            // ── Cliente ──────────────────────────────────────────────────
            lblClienteValor.Text = Safe(row, "NombreCliente");
            lblCurpValor.Text    = Safe(row, "ID_CLIENTE");
            lblTarjetaValor.Text = (row["Tarjeta"] != DBNull.Value && row["Tarjeta"].ToString() != "")
                ? row["Tarjeta"].ToString()
                : "Sin tarjeta registrada";

            // ── Vehículo ─────────────────────────────────────────────────
            string marca     = Safe(row, "MARCA");
            string modelo    = Safe(row, "MODELO");
            string matricula = Safe(row, "MATRICULA");

            lblVehiculoValor.Text  = (marca != "" && modelo != "") ? $"{marca} {modelo}" : "N/A";
            lblMatriculaValor.Text = matricula != "" ? matricula : "N/A";

            // ── Desglose ─────────────────────────────────────────────────
            if (row["DURACION_EN_DIAS"] != DBNull.Value)
            {
                lblDiasValor.Text = ToInt(row["DURACION_EN_DIAS"]) + " días";

                if (row["COSTOxDIA"] != DBNull.Value &&
                    decimal.TryParse(row["COSTOxDIA"].ToString(), out decimal costo))
                    lblCostoDiaValor.Text = "$" + costo.ToString("N2");
                else
                    lblCostoDiaValor.Text = Safe(row, "COSTOxDIA", "N/A");

                if (row["TIPO_SEG"] != DBNull.Value &&
                    int.TryParse(row["TIPO_SEG"].ToString(), out int seg) &&
                    seg >= 1 && seg <= 3)
                {
                    string[] seguros = { "1 - Basico", "2 - Amplio", "3 - Premium" };
                    lblSeguroValor.Text = seguros[seg - 1];
                }
                else
                {
                    lblSeguroValor.Text = Safe(row, "TIPO_SEG", "N/A");
                }
            }
            else
            {
                lblDiasValor.Text     = "N/A";
                lblCostoDiaValor.Text = "N/A";
                lblSeguroValor.Text   = "N/A";
            }

            // ── Total ─────────────────────────────────────────────────────
            if (row["TOTAL"] != DBNull.Value &&
                decimal.TryParse(row["TOTAL"].ToString(), out decimal total))
                lblTotal.Text = "$" + total.ToString("N2");
            else
                lblTotal.Text = Safe(row, "TOTAL", "$0.00");

            // ── Estado de pago ────────────────────────────────────────────
            string estadoPago = Safe(row, "ESTADO_PAGO").ToUpper();
            lblEstado.Text = $"● {estadoPago}";
            lblEstado.ForeColor = estadoPago == "PAGADO"
                ? Color.FromArgb(46, 204, 113)
                : Color.FromArgb(255, 170, 0);

            // ── Resaltar factura recién generada ─────────────────────────
            if (esReciente)
                panelCard.BackColor = Color.FromArgb(25, 37, 117, 252);

            btnImprimir.Tag = IdFactura;
        }

        // ── Botón imprimir ────────────────────────────────────────────────
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            ImprimirClicked?.Invoke(this, EventArgs.Empty);
            FacturaPdfHelper.ImprimirFactura(IdFactura);
        }

        // ── Botón eliminar — confirmación antes de borrar ─────────────────
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string cliente = lblClienteValor.Text;
            var res = MessageBox.Show(
                $"¿Está seguro de que desea eliminar la FACTURA #{IdFactura}?\n\n" +
                $"Cliente: {cliente}\n" +
                $"Total: {lblTotal.Text}\n\n" +
                "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);   // "No" es el default para evitar accidentes

            if (res != DialogResult.Yes) return;

            try
            {
                var con = new topicos_autosbd.Data.conexion();
                using (var connection = con.conectar())
                using (var cmd = new SqlCommand(
                    "DELETE FROM FACTURA WHERE ID_FACTURA = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", IdFactura);
                    cmd.ExecuteNonQuery();
                }

                EliminarClicked?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar la factura: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ──────────────────────────────────────────────────────
        private static string Safe(DataRow row, string col, string fallback = "")
        {
            if (!row.Table.Columns.Contains(col)) return fallback;
            return row[col] == DBNull.Value ? fallback : row[col].ToString();
        }

        private static int ToInt(object val)
        {
            if (val == null || val == DBNull.Value) return 0;
            return int.TryParse(val.ToString(), out int r) ? r : 0;
        }
    }
}
