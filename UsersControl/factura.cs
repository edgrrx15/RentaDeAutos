using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using topicos_autosbd.Data;

namespace topicos_autosbd.UsersControl
{
    public partial class factura : UserControl
    {
        public int FocusFacturaId { get; set; } = -1;

        // Cache de todos los datos para búsqueda en memoria
        private DataTable _allData = null;

        // Evita re-entradas mientras se carga
        private bool _cargando = false;

        public factura()
        {
            InitializeComponent();
            this.Load += factura_Load;

            // Doble buffer en el FlowPanel para eliminar parpadeo
            SetDoubleBuffer(flowTickets, true);
        }

        /// <summary>Activa WS_EX_COMPOSITED / OptimizedDoubleBuffer en cualquier panel.</summary>
        private static void SetDoubleBuffer(Control ctl, bool enable)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(ctl, enable, null);
        }

        private void factura_Load(object sender, EventArgs e)
        {
            AplicarEfectosVisuales();
            // Carga asíncrona para no bloquear la UI en el primer render
            _ = CargarFacturasAsync();
        }

        private void AplicarEfectosVisuales()
        {
            flowTickets.AutoScroll = true;

            if (siticoneSearch != null)
            {
                siticoneSearch.SolidFillColor   = Color.FromArgb(30, 32, 42);
                siticoneSearch.SolidBorderColor = Color.FromArgb(45, 47, 58);
                siticoneSearch.ForeColor        = Color.White;
            }
        }

        // ── Botón refrescar ─────────────────────────────────────────────
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            siticoneSearch.Text = "";
            _ = CargarFacturasAsync();
        }

        // ── Búsqueda en tiempo real ─────────────────────────────────────
        private void siticoneSearch_TextChanged(object sender, EventArgs e)
        {
            // Solo filtrar en memoria (instantáneo, sin ir a BD)
            AplicarFiltro(siticoneSearch.Text);
        }

        // ── Carga BD en hilo de fondo, sin bloquear la UI ──────────────
        public async Task CargarFacturasAsync()
        {
            if (_cargando) return;
            _cargando = true;

            btnRefrescar.Enabled    = false;
            siticoneSearch.IsEnabled = false;

            // Limpiar tarjetas actuales sin parpadeo
            flowTickets.SuspendLayout();
            flowTickets.Controls.Clear();
            flowTickets.ResumeLayout(false);

            DataTable dt = null;
            try
            {
                // Ir a la BD en un hilo de fondo (Task.Run)
                dt = await Task.Run(() =>
                {
                    conexion con = new conexion();
                    using (SqlConnection connection = con.conectar())
                    {
                        const string query = @"
                            SELECT 
                                F.ID_FACTURA, F.FECHA, F.TOTAL, F.ESTADO_PAGO,
                                C.NOMBRE AS NombreCliente, F.ID_CLIENTE,
                                A.DURACION_EN_DIAS, A.COSTOxDIA, A.TIPO_SEG, A.MATRICULA,
                                CO.MARCA, CO.MODELO,
                                (SELECT TOP 1 TIPO + ' **** ' + ULTIMOS4 
                                 FROM TARJETA_PAGO WHERE ID_CLIENTE = F.ID_CLIENTE) AS Tarjeta
                            FROM FACTURA F
                            INNER JOIN CLIENTES C ON F.ID_CLIENTE = C.ID_CLIENTE
                            LEFT JOIN ALQUILER A ON F.ID_ALQUILER = A.ID_ALQUILER
                            LEFT JOIN COCHES CO ON A.MATRICULA = CO.MATRICULA
                            ORDER BY F.ID_FACTURA DESC";

                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable result = new DataTable();
                            da.Fill(result);
                            return result;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando facturas: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cargando = false;
                btnRefrescar.Enabled     = true;
                siticoneSearch.IsEnabled = true;
            }

            _allData = dt;
            AplicarFiltro(siticoneSearch?.Text ?? "");
        }

        // Mantener compatibilidad con llamadas síncronas (ej: desde EliminarClicked)
        public void CargarFacturas() => _ = CargarFacturasAsync();

        // ── Dibuja las tarjetas que coincidan con el filtro ─────────────
        private void AplicarFiltro(string texto)
        {
            // Suspender layout y pintura para evitar parpadeo
            flowTickets.SuspendLayout();
            this.SuspendLayout();

            try
            {
                flowTickets.Controls.Clear();

                if (_allData == null || _allData.Rows.Count == 0)
                {
                    MostrarMensajeVacio("No hay facturas registradas aún.");
                    return;
                }

                string q = texto?.Trim().ToLower() ?? "";
                int encontradas = 0;

                foreach (DataRow row in _allData.Rows)
                {
                    bool coincide = q == ""
                        || row["ID_FACTURA"].ToString().Contains(q)
                        || row["NombreCliente"].ToString().ToLower().Contains(q)
                        || row["ID_CLIENTE"].ToString().ToLower().Contains(q)
                        || (row["MATRICULA"] != DBNull.Value && row["MATRICULA"].ToString().ToLower().Contains(q))
                        || (row["MARCA"] != DBNull.Value && row["MARCA"].ToString().ToLower().Contains(q))
                        || (row["MODELO"] != DBNull.Value && row["MODELO"].ToString().ToLower().Contains(q));

                    if (!coincide) continue;

                    bool esReciente = row["ID_FACTURA"] != DBNull.Value
                        && Convert.ToInt32(row["ID_FACTURA"]) == FocusFacturaId;

                    var card = new FacturaCard();
                    card.CargarDatos(row, esReciente);
                    card.EliminarClicked += (s, ev) => CargarFacturas();

                    flowTickets.Controls.Add(card);
                    encontradas++;
                }

                if (encontradas == 0)
                    MostrarMensajeVacio($"No se encontraron facturas para \"{texto}\".");
            }
            finally
            {
                // Siempre reanudar, incluso si hubo excepción
                flowTickets.ResumeLayout(true);
                this.ResumeLayout(true);
            }
        }

        // ── Muestra un label de estado vacío ──────────────────────────
        private void MostrarMensajeVacio(string msg)
        {
            var lbl = new Label
            {
                Text      = msg,
                ForeColor = Color.Gray,
                Font      = new Font("Segoe UI", 12f),
                AutoSize  = true,
                Margin    = new Padding(20)
            };
            flowTickets.Controls.Add(lbl);
        }
    }
}
