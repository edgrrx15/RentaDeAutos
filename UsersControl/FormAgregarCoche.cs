using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using topicos_autosbd.Data;

namespace topicos_autosbd.UsersControl
{
    public partial class FormAgregarCoche : Form
    {
        private byte[] fotoBytes = null;
        private readonly string _matriculaEditar = null;
        private bool _esEdicion => !string.IsNullOrEmpty(_matriculaEditar);

        public bool Guardado = false;

        // Constructor para AGREGAR
        public FormAgregarCoche()
        {
            InitializeComponent();
            cmbEstado.SelectedIndex = 0;
        }

        // Constructor para EDITAR — recibe matrícula
        public FormAgregarCoche(string matriculaEditar) : this()
        {
            _matriculaEditar = matriculaEditar;
        }

        private void FormAgregarCoche_Load(object sender, EventArgs e)
        {
            if (_esEdicion)
            {
                // Cambiar título y bloquear matrícula
                lblTituloForm.Text = "Editar Vehículo";

                // IsReadOnly en SiticoneTextBox sobreescribe colores internamente,
                // forzamos manualmente todos los estados de color para mantener el tema oscuro
                var darkBg = System.Drawing.Color.FromArgb(30, 32, 42);
                var grayText = System.Drawing.Color.FromArgb(180, 180, 180);
                var border = System.Drawing.Color.FromArgb(45, 47, 58);

                txtMatricula.IsReadOnly = true;
                txtMatricula.SolidFillColor = darkBg;
                txtMatricula.SolidBorderColor = border;
                txtMatricula.ForeColor = grayText;
                // Forzar colores de estado ReadOnly de Siticone
                txtMatricula.ReadOnlyFillColor1 = darkBg;
                txtMatricula.ReadOnlyFillColor2 = darkBg;
                txtMatricula.ReadOnlyBorderColor1 = border;
                txtMatricula.ReadOnlyBorderColor2 = border;
                txtMatricula.ReadOnlyPlaceholderColor = grayText;

                CargarDatosEdicion();
            }
        }

        private void CargarDatosEdicion()
        {
            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    string q = "SELECT * FROM COCHES WHERE MATRICULA = @mat";
                    using (SqlCommand cmd = new SqlCommand(q, connection))
                    {
                        cmd.Parameters.AddWithValue("@mat", _matriculaEditar);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMatricula.Text = reader["MATRICULA"].ToString();
                                txtMarca.Text = reader["MARCA"].ToString();
                                txtModelo.Text = reader["MODELO"].ToString();
                                txtPuertas.Text = reader["nPUERTAS"].ToString();
                                txtPlazas.Text = reader["PLAZAS"].ToString();
                                txtMaletero.Text = reader["cMALETERO"].ToString();
                                txtEdad.Text = reader["edadMIN"].ToString();
                                txtColor.Text = reader["COLOR"].ToString();
                                txtGrupo.Text = reader["ID_GRUPO"].ToString();

                                // Estado
                                string estado = reader["ESTADO"] != DBNull.Value ? reader["ESTADO"].ToString() : "Disponible";
                                int idx = cmbEstado.Items.IndexOf(estado);
                                cmbEstado.SelectedIndex = idx >= 0 ? idx : 0;

                                // Foto
                                if (reader["FOTO"] != DBNull.Value)
                                {
                                    fotoBytes = (byte[])reader["FOTO"];
                                    using (MemoryStream ms = new MemoryStream(fotoBytes))
                                    {
                                        picFotoCoche.Image = Image.FromStream(ms);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando datos del coche: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnElegirFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picFotoCoche.Image = Image.FromFile(ofd.FileName);
                    fotoBytes = File.ReadAllBytes(ofd.FileName);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatricula.Text) ||
                string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtPuertas.Text) ||
                string.IsNullOrWhiteSpace(txtPlazas.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtGrupo.Text))
            {
                MessageBox.Show("Completa todos los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPuertas.Text.Trim(), out int puertas)) { MessageBox.Show("Puertas debe ser un número válido."); return; }
            if (!int.TryParse(txtPlazas.Text.Trim(), out int plazas)) { MessageBox.Show("Plazas debe ser un número válido."); return; }
            if (!int.TryParse(txtEdad.Text.Trim(), out int edad)) { MessageBox.Show("Edad mínima debe ser un número válido."); return; }
            if (!int.TryParse(txtGrupo.Text.Trim(), out int grupo)) { MessageBox.Show("ID Grupo debe ser un número válido."); return; }

            try
            {
                conexion con = new conexion();
                using (SqlConnection connection = con.conectar())
                {
                    // Verificar grupo
                    using (SqlCommand cmdVer = new SqlCommand("SELECT COUNT(*) FROM GRUPO WHERE ID_GRUPO = @idGrupo", connection))
                    {
                        cmdVer.Parameters.AddWithValue("@idGrupo", grupo);
                        if ((int)cmdVer.ExecuteScalar() == 0)
                        {
                            MessageBox.Show("El ID de grupo no existe en la tabla GRUPO.", "Grupo no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    if (_esEdicion)
                        EjecutarUpdate(connection, puertas, plazas, edad, grupo);
                    else
                        EjecutarInsert(connection, puertas, plazas, edad, grupo);
                }

                MessageBox.Show(_esEdicion ? "Coche actualizado correctamente." : "Coche guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Guardado = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EjecutarInsert(SqlConnection connection, int puertas, int plazas, int edad, int grupo)
        {
            string query = @"INSERT INTO COCHES 
                            (MATRICULA, MARCA, MODELO, nPUERTAS, PLAZAS, cMALETERO, edadMIN, COLOR, ID_GRUPO, FOTO, ESTADO) 
                            VALUES (@mat, @mar, @mod, @puertas, @plazas, @maletero, @edad, @clr, @grupo, @foto, @estado)";
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                AgregarParametrosComunes(cmd, puertas, plazas, edad, grupo);
                cmd.Parameters.AddWithValue("@mat", txtMatricula.Text.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        private void EjecutarUpdate(SqlConnection connection, int puertas, int plazas, int edad, int grupo)
        {
            string query = @"UPDATE COCHES SET
                            MARCA=@mar, MODELO=@mod, nPUERTAS=@puertas, PLAZAS=@plazas,
                            cMALETERO=@maletero, edadMIN=@edad, COLOR=@clr, ID_GRUPO=@grupo,
                            ESTADO=@estado, FOTO=@foto
                            WHERE MATRICULA=@mat";
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                AgregarParametrosComunes(cmd, puertas, plazas, edad, grupo);
                cmd.Parameters.AddWithValue("@mat", _matriculaEditar);
                cmd.ExecuteNonQuery();
            }
        }


        //Esto es para no repetir código al agregar parámetros comunes entre INSERT y UPDATE
        private void AgregarParametrosComunes(SqlCommand cmd, int puertas, int plazas, int edad, int grupo)
        {
            cmd.Parameters.AddWithValue("@mar", txtMarca.Text.Trim());
            cmd.Parameters.AddWithValue("@mod", txtModelo.Text.Trim());
            cmd.Parameters.AddWithValue("@puertas", puertas);
            cmd.Parameters.AddWithValue("@plazas", plazas);
            cmd.Parameters.AddWithValue("@maletero", txtMaletero.Text.Trim());
            cmd.Parameters.AddWithValue("@edad", edad);
            cmd.Parameters.AddWithValue("@clr", txtColor.Text.Trim());
            cmd.Parameters.AddWithValue("@grupo", grupo);
            cmd.Parameters.AddWithValue("@estado", cmbEstado.SelectedItem.ToString());

            //Procesa la foto: si hay una nueva seleccionada, la agrega; si no, en edición mantiene la existente o nula
            if (fotoBytes != null)
                cmd.Parameters.Add("@foto", System.Data.SqlDbType.VarBinary, -1).Value = fotoBytes;
            else
                cmd.Parameters.Add("@foto", System.Data.SqlDbType.VarBinary, -1).Value = DBNull.Value;
        }
    }
}
