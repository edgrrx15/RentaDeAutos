using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using topicos_autosbd.Data;

namespace topicos_autosbd.UsersControl
{
    public partial class grupoCarros : UserControl
    {
        public grupoCarros()
        {
            InitializeComponent();

        }

        private void grupoCarros_Load(object sender, EventArgs e)
        {
            AplicarDisenoFino();
            MostrarListaGrupos();

            if (dataGridView1 != null)
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        private void botonEditar_Click(object sender, EventArgs e)
        {
            if (panelEditar != null)
                panelEditar.Visible = true;
        }

        private void botonCancelarEdicion_Click(object sender, EventArgs e)
        {
            if (panelEditar != null)
                panelEditar.Visible = false;

            LimpiarCamposEdicion();
        }

        private void botonEliminarGrupo_Click(object sender, EventArgs e)
        {
            if (panelBorrar != null)
                panelBorrar.Visible = true;
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            if (panelBorrar != null)
                panelBorrar.Visible = false;
        }

        private void botonGuardarGrupo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nombreTextBox.Text) ||
                string.IsNullOrWhiteSpace(descripcionTextBox.Text))
            {
                MessageBox.Show(
                    "Por favor, complete todos los campos antes de guardar.",
                    "Campos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "INSERT INTO GRUPO (GRUPO, DESCRIPCION) VALUES (@grupo, @descripcion)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@grupo", nombreTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("@descripcion", descripcionTextBox.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Grupo guardado con éxito.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MostrarListaGrupos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar el grupo: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void botonGuardarEdicionGrupo_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(idTextBoxEdicion.Text.Trim(), out int idGrupo))
            {
                MessageBox.Show(
                    "Ingrese un ID válido para editar.",
                    "ID inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(nombreTextBoxEdicion.Text) ||
                string.IsNullOrWhiteSpace(descripcionTextBoxEdicion.Text))
            {
                MessageBox.Show(
                    "Complete todos los campos antes de guardar la edición.",
                    "Campos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = @"UPDATE GRUPO
                                     SET GRUPO = @grupo,
                                         DESCRIPCION = @descripcion
                                     WHERE ID_GRUPO = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idGrupo);
                        cmd.Parameters.AddWithValue("@grupo", nombreTextBoxEdicion.Text.Trim());
                        cmd.Parameters.AddWithValue("@descripcion", descripcionTextBoxEdicion.Text.Trim());

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            MessageBox.Show(
                                "No se encontró ningún grupo con ese ID.",
                                "No encontrado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Grupo editado con éxito.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MostrarListaGrupos();
                LimpiarCamposEdicion();

                if (panelEditar != null)
                    panelEditar.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al editar el grupo: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void idTextBoxEdicion_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idTextBoxEdicion.Text))
            {
                LimpiarCamposEdicion();
                return;
            }

            if (!int.TryParse(idTextBoxEdicion.Text.Trim(), out int idGrupo))
            {
                MessageBox.Show(
                    "Ingrese un ID válido.",
                    "ID inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                LimpiarCamposEdicion();
                idTextBoxEdicion.Focus();
                return;
            }

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "SELECT GRUPO, DESCRIPCION FROM GRUPO WHERE ID_GRUPO = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idGrupo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nombreTextBoxEdicion.Text = reader["GRUPO"].ToString();
                                descripcionTextBoxEdicion.Text = reader["DESCRIPCION"].ToString();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "No se encontró ningún grupo con el ID: " + idGrupo,
                                    "No encontrado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                LimpiarCamposEdicion();
                                idTextBoxEdicion.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar el grupo: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void botonEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(idGrupoEliminarTextBox.Text.Trim(), out int idGrupo))
            {
                MessageBox.Show(
                    "Por favor, ingrese un ID válido del grupo que desea eliminar.",
                    "ID inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro de que desea eliminar este grupo?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "DELETE FROM GRUPO WHERE ID_GRUPO = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idGrupo);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            MessageBox.Show(
                                "No se encontró ningún grupo con ese ID.",
                                "No encontrado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Grupo eliminado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MostrarListaGrupos();

                if (panelBorrar != null)
                    panelBorrar.Visible = false;

                if (idGrupoEliminarTextBox != null)
                    idGrupoEliminarTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el grupo: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buscarGrupoTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;

            if (string.IsNullOrWhiteSpace(buscarGrupoTextBox.Text))
            {
                MostrarListaGrupos();
                return;
            }

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = @"SELECT ID_GRUPO, GRUPO, DESCRIPCION
                                     FROM GRUPO
                                     WHERE GRUPO LIKE @busqueda
                                        OR DESCRIPCION LIKE @busqueda
                                        OR CAST(ID_GRUPO AS VARCHAR(20)) LIKE @busqueda";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, connection))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@busqueda", "%" + buscarGrupoTextBox.Text.Trim() + "%");

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;
                        ConfigurarDataGridView();

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "No se encontraron grupos que coincidan con la búsqueda: " + buscarGrupoTextBox.Text,
                                "Sin resultados",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            MostrarListaGrupos();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar grupo: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void MostrarListaGrupos()
        {
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string query = "SELECT ID_GRUPO, GRUPO, DESCRIPCION FROM GRUPO";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, connection))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dataGridView1 == null)
                            return;

                        dataGridView1.DataSource = dt;
                        dataGridView1.Visible = true;

                        if (buscarGrupoTextBox != null)
                            buscarGrupoTextBox.Visible = true;

                        ConfigurarDataGridView();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error de conexión: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigurarDataGridView()
        {
            if (dataGridView1 == null)
                return;

            dataGridView1.RowTemplate.Height = 45;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.DefaultCellStyle.Padding = new Padding(12, 0, 5, 0);
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 0, 0);

            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.FromArgb(18, 19, 27);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(35, 36, 45);

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeight = 50;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 27, 36);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(160, 165, 180);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("SF Pro Display", 10.5f, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(25, 27, 36);

            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(21, 23, 31);
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(220, 220, 230);
            dataGridView1.DefaultCellStyle.Font = new Font("SF Pro Display", 11);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(21, 23, 31);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 117, 252);

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.ScrollBars = ScrollBars.Vertical;

            if (dataGridView1.Columns["ID_GRUPO"] != null)
            {
                dataGridView1.Columns["ID_GRUPO"].HeaderText = "ID";
                dataGridView1.Columns["ID_GRUPO"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["ID_GRUPO"].Width = 60;
            }

            if (dataGridView1.Columns["GRUPO"] != null)
            {
                dataGridView1.Columns["GRUPO"].HeaderText = "Grupo";
                dataGridView1.Columns["GRUPO"].Width = 80;
            }

            if (dataGridView1.Columns["DESCRIPCION"] != null)
                dataGridView1.Columns["DESCRIPCION"].HeaderText = "Descripción";
        }

        public void LimpiarCampos()
        {
            if (nombreTextBox != null)
                nombreTextBox.Clear();

            if (descripcionTextBox != null)
                descripcionTextBox.Clear();
        }

        private void LimpiarCamposEdicion()
        {
            if (idTextBoxEdicion != null)
                idTextBoxEdicion.Clear();

            if (nombreTextBoxEdicion != null)
                nombreTextBoxEdicion.Clear();

            if (descripcionTextBoxEdicion != null)
                descripcionTextBoxEdicion.Clear();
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

            if (guna2VScrollBar2 != null && guna2Panel2 != null)
            {
                guna2VScrollBar2.BindingContainer = guna2Panel2;
                guna2VScrollBar2.FillColor = Color.Transparent;
                guna2VScrollBar2.ThumbColor = Color.FromArgb(60, 60, 75);
                guna2VScrollBar2.HoverState.ThumbColor = Color.FromArgb(80, 80, 95);
                guna2VScrollBar2.BorderRadius = 4;
                guna2VScrollBar2.Margin = new Padding(0, 0, 0, 8);
            }

            EstilizarControles(this);

            if (buscarGrupoTextBox != null)
            {
                buscarGrupoTextBox.Dock = DockStyle.Top;
                buscarGrupoTextBox.BringToFront();
                buscarGrupoTextBox.SolidFillColor = Color.FromArgb(30, 32, 42);
                buscarGrupoTextBox.SolidBorderColor = Color.FromArgb(45, 47, 58);
                buscarGrupoTextBox.ForeColor = Color.White;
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
                    EstilizarControles(c);
            }
        }
    }
}
