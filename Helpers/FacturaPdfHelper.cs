using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using topicos_autosbd.Data;

namespace topicos_autosbd.Helpers
{
    public static class FacturaPdfHelper
    {
        public static void ImprimirFactura(int idFactura)
        {
            DataRow row = ObtenerDatosFactura(idFactura);
            if (row == null)
            {
                MessageBox.Show("No se pudo cargar la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PrintDocument doc = new PrintDocument();
            doc.DocumentName = $"Factura_{idFactura}";

            doc.PrintPage += (sender, e) => DibujarTicket(e.Graphics, row, e.PageBounds);

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 600;
                preview.Height = 800;
                preview.Text = $"Factura #{idFactura} — Vista Previa";
                preview.ShowDialog();
            }
        }


        private static void DibujarTicket(Graphics g, DataRow row, Rectangle page)
        {
            float x = 40, y = 30;
            float w = page.Width - 80;

            // Fuentes
            var fTitulo = new Font("SF Pro Display", 18f, FontStyle.Bold);
            var fSub = new Font("SF Pro Display", 10f, FontStyle.Bold);
            var fNormal = new Font("SF Pro Display", 9f);
            var fSmall = new Font("SF Pro Display", 8f);
            var fTotal = new Font("SF Pro Display", 22f, FontStyle.Bold);
            var brush = Brushes.Black;
            var brushGray = Brushes.Gray;
            var brushGreen = new SolidBrush(Color.FromArgb(30, 140, 60));
            var brushBlue = new SolidBrush(Color.FromArgb(37, 117, 252));

            // ─ Encabezado ──────────────────────────
            g.FillRectangle(brushBlue, x - 10, y - 10, w + 20, 60);
            g.DrawString("Alquiler de Autos", fTitulo, Brushes.White, x, y);
            y += 35;
            //Coloca el titulo con un logo de resources
            g.DrawString("Sistema de Alquiler de Vehículos", fSmall, Brushes.LightGray, x, y);
            y += 35;

            // ─ ID y Fecha ──────────────────────────
            Separador(g, x, ref y, w);
            g.DrawString($"FACTURA  #  {row["ID_FACTURA"]}", fSub, brush, x, y);
            g.DrawString(row["FECHA"].ToString(), fSmall, brushGray, x + 280, y + 3);
            y += 22;
            Separador(g, x, ref y, w);

            // ─ Cliente ─────────────────────────────
            g.DrawString("CLIENTE", fSub, brushBlue, x, y); y += 18;
            Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "Nombre", row["NombreCliente"].ToString());
            Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "CURP", row["ID_CLIENTE"].ToString());
            string tarjeta = row["Tarjeta"] != DBNull.Value ? row["Tarjeta"].ToString() : "Sin tarjeta registrada";
            Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "Tarjeta", tarjeta);
            Separador(g, x, ref y, w);

            // ─ Vehículo ────────────────────────────
            g.DrawString("VEHÍCULO", fSub, brushBlue, x, y); y += 18;
            string auto = row["MARCA"] != DBNull.Value ? $"{row["MARCA"]} {row["MODELO"]}" : "N/A";
            Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "Auto", auto);
            Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "Matrícula", row["MATRICULA"] != DBNull.Value ? row["MATRICULA"].ToString() : "N/A");
            Separador(g, x, ref y, w);

            // ─ Desglose ────────────────────────────
            g.DrawString("DESGLOSE", fSub, brushBlue, x, y); y += 18;
            if (row["DURACION_EN_DIAS"] != DBNull.Value)
            {
                Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "Días de alquiler", row["DURACION_EN_DIAS"].ToString());
                Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "Costo por día", "$" + row["COSTOxDIA"]);
                string[] seguros = { "1 - Básico (+$250)", "2 - Amplio (+$500)", "3 - Premium (+$750)" };
                int si = Convert.ToInt32(row["TIPO_SEG"]) - 1;
                Campo(g, fNormal, fSmall, brush, brushGray, x, ref y, "Seguro", si >= 0 ? seguros[si] : row["TIPO_SEG"].ToString());
            }
            Separador(g, x, ref y, w);

            // ─ Total ───────────────────────────────
            g.DrawString("TOTAL COBRADO", fSub, brush, x, y); y += 5;
            g.DrawString(row["TOTAL"].ToString(), fTotal, brushGreen, x, y); y += 38;
            g.DrawString("✓  " + row["ESTADO_PAGO"].ToString().ToUpper(), fSub, brushGreen, x + 220, y - 35);

            Separador(g, x, ref y, w);

            // ─ Pie ─────────────────────────────────
            g.DrawString("Gracias por elegir AUTORENT.", fSmall, brushGray, x, y); y += 16;
            g.DrawString($"Este documento es su comprobante de pago. ID Alquiler: {row["ID_ALQUILER"]}", fSmall, brushGray, x, y);
        }

        private static void Separador(Graphics g, float x, ref float y, float w)
        {
            y += 5;
            g.DrawLine(Pens.LightGray, x, y, x + w, y);
            y += 10;
        }

        private static void Campo(Graphics g, Font fVal, Font fLabel, Brush bVal, Brush bLabel, float x, ref float y, string label, string valor)
        {
            g.DrawString(label + ":", fLabel, bLabel, x, y);
            g.DrawString(valor, fVal, bVal, x + 130, y);
            y += 18;
        }

        private static DataRow ObtenerDatosFactura(int idFactura)
        {
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string q = @"
                        SELECT F.ID_FACTURA, F.FECHA, F.TOTAL, F.ESTADO_PAGO, F.ID_ALQUILER,
                               C.NOMBRE AS NombreCliente, F.ID_CLIENTE,
                               A.DURACION_EN_DIAS, A.COSTOxDIA, A.TIPO_SEG, A.MATRICULA,
                               CO.MARCA, CO.MODELO,
                               (SELECT TOP 1 TIPO + ' **** ' + ULTIMOS4 FROM TARJETA_PAGO WHERE ID_CLIENTE = F.ID_CLIENTE) AS Tarjeta
                        FROM FACTURA F
                        INNER JOIN CLIENTES C ON F.ID_CLIENTE = C.ID_CLIENTE
                        LEFT JOIN ALQUILER A ON F.ID_ALQUILER = A.ID_ALQUILER
                        LEFT JOIN COCHES CO ON A.MATRICULA = CO.MATRICULA
                        WHERE F.ID_FACTURA = @id";

                    using (SqlCommand cmd = new SqlCommand(q, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idFactura);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                    }
                }
            }
            catch { return null; }
        }
    }
}
