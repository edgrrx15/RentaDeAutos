using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using topicos_autosbd.Data;

namespace topicos_autosbd.UsersControl
{
    public partial class alquilar : UserControl
    {
        public string CocheMatricula { get; private set; }
        public string CocheIDGrupo { get; private set; }

        public alquilar()
        {
            InitializeComponent();
        }

        public void PreCargarCoche(string matricula, string marcaModelo, Image foto, string idGrupo)
        {
            if (string.IsNullOrEmpty(matricula)) return;

            CocheMatricula = matricula;
            CocheIDGrupo = idGrupo;
            lblCoche.Text = marcaModelo;
            lblPlacas.Text = "Placas: " + matricula;
            if (foto != null) picCoche.Image = foto;
            else picCoche.Image = null;

            txtDuracion.Text = "1";
            txtPreciodia.Text = "500";
            calcularTotal(null, null);
        }

        private void alquilar_Load(object sender, EventArgs e)
        {
            CargarClientes();
            calcularTotal(null, null);
        }

        private void CargarClientes()
        {
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT ID_CLIENTE, NOMBRE + ' (' + ID_CLIENTE + ')' AS DisplayName FROM CLIENTES", connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbCliente.DataSource = dt;
                    cmbCliente.DisplayMember = "DisplayName";
                    cmbCliente.ValueMember = "ID_CLIENTE";
                    cmbCliente.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando clientes: " + ex.Message);
            }
        }

        private void calcularTotal(object sender, EventArgs e)
        {
            int dias = 0, costoDia = 0;
            int.TryParse(txtDuracion.Text.Trim(), out dias);
            int.TryParse(txtPreciodia.Text.Trim(), out costoDia);

            int tipoSeg = cmbSeguro.SelectedIndex + 1;
            int seguroCosto = tipoSeg * 250;

            int total = (dias * costoDia) + seguroCosto;
            lblTotalVal.Text = "$" + total.ToString("N2");
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CocheMatricula))
            {
                MessageBox.Show("Debe seleccionar un vehículo desde la pestaña de Autos.", "Oops", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int dias = 0, costoDia = 0;
            if (!int.TryParse(txtDuracion.Text.Trim(), out dias) || !int.TryParse(txtPreciodia.Text.Trim(), out costoDia))
            {
                MessageBox.Show("Duración o Costo no son números válidos.");
                return;
            }

            string idCliente = cmbCliente.SelectedValue.ToString();
            string totalTxt = lblTotalVal.Text;

            // Verificar si el cliente tiene tarjeta registrada
            string infoTarjeta = ObtenerInfoTarjeta(idCliente);

            try
            {
                conexion con = new conexion();
                int idAlquilerGenerado = 0;

                using (SqlConnection connection = con.conectar())
                using (SqlTransaction tr = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERT ALQUILER → obtener ID generado
                        string qInsert = @"INSERT INTO ALQUILER 
                            (DURACION, DURACION_EN_DIAS, TIPO_SEG, COSTOxDIA, FECHA, costoTOTAL, MATRICULA, ID_GRUPO, ID_CLIENTE) 
                            VALUES (@dur, @durDias, @tSeg, @cDia, @fecha, @cTot, @mat, @idg, @idc);
                            SELECT SCOPE_IDENTITY();";

                        using (SqlCommand cmd = new SqlCommand(qInsert, connection, tr))
                        {
                            cmd.Parameters.AddWithValue("@dur", dias + " días");
                            cmd.Parameters.AddWithValue("@durDias", dias.ToString());
                            cmd.Parameters.AddWithValue("@tSeg", cmbSeguro.SelectedIndex + 1);
                            cmd.Parameters.AddWithValue("@cDia", costoDia);
                            cmd.Parameters.AddWithValue("@fecha", DateTime.Now.Date);
                            cmd.Parameters.AddWithValue("@cTot", totalTxt);
                            cmd.Parameters.AddWithValue("@mat", CocheMatricula);
                            cmd.Parameters.AddWithValue("@idg", CocheIDGrupo);
                            cmd.Parameters.AddWithValue("@idc", idCliente);
                            idAlquilerGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. INSERT FACTURA
                        string qFactura = @"INSERT INTO FACTURA (FECHA, ID_CLIENTE, ID_ALQUILER, TOTAL, ESTADO_PAGO)
                                            VALUES (@fecha, @idc, @ida, @total, 'Pagado')";
                        using (SqlCommand cmdF = new SqlCommand(qFactura, connection, tr))
                        {
                            cmdF.Parameters.AddWithValue("@fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmdF.Parameters.AddWithValue("@idc", idCliente);
                            cmdF.Parameters.AddWithValue("@ida", idAlquilerGenerado);
                            cmdF.Parameters.AddWithValue("@total", totalTxt);
                            cmdF.ExecuteNonQuery();
                        }

                        // 3. UPDATE estado coche
                        using (SqlCommand cmd2 = new SqlCommand("UPDATE COCHES SET ESTADO = 'ALQUILADO' WHERE MATRICULA = @mat", connection, tr))
                        {
                            cmd2.Parameters.AddWithValue("@mat", CocheMatricula);
                            cmd2.ExecuteNonQuery();
                        }

                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }

                // Mensaje de cobro simulado
                string msgTarjeta = string.IsNullOrEmpty(infoTarjeta)
                    ? "⚠️ Cliente sin tarjeta registrada. Cobro pendiente."
                    : $"💳 Cobro aplicado a tarjeta {infoTarjeta}";

                MessageBox.Show($"¡Alquiler procesado con éxito!\n\n{msgTarjeta}\n\nTotal: {totalTxt}",
                    "Checkout Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar y navegar a Factura
                string mat = CocheMatricula;
                CocheMatricula = null;
                lblCoche.Text = "Seleccione Vehículo";
                lblPlacas.Text = "No Disponible";
                picCoche.Image = null;
                txtDuracion.Clear();
                txtPreciodia.Clear();
                CargarClientes();

                // Navegar a Factura
                if (this.ParentForm is Form1 mainForm)
                    mainForm.IrAFactura();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error procesando alquiler: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ObtenerInfoTarjeta(string idCliente)
        {
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 TIPO, ULTIMOS4 FROM TARJETA_PAGO WHERE ID_CLIENTE = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", idCliente);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return $"**** **** **** {reader["ULTIMOS4"]} ({reader["TIPO"]})";
                    }
                }
            }
            catch { }
            return string.Empty;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            //se va al boton de clientes
            if (this.ParentForm is Form1 mainForm)
                mainForm.IrAClientes();
        }
    }
}
