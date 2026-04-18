using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using topicos_autosbd.Data;

namespace topicos_autosbd.UsersControl
{
    public partial class cliente : UserControl
    {
        public cliente()
        {
            InitializeComponent();
            this.Load += cliente_Load;
        }

        private void botonEditar_Click(object sender, EventArgs e)
        {
            panelEditar.Visible = true;
        }

        private void botonCancelarEdicion_Click(object sender, EventArgs e)
        {
            panelEditar.Visible = false;
            LimpiarCamposEdicion();
        }

        public void ValidarCurp(string curp)
        {
            string patron = @"^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$";
            Regex rx = new Regex(patron, RegexOptions.Compiled | RegexOptions.IgnoreCase);

            if (string.IsNullOrEmpty(curp) || !rx.IsMatch(curp.ToUpper()))
            {
                MessageBox.Show("El ID (CURP) ingresado no tiene un formato válido. Por favor, ingrese un CURP correcto.", "Formato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void botonGuardarCliente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idTextBoxAgregar.Text) ||
                string.IsNullOrWhiteSpace(nombreTextBox.Text) ||
                string.IsNullOrWhiteSpace(direccionTextBox.Text) ||
                string.IsNullOrWhiteSpace(telefonoTextBox.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "INSERT INTO CLIENTES (ID_CLIENTE, NOMBRE, DIRECCION, TELEFONO) VALUES (@id, @nombre, @direccion, @telefono)";
                    using (SqlCommand altas = new SqlCommand(query, connection))
                    {
                        altas.Parameters.AddWithValue("@id", idTextBoxAgregar.Text.Trim());
                        altas.Parameters.AddWithValue("@nombre", nombreTextBox.Text.Trim());
                        altas.Parameters.AddWithValue("@direccion", direccionTextBox.Text.Trim());
                        altas.Parameters.AddWithValue("@telefono", telefonoTextBox.Text.Trim());
                        altas.ExecuteNonQuery();
                    }

                    // Guardar tarjeta si se proporcionó
                    GuardarTarjeta(connection, idTextBoxAgregar.Text.Trim());
                }

                ValidarCurp(idTextBoxAgregar.Text.Trim());
                MessageBox.Show("Cliente guardado con exito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarListaCliente();
                if (idComboBoxEdicion != null)
                {
                    idComboBoxEdicion.DropDown += (s, ev) => CargarCurpsComboBox();
                    idComboBoxEdicion.SelectedIndexChanged += idComboBoxEdicion_SelectedIndexChanged;
                }
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarTarjeta(SqlConnection connection, string idCliente)
        {
            string numTarjeta = txtNumTarjeta.Text.Trim().Replace(" ", "");
            if (string.IsNullOrEmpty(numTarjeta) || numTarjeta.Length < 4) return;

            // Hash SHA-256 del número completo (nunca guardamos en claro)
            string hash;
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(numTarjeta));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                hash = sb.ToString();
            }

            string ultimos4 = numTarjeta.Substring(numTarjeta.Length - 4);
            string tipo = cmbTipoTarjeta.SelectedItem?.ToString() ?? "CREDITO";
            string fechaExp = txtFechaExp.Text.Trim();
            string titular = txtTitularTarjeta.Text.Trim();

            string qTarjeta = @"INSERT INTO TARJETA_PAGO 
                (TIPO, HASH_NUMERO, ULTIMOS4, FECHA_EXP, TITULAR, ID_CLIENTE)
                VALUES (@tipo, @hash, @ult4, @fexp, @titular, @idc)";

            using (SqlCommand cmd = new SqlCommand(qTarjeta, connection))
            {
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@ult4", ultimos4);
                cmd.Parameters.AddWithValue("@fexp", string.IsNullOrEmpty(fechaExp) ? DBNull.Value : (object)fechaExp);
                cmd.Parameters.AddWithValue("@titular", string.IsNullOrEmpty(titular) ? DBNull.Value : (object)titular);
                cmd.Parameters.AddWithValue("@idc", idCliente);
                cmd.ExecuteNonQuery();
            }
        }

        public void LimpiarCampos()
        {
            if (nombreTextBox != null) nombreTextBox.Clear();
            if (direccionTextBox != null) direccionTextBox.Clear();
            if (telefonoTextBox != null) telefonoTextBox.Clear();
            if (txtNumTarjeta != null) txtNumTarjeta.Clear();
            if (txtFechaExp != null) txtFechaExp.Clear();
            if (txtTitularTarjeta != null) txtTitularTarjeta.Clear();
        }

        private void CargarCurpsComboBox()
        {
            if (idComboBoxEdicion == null) return;
            try
            {
                idComboBoxEdicion.Items.Clear();
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "SELECT ID_CLIENTE FROM CLIENTES";
                    using (SqlCommand cargar = new SqlCommand(query, connection))
                    using (SqlDataReader reader = cargar.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            idComboBoxEdicion.Items.Add(reader["ID_CLIENTE"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar CURPs: " + ex.Message);
            }
        }

        private void idComboBoxEdicion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (idComboBoxEdicion.SelectedItem == null) return;

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "SELECT * FROM CLIENTES WHERE ID_CLIENTE = @id";
                    using (SqlCommand cargar = new SqlCommand(query, connection))
                    {
                        cargar.Parameters.AddWithValue("@id", idComboBoxEdicion.SelectedItem.ToString());
                        using (SqlDataReader reader = cargar.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nombreTextBoxEdicion.Text = reader["NOMBRE"].ToString();
                                direccionTextBoxEdicion.Text = reader["DIRECCION"].ToString();
                                telefonoTextBoxEdicion.Text = reader["TELEFONO"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos del cliente: " + ex.Message);
            }
        }

        private void LimpiarCamposEdicion()
        {
            if (nombreTextBoxEdicion != null) nombreTextBoxEdicion.Clear();
            if (direccionTextBoxEdicion != null) direccionTextBoxEdicion.Clear();
            if (telefonoTextBoxEdicion != null) telefonoTextBoxEdicion.Clear();
        }

        public void MostrarListaCliente()
        {
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "SELECT * FROM CLIENTES";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, connection))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dataGridView1 == null) return;
                        dataGridView1.RowTemplate.Height = 45;
                        dataGridView1.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            dataGridView1.Visible = true; // Se mantiene visible aunque est vaco para no romper UI
                            if (buscarClienteTextBox != null) buscarClienteTextBox.Visible = true;
                        }
                        else
                        {
                            dataGridView1.Visible = true;
                            if (buscarClienteTextBox != null) buscarClienteTextBox.Visible = true;
                        }

                        // Configuraci�n Modernizada y Dark Mode (Original Oficina)
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        dataGridView1.DefaultCellStyle.Padding = new Padding(12, 0, 5, 0);
                        dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 0, 0);

                        try
                        {
                            if (dataGridView1.Columns["ID_CLIENTE"] != null)
                            {
                                dataGridView1.Columns["ID_CLIENTE"].HeaderText = "CURP";
                                dataGridView1.Columns["ID_CLIENTE"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                                dataGridView1.Columns["ID_CLIENTE"].Width = 140;
                            }
                        }
                        catch { }

                        try { if (dataGridView1.Columns["NOMBRE"] != null) dataGridView1.Columns["NOMBRE"].HeaderText = "Nombre"; } catch { }
                        try { if (dataGridView1.Columns["DIRECCION"] != null) dataGridView1.Columns["DIRECCION"].HeaderText = "Direccion"; } catch { }
                        try { if (dataGridView1.Columns["TELEFONO"] != null) dataGridView1.Columns["TELEFONO"].HeaderText = "Telefono"; } catch { }

                        // 5. COLORES Y L�NEAS LIMPIAS (Dark Mode original de oficina)
                        dataGridView1.BorderStyle = BorderStyle.None;
                        dataGridView1.BackgroundColor = Color.FromArgb(18, 19, 27);
                        dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                        dataGridView1.GridColor = Color.FromArgb(35, 36, 45);

                        dataGridView1.EnableHeadersVisualStyles = false;
                        dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                        dataGridView1.ColumnHeadersHeight = 50;

                        dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 27, 36);
                        dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(160, 165, 180);
                        dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
                        dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(25, 27, 36);

                        dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(21, 23, 31);
                        dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(220, 220, 230);
                        dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 11);

                        dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(21, 23, 31);
                        dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 117, 252);

                        dataGridView1.RowHeadersVisible = false;
                        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                        dataGridView1.AllowUserToAddRows = false;
                        dataGridView1.AllowUserToResizeRows = false;
                        dataGridView1.ReadOnly = true;
                        dataGridView1.ScrollBars = ScrollBars.Vertical;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message} ", "Error de conexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarDisenoFino()
        {
            if (guna2Panel3 != null)
            {
                guna2Panel3.Dock = DockStyle.Fill;
                guna2Panel3.BringToFront();
            }

            if (guna2Panel2 != null)
            {
                guna2Panel2.AutoScroll = true;
            }

            if (guna2VScrollBar2 != null)
            {
                guna2VScrollBar2.BindingContainer = guna2Panel2;
                guna2VScrollBar2.FillColor = Color.Transparent;
                guna2VScrollBar2.ThumbColor = Color.FromArgb(60, 60, 75);
                guna2VScrollBar2.HoverState.ThumbColor = Color.FromArgb(80, 80, 95);
                guna2VScrollBar2.BorderRadius = 4;
                guna2VScrollBar2.Margin = new Padding(0, 0, 0, 8);
            }

            EstilizarControles(this);

            if (buscarClienteTextBox != null)
            {
                buscarClienteTextBox.Dock = DockStyle.Top;
                buscarClienteTextBox.BringToFront();
                buscarClienteTextBox.SolidFillColor = Color.FromArgb(30, 32, 42);
                buscarClienteTextBox.SolidBorderColor = Color.FromArgb(45, 47, 58);
                buscarClienteTextBox.ForeColor = Color.White;
            }
            if (dataGridView1 != null)
            {
                dataGridView1.BringToFront();
            }
        }

        private void EstilizarControles(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is SiticoneNetFrameworkUI.SiticoneTextBox tb)
                {
                    tb.FillColor1 = Color.Transparent;
                    tb.FillColor2 = Color.Transparent;

                    tb.SolidFillColor = Color.FromArgb(26, 28, 38);
                    tb.SolidBorderColor = Color.FromArgb(43, 45, 55);
                    tb.SolidBorderFocusColor = Color.FromArgb(37, 117, 252);
                    tb.SolidBorderHoverColor = Color.FromArgb(100, 100, 120);
                    tb.ForeColor = Color.White;
                }
                if (c.HasChildren)
                {
                    EstilizarControles(c);
                }
            }
        }

        private void cliente_Load(object sender, EventArgs e)
        {
            AplicarDisenoFino();
            MostrarListaCliente();
            if (idComboBoxEdicion != null)
            {
                idComboBoxEdicion.DropDown += (s, ev) => CargarCurpsComboBox();
                idComboBoxEdicion.SelectedIndexChanged += idComboBoxEdicion_SelectedIndexChanged;
            }
            if (dataGridView1 != null)
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        private void botonGuardarEdicionCliente_Click(object sender, EventArgs e)
        {
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "UPDATE CLIENTES SET NOMBRE = @nombre, DIRECCION = @direccion, TELEFONO = @telefono WHERE ID_CLIENTE = @id";
                    using (SqlCommand editar = new SqlCommand(query, connection))
                    {
                        editar.Parameters.AddWithValue("@id", idComboBoxEdicion.SelectedItem.ToString());
                        editar.Parameters.AddWithValue("@nombre", nombreTextBoxEdicion.Text.Trim());
                        editar.Parameters.AddWithValue("@direccion", direccionTextBoxEdicion.Text.Trim());
                        editar.Parameters.AddWithValue("@telefono", telefonoTextBoxEdicion.Text.Trim());
                        editar.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cliente editado con exito.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarListaCliente();
                if (idComboBoxEdicion != null)
                {
                    idComboBoxEdicion.DropDown += (s, ev) => CargarCurpsComboBox();
                    idComboBoxEdicion.SelectedIndexChanged += idComboBoxEdicion_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void idComboBoxEdicion_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idComboBoxEdicion.Text))
            {
                LimpiarCamposEdicion();
                return;
            }
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "SELECT * FROM CLIENTES WHERE ID_CLIENTE = @id";
                    using (SqlCommand cargar = new SqlCommand(query, connection))
                    {
                        cargar.Parameters.AddWithValue("@id", idComboBoxEdicion.Text.Trim());
                        using (SqlDataReader reader = cargar.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nombreTextBoxEdicion.Text = reader["NOMBRE"].ToString();
                                direccionTextBoxEdicion.Text = reader["DIRECCION"].ToString();
                                telefonoTextBoxEdicion.Text = reader["TELEFONO"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No se encontro ningun cliente con el ID: " + idComboBoxEdicion.Text, "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LimpiarCamposEdicion();
                                idComboBoxEdicion.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void botonEliminarCliente_Click(object sender, EventArgs e)
        {
            // Cargar CURPs en el combo antes de mostrar el panel
            CargarCurpsComboEliminar();
            panelBorrar.Visible = true;
        }

        private void CargarCurpsComboEliminar()
        {
            if (idClienteEliminarCombo == null) return;
            idClienteEliminarCombo.Items.Clear();
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                using (SqlCommand cmd = new SqlCommand("SELECT ID_CLIENTE, NOMBRE FROM CLIENTES ORDER BY NOMBRE", connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Mostrar "CURP – Nombre" para que sea legible
                        idClienteEliminarCombo.Items.Add(
                            reader["ID_CLIENTE"].ToString() + "  –  " + reader["NOMBRE"].ToString());
                    }
                }
                if (idClienteEliminarCombo.Items.Count > 0)
                    idClienteEliminarCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            panelBorrar.Visible = false;
        }

        private void botonEliminar_Click(object sender, EventArgs e)
        {
            if (idClienteEliminarCombo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccione el cliente que desea eliminar.",
                    "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Extraer solo el CURP (antes del " –  ")
            string seleccion = idClienteEliminarCombo.SelectedItem.ToString();
            string idCliente = seleccion.Contains("  –  ")
                ? seleccion.Substring(0, seleccion.IndexOf("  –  ")).Trim()
                : seleccion.Trim();

            var confirmacion = MessageBox.Show(
                $"¿Seguro que desea eliminar al cliente con CURP:\n{idCliente}?\n\n" +
                "Se eliminarán también sus alquileres y tarjetas asociados.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes) return;

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {

                    // 1. Eliminar facturas ligadas a los alquileres del cliente
                    using (SqlCommand cmd = new SqlCommand(
                        @"DELETE FROM FACTURA WHERE ID_ALQUILER IN 
                          (SELECT ID_ALQUILER FROM ALQUILER WHERE ID_CLIENTE = @id)",
                        connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Eliminar alquileres del cliente
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM ALQUILER WHERE ID_CLIENTE = @id", connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        cmd.ExecuteNonQuery();
                    }

                    // 3. Eliminar tarjetas del cliente
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM TARJETA_PAGO WHERE ID_CLIENTE = @id", connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        cmd.ExecuteNonQuery();
                    }

                    // 4. Finalmente eliminar el cliente
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM CLIENTES WHERE ID_CLIENTE = @id", connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idCliente);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cliente eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                panelBorrar.Visible = false;
                MostrarListaCliente();
                CargarCurpsComboBox(); // Refrescar combo de edición también
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el cliente: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buscarClienteTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (string.IsNullOrWhiteSpace(buscarClienteTextBox.Text))
                {
                    MostrarListaCliente();
                    if (idComboBoxEdicion != null)
                    {
                        idComboBoxEdicion.DropDown += (s, ev) => CargarCurpsComboBox();
                        idComboBoxEdicion.SelectedIndexChanged += idComboBoxEdicion_SelectedIndexChanged;
                    }
                    return;
                }

                try
                {
                    conexion con = new conexion();
                    using (SqlConnection connection = con.conectar())
                    {
                        string query = "SELECT * FROM CLIENTES WHERE NOMBRE LIKE @busqueda OR DIRECCION LIKE @busqueda OR ID_CLIENTE LIKE @busqueda";
                        using (SqlDataAdapter consulta = new SqlDataAdapter(query, connection))
                        {
                            consulta.SelectCommand.Parameters.AddWithValue("@busqueda", "%" + buscarClienteTextBox.Text.Trim() + "%");
                            DataTable dt = new DataTable();
                            consulta.Fill(dt);
                            dataGridView1.DataSource = dt;

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("No se encontraron clientes que coincidan con la busqueda: " + buscarClienteTextBox.Text, "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                MostrarListaCliente();
                                if (idComboBoxEdicion != null)
                                {
                                    idComboBoxEdicion.DropDown += (s, ev) => CargarCurpsComboBox();
                                    idComboBoxEdicion.SelectedIndexChanged += idComboBoxEdicion_SelectedIndexChanged;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtFechaExp_Click(object sender, EventArgs e)
        {

        }

        private void idComboBoxEdicion_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}



