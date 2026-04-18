using System.Data;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace topicos_autosbd.UsersControl
{
    public partial class CocheCard : UserControl
    {
        public string IdCoche { get; set; }
        public string Matricula { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public System.Drawing.Image FotoCoche { get; private set; }
        private string _estado = "DISPONIBLE";

        public event EventHandler AlquilarClicked;
        public event EventHandler EditarClicked;
        public event EventHandler EliminarClicked;

        public CocheCard()
        {
            InitializeComponent();
        }

        public void CargarDatos(DataRow row)
        {
            try
            {
                // Asumiendo esquema: MATRICULA, MARCA, MODELO, NUM_PUERTAS, PLAZAS, CAPACIDAD_MALETERO, EDAD_MINIMA
                IdCoche = row["ID_GRUPO"].ToString(); // O identificador principal
                Matricula = row["MATRICULA"].ToString();
                Marca = row["MARCA"].ToString();
                Modelo = row["MODELO"].ToString();


                lblTitulo.Text = $"{Marca} {Modelo}";
                lblMatricula.Text = $"Matrícula: {Matricula}";
                lblPuertas.Text = $"Puertas: {row["nPUERTAS"]}";
                lblPlazas.Text = $"Plazas: {row["PLAZAS"]}";
                lblMaletero.Text = $"Maletero: {row["cMALETERO"]}";
                lblEdad.Text = $"Edad Mínima: {row["edadMIN"]} años";

                if (row.Table.Columns.Contains("ESTADO") && row["ESTADO"] != DBNull.Value)
                {
                    string estado = row["ESTADO"].ToString().ToUpper();
                    _estado = estado;
                    lblEstado.Text = estado;

                    switch (estado)
                    {
                        case "DISPONIBLE":
                            lblEstado.ForeColor = Color.FromArgb(46, 204, 113);

                            btnAlquilar.Enabled = true;
                            btnAlquilar.Text = "Alquilar";
                            btnAlquilar.FillColor = Color.FromArgb(37, 117, 252);
                            btnAlquilar.ForeColor = Color.White;
                            btnAlquilar.BorderRadius = 10;

                            btnAlquilar.DisabledState.FillColor = btnAlquilar.FillColor;
                            btnAlquilar.DisabledState.ForeColor = btnAlquilar.ForeColor;
                            btnAlquilar.DisabledState.BorderColor = Color.Transparent;
                            break;

                        case "ALQUILADO":
                            lblEstado.ForeColor = Color.FromArgb(200, 200, 200);

                            btnAlquilar.Enabled = false;
                            btnAlquilar.Text = "Alquilado";
                            btnAlquilar.FillColor = Color.FromArgb(70, 70, 75);
                            btnAlquilar.ForeColor = Color.FromArgb(240, 240, 240);
                            btnAlquilar.BorderRadius = 10;

                            btnAlquilar.DisabledState.FillColor = Color.FromArgb(70, 70, 75);
                            btnAlquilar.DisabledState.ForeColor = Color.FromArgb(240, 240, 240);
                            btnAlquilar.DisabledState.BorderColor = Color.Transparent;
                            break;

                        case "MANTENIMIENTO":
                            lblEstado.ForeColor = Color.FromArgb(212, 175, 55);

                            btnAlquilar.Enabled = false;
                            btnAlquilar.Text = "En Mantenimiento";
                            btnAlquilar.FillColor = Color.FromArgb(212, 175, 55);
                            btnAlquilar.ForeColor = Color.FromArgb(25, 25, 25);
                            btnAlquilar.BorderRadius = 10;

                            btnAlquilar.DisabledState.FillColor = Color.FromArgb(212, 175, 55);
                            btnAlquilar.DisabledState.ForeColor = Color.FromArgb(25, 25, 25);
                            break;

                        default:
                            lblEstado.ForeColor = Color.DimGray;
                            break;
                    }
                }

                else
                {
                    lblEstado.Visible = false;
                }

                if (row.Table.Columns.Contains("FOTO") && row["FOTO"] != DBNull.Value)
                {
                    byte[] imgBytes = (byte[])row["FOTO"];
                    using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imgBytes))
                    {
                        panelImagen.BackgroundImage = System.Drawing.Image.FromStream(ms);
                        panelImagen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
                        FotoCoche = panelImagen.BackgroundImage;
                    }
                }
                else
                {
                    panelImagen.BackgroundImage = null;
                }
            }
            catch { }
        }

        private void btnAlquilar_Click(object sender, EventArgs e)
        {
            AlquilarClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_estado == "ALQUILADO" || _estado == "MANTENIMIENTO")
            {
                MessageBox.Show(
                    $"No se puede eliminar un vehículo con estado '{_estado}'.",
                    "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = MessageBox.Show(
                $"¿Estás seguro que deseas eliminar el vehículo {Marca} {Modelo} ({Matricula})?\n\nEsta acción no se puede deshacer.",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
                EliminarClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}



