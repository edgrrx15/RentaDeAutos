using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using topicos_autosbd.Data;

namespace topicos_autosbd.UsersControl
{
    public partial class autos : UserControl
    {
        public autos()
        {
            InitializeComponent();
            this.Load += autos_Load;
        }

        private void autos_Load(object sender, EventArgs e)
        {
            AplicarEfectosVisuales();
            MostrarCoches();
        }

        private void AplicarEfectosVisuales()
        {
            flowLayoutAutos.AutoScroll = true;
            
            // Estilizar el textBox
            if (siticoneTextBox1 != null) {
                siticoneTextBox1.SolidFillColor = Color.FromArgb(30, 32, 42);
                siticoneTextBox1.SolidBorderColor = Color.FromArgb(45, 47, 58);
                siticoneTextBox1.ForeColor = Color.White;
            }
        }

        public void MostrarCoches(string filtroBusqueda = "")
        {
            try
            {
                flowLayoutAutos.Controls.Clear();
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "SELECT * FROM COCHES";
                    if (!string.IsNullOrWhiteSpace(filtroBusqueda))
                    {
                        query += " WHERE MATRICULA LIKE @filtro OR MARCA LIKE @filtro OR MODELO LIKE @filtro";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(filtroBusqueda))
                        {
                            cmd.Parameters.AddWithValue("@filtro", "%" + filtroBusqueda + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            //Se repiten las tarjetas segun los datos de la tabla para no hacerlo
                            // a mano, es decir, si hay 10 coches, se crean 10 tarjetas con los datos de cada coche
                            foreach (DataRow row in dt.Rows)
                            {
                                CocheCard tarjeta = new CocheCard();
                                tarjeta.CargarDatos(row);
                                tarjeta.AlquilarClicked += Tarjeta_AlquilarClicked;
                                tarjeta.EditarClicked += Tarjeta_EditarClicked;
                                tarjeta.EliminarClicked += Tarjeta_EliminarClicked;
                                flowLayoutAutos.Controls.Add(tarjeta);
                            }
                            
                            if (dt.Rows.Count == 0 && string.IsNullOrWhiteSpace(filtroBusqueda))
                            {
                                Label lblEmpty = new Label();
                                lblEmpty.Text = "No hay coches registrados en la base de datos.";
                                lblEmpty.ForeColor = Color.DarkGray;
                                lblEmpty.AutoSize = true;
                                lblEmpty.Font = new Font("Segoe UI", 12f);
                                lblEmpty.Margin = new Padding(20);
                                flowLayoutAutos.Controls.Add(lblEmpty);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los autos: {ex.Message} ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Tarjeta_EditarClicked(object sender, EventArgs e)
        {
            if (!(sender is CocheCard tarjeta)) return;

            FormAgregarCoche modal = new FormAgregarCoche(tarjeta.Matricula);

            Form darkOverlay = new Form();
            darkOverlay.StartPosition = FormStartPosition.Manual;
            darkOverlay.FormBorderStyle = FormBorderStyle.None;
            darkOverlay.Opacity = 0.5d;
            darkOverlay.BackColor = Color.Black;
            darkOverlay.ShowInTaskbar = false;
            if (this.ParentForm != null)
            {
                darkOverlay.Size = this.ParentForm.Size;
                darkOverlay.Location = this.ParentForm.Location;
                darkOverlay.Show(this.ParentForm);
                modal.Owner = darkOverlay;
            }
            modal.ShowDialog();
            darkOverlay.Dispose();

            if (modal.Guardado) MostrarCoches();
        }

        private void Tarjeta_EliminarClicked(object sender, EventArgs e)
        {
            if (!(sender is CocheCard tarjeta)) return;
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM COCHES WHERE MATRICULA = @mat", connection))
                {
                    cmd.Parameters.AddWithValue("@mat", tarjeta.Matricula);
                    cmd.ExecuteNonQuery();
                }
                MostrarCoches();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Tarjeta_AlquilarClicked(object sender, EventArgs e)
        {
            if (sender is CocheCard tarjeta)
            {
                if (this.ParentForm is Form1 mainForm)
                {
                    mainForm.IrAAlquilar(tarjeta.Matricula, $"{tarjeta.Marca} {tarjeta.Modelo}", tarjeta.FotoCoche, tarjeta.IdCoche);
                }
            }
        }

        private void siticoneTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                MostrarCoches(siticoneTextBox1.Text.Trim());
            }
        }

        private void btnAgregarAuto_Click(object sender, EventArgs e)
        {
            FormAgregarCoche modal = new FormAgregarCoche();
            
            Form darkOverlay = new Form();
            darkOverlay.StartPosition = FormStartPosition.Manual;
            darkOverlay.FormBorderStyle = FormBorderStyle.None;
            darkOverlay.Opacity = 0.5d;
            darkOverlay.BackColor = Color.Black;
            darkOverlay.ShowInTaskbar = false;
            
            if (this.ParentForm != null)
            {
                darkOverlay.Size = this.ParentForm.Size;
                darkOverlay.Location = this.ParentForm.Location;
                darkOverlay.Show(this.ParentForm);
                modal.Owner = darkOverlay;
            }

            modal.ShowDialog();
            
            darkOverlay.Dispose();

            if (modal.Guardado)
            {
                MostrarCoches();
            }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}