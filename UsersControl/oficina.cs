using System;
using System.Drawing; // Necesario para los colores
using System.Windows.Forms;
using topicos_autosbd.Data;
using System.Data.SqlClient;
using System.Data;

namespace topicos_autosbd
{
    public partial class oficina : UserControl
    {
        public oficina()
        {
            InitializeComponent();
            this.Load += oficina_Load;
        }

        private void botonEditar_Click(object sender, EventArgs e)
        {
            panelEditar.Visible = true;
        }

        private void botonCancelarEdicion_Click(object sender, EventArgs e)
        {
            panelEditar.Visible = false;
        }

        private void botonGuardarOficina_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nombreTextBox.Text) ||
                string.IsNullOrWhiteSpace(ciudadTextBox.Text) ||
                string.IsNullOrWhiteSpace(codigoPostalTextBox.Text) ||
                string.IsNullOrWhiteSpace(telefonoTextBox.Text) ||
                string.IsNullOrWhiteSpace(calleTextBox.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conexion con = new conexion();
                SqlConnection conexion = con.conectar();

                string query = "INSERT INTO OFICINA (CIUDAD, CALLE, CP, NOMBRE, TELEFONO) " +
                               "VALUES (@ciudad, @calle, @cp, @nombre, @telefono)";

                SqlCommand altas = new SqlCommand(query, conexion);
                altas.Parameters.AddWithValue("@nombre", nombreTextBox.Text.Trim());
                altas.Parameters.AddWithValue("@ciudad", ciudadTextBox.Text.Trim());
                altas.Parameters.AddWithValue("@cp", codigoPostalTextBox.Text.Trim());
                altas.Parameters.AddWithValue("@telefono", telefonoTextBox.Text.Trim());
                altas.Parameters.AddWithValue("@calle", calleTextBox.Text.Trim());
                altas.ExecuteNonQuery();

                MessageBox.Show("Oficina guardada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarListaOficina();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la oficina: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LimpiarCampos()
        {
            nombreTextBox.Clear();
            ciudadTextBox.Clear();
            codigoPostalTextBox.Clear();
            telefonoTextBox.Clear();
            calleTextBox.Clear();
        }

        public void MostrarListaOficina()
        {
            try
            {
                conexion con = new conexion();
                SqlConnection conexion = con.conectar();

                string query = "SELECT * FROM OFICINA";

                SqlDataAdapter da = new SqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // 1. TRUCO IMPORTANTE: Asignar altura de filas ANTES de poner el DataSource
                dataGridView1.RowTemplate.Height = 45; // Filas más altas para que no se vea apretado

                dataGridView1.DataSource = dt;
                conexion.Close();

                // Si no hay datos, ocultar y salir
                if (dt.Rows.Count == 0)
                {
                    dataGridView1.Visible = false;
                    buscarOficinaTextBox.Visible = false;
                    return; // Nos salimos para no aplicar estilos en vano
                }
                else
                {
                    dataGridView1.Visible = true;
                    buscarOficinaTextBox.Visible = true;
                }

                // =========================================================
                // DISEÑO MODERNO Y ESPACIADO (APPLE UI)
                // =========================================================

                // 2. QUE OCUPE TODO EL ESPACIO
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // 3. ALINEACIÓN Y PADDING (Para que el texto no choque con las líneas)
                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                // (Izquierda, Arriba, Derecha, Abajo). Esto empuja el texto 12px a la derecha.
                dataGridView1.DefaultCellStyle.Padding = new Padding(12, 0, 5, 0);
                dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 0, 0);

                // 4. RENOMBRAR CABECERAS Y AJUSTAR TAMAÑOS
                try
                {
                    dataGridView1.Columns["ID_OFICINA"].HeaderText = "ID";

                    // --- AQUÍ ESTÁ LA MAGIA PARA HACERLA MÁS CHICA ---
                    dataGridView1.Columns["ID_OFICINA"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // Quitamos el relleno automático
                    dataGridView1.Columns["ID_OFICINA"].Width = 40; // Ponle el tamaño en píxeles que prefieras (50 o 60 está bien)
                }
                catch { }

                try { dataGridView1.Columns["CIUDAD"].HeaderText = "Ciudad"; } catch { }
                try { dataGridView1.Columns["CALLE"].HeaderText = "Calle"; } catch { }

                try
                {
                    dataGridView1.Columns["CP"].HeaderText = "C.P.";
                    // Si también quieres hacer más chico el Código Postal, haz lo mismo:
                    dataGridView1.Columns["CP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dataGridView1.Columns["CP"].Width = 80;
                }
                catch { }

                try { dataGridView1.Columns["NOMBRE"].HeaderText = "Sucursal"; } catch { }
                try { dataGridView1.Columns["TELEFONO"].HeaderText = "Teléfono"; } catch { }
                // 5. COLORES Y LÍNEAS LIMPIAS (Dark Mode)
                dataGridView1.BorderStyle = BorderStyle.None;
                dataGridView1.BackgroundColor = Color.FromArgb(18, 19, 27); // Fondo casi negro elegante, combina con el menú lateral

                // Líneas horizontales muy tenues para separar filas
                dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dataGridView1.GridColor = Color.FromArgb(35, 36, 45); // Lineas divisorias sutiles

                // 6. ESTILOS DE LETRA Y FONDOS
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dataGridView1.ColumnHeadersHeight = 50; 

                // Cabeceras oscuras con texto gris claro (Estilo Dashboard moderno)
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 27, 36);
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(160, 165, 180);
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold); 
                dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(25, 27, 36);

                // Filas normales (Dark mode interior)
                dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(21, 23, 31);
                dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(220, 220, 230);
                dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 11); 

                // Fila seleccionada (Sin recuadro de fondo)
                dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(21, 23, 31); // Igual al panel oscuro
                dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 117, 252); // Solo cambia el color de texto para notar selección

                // 7. COMPORTAMIENTO
                dataGridView1.RowHeadersVisible = false; // Sin columna extra a la izquierda
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToResizeRows = false;
                dataGridView1.ReadOnly = true; 
                dataGridView1.ScrollBars = ScrollBars.Vertical; // Quita el scroll horizontal de la tabla

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message} ", "Error de conexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AplicarDisenoFino()
        {
            // --- CORRECCIÓN DE LAYOUT ---
            // Esto asegura que la tabla ocupe absolutamente TODO el espacio a la derecha,
            // llenando visualmente el espacio sin cortarse vertical u horizontalmente.
            guna2Panel3.Dock = DockStyle.Fill;
            guna2Panel3.BringToFront(); 

            // Aplicar estilo de cajas de texto
            EstilizarControles(this);

            // Perfeccionar la búsqueda
            buscarOficinaTextBox.SolidFillColor = Color.FromArgb(30, 32, 42);
            buscarOficinaTextBox.SolidBorderColor = Color.FromArgb(45, 47, 58);
            buscarOficinaTextBox.ForeColor = Color.White;
        }

        private void EstilizarControles(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is SiticoneNetFrameworkUI.SiticoneTextBox tb)
                {
                    // Desactivar gradientes raros y colores rosados
                    tb.FillColor1 = Color.Transparent;
                    tb.FillColor2 = Color.Transparent;
                    
                    // Asegurar modo oscuro elegante
                    tb.SolidFillColor = Color.FromArgb(26, 28, 38);
                    tb.SolidBorderColor = Color.FromArgb(43, 45, 55);
                    tb.SolidBorderFocusColor = Color.FromArgb(37, 117, 252); // Azul brillante al dar clic
                    tb.SolidBorderHoverColor = Color.FromArgb(100, 100, 120);
                    tb.ForeColor = Color.White;
                }
                
                // Recursión para buscar en paneles hijos
                if (c.HasChildren)
                {
                    EstilizarControles(c);
                }
            }
        }

        private void oficina_Load(object sender, EventArgs e)
        {
            AplicarDisenoFino();
            MostrarListaOficina();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void botonGuardarEdicionOficina_Click_1(object sender, EventArgs e)
        {   
            try
            {
                conexion con = new conexion();
                SqlConnection conexion = con.conectar();
                string query = "UPDATE OFICINA SET CIUDAD = @ciudad, CALLE = @calle, CP = @cp, NOMBRE = @nombre, TELEFONO = @telefono " +
                               "WHERE ID_OFICINA = @id";
                SqlCommand editar = new SqlCommand(query, conexion);
                editar.Parameters.AddWithValue("@id", idTextBoxEdicion.Text.Trim());
                editar.Parameters.AddWithValue("@nombre", nombreTextBoxEdicion.Text.Trim());
                editar.Parameters.AddWithValue("@ciudad", ciudadTextBoxEdicion.Text.Trim());
                editar.Parameters.AddWithValue("@cp", codigoPostalTextBoxEdicion.Text.Trim());
                editar.Parameters.AddWithValue("@telefono", telefonoTextBoxEdicion.Text.Trim());
                editar.Parameters.AddWithValue("@calle", calleTextBoxEdicion.Text.Trim());
                editar.ExecuteNonQuery();
                MessageBox.Show("Oficina editada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarListaOficina();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar la oficina: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void idTextBoxEdicion_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idTextBoxEdicion.Text))
            {
                LimpiarCamposEdicion();
                return;
            }
            try
            {
                conexion con = new conexion();
                using (SqlConnection conexion = con.conectar())
                {
                    string query = "SELECT * FROM OFICINA WHERE ID_OFICINA = @id";
                    using (SqlCommand cargar = new SqlCommand(query, conexion))
                    {
                        cargar.Parameters.AddWithValue("@id", idTextBoxEdicion.Text.Trim());

                        using (SqlDataReader reader = cargar.ExecuteReader())
                        {
                            if (reader.Read()) // Si encontró el ID
                            {
                                // Llenamos automáticamente los demás TextBoxes
                                nombreTextBoxEdicion.Text = reader["NOMBRE"].ToString();
                                ciudadTextBoxEdicion.Text = reader["CIUDAD"].ToString();
                                codigoPostalTextBoxEdicion.Text = reader["CP"].ToString();
                                telefonoTextBoxEdicion.Text = reader["TELEFONO"].ToString();
                                calleTextBoxEdicion.Text = reader["CALLE"].ToString();
                            }
                            else // Si el ID no existe en la base de datos
                            {
                                // Puedes usar Guna2MessageDialog aquí si prefieres
                                MessageBox.Show("No se encontró ninguna oficina con el ID: " + idTextBoxEdicion.Text, "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LimpiarCamposEdicion();
                                idTextBoxEdicion.Focus(); // Regresamos el cursor al ID
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la oficina: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método de apoyo para vaciar los campos rápidamente
        private void LimpiarCamposEdicion()
        {
            nombreTextBoxEdicion.Clear();
            ciudadTextBoxEdicion.Clear();
            codigoPostalTextBoxEdicion.Clear();
            telefonoTextBoxEdicion.Clear();
            calleTextBoxEdicion.Clear();
        }


        private void botonEliminarOficina_Click(object sender, EventArgs e)
        {
            panelBorrar.Visible = true;
        }


        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            panelBorrar.Visible = false;
        }

        private void botonEliminar_Click(object sender, EventArgs e)
        {
            //Valida que el campo no esté vacío
            if (string.IsNullOrWhiteSpace(idOficinaEliminarTextBox.Text))
            {
                MessageBox.Show("Por favor, ingrese el ID de la oficina que desea eliminar.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conexion con = new conexion();
                SqlConnection conexion = con.conectar();

                string baja = "DELETE FROM OFICINA WHERE ID_OFICINA = @id";

                SqlCommand cmdIns = new SqlCommand(baja, conexion);
                cmdIns.Parameters.AddWithValue("@id", idOficinaEliminarTextBox.Text.Trim());
                cmdIns.ExecuteNonQuery();
                cmdIns.Dispose();
                MessageBox.Show("Oficina eliminada correctamente.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Close();
                MostrarListaOficina();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la oficina: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buscarOficinaTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                //Ahora valida que el campo no esté vacío
                if (string.IsNullOrWhiteSpace(buscarOficinaTextBox.Text))
                {
                    MostrarListaOficina();
                    return;
                }

                try
                {
                    conexion con = new conexion();
                    SqlConnection conexion = con.conectar();
                    string query = "SELECT * FROM OFICINA WHERE NOMBRE LIKE @busqueda OR CIUDAD LIKE @busqueda OR CALLE LIKE @busqueda OR ID_OFICINA LIKE @busqueda";

                    SqlDataAdapter consulta = new SqlDataAdapter(query, conexion);

                    consulta.SelectCommand.Parameters.AddWithValue("@busqueda", "%" + buscarOficinaTextBox.Text.Trim() + "%");

                    DataTable dt = new DataTable();
                    consulta.Fill(dt);
                    dataGridView1.DataSource = dt;

                    //Luego si no hay resultados, mostrar mensaje
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontraron oficinas que coincidan con la búsqueda: " + buscarOficinaTextBox.Text, "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarListaOficina(); // Regresamos a la lista completa
                    }



                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar a la base de datos: " + ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void guna2VScrollBar2_Scroll(object sender, ScrollEventArgs e)
        {

        }
    }
}