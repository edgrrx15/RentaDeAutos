using Guna.UI2.WinForms; // Asegúrate de tener esta referencia para los botones
using System;
using System.Drawing;
using System.Windows.Forms;

namespace topicos_autosbd
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Aplica el efecto de blur de fondo
            BlurHelper.AplicarBlur(this.Handle);
            botonOficina.PerformClick(); 
        }

        // --- FUNCIONES DE AYUDA ---

        // Función para cambiar el color del botón activo
        private void ResaltarBoton(Guna2Button botonActivo)
        {
            // Recorremos todos los controles dentro del panel lateral (el padre del botón)
            foreach (Control ctrl in botonActivo.Parent.Controls)
            {
                // Si encontramos un botón de Guna, lo hacemos transparente
                if (ctrl is Guna2Button)
                {
                    ((Guna2Button)ctrl).FillColor = Color.Transparent;
                }
            }

            // Coloreamos únicamente el botón que acabamos de presionar
            botonActivo.FillColor = Color.FromArgb(90, 90, 90);
        }

        // Función para inyectar el UserControl en el panel central
        private void CargarUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            contenedorPanel.Controls.Clear();
            contenedorPanel.Controls.Add(uc);
            uc.BringToFront();
        }

        // --- EVENTOS CLICK DE LOS BOTONES ---

        private void botonOficina_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            CargarUserControl(new oficina());
        }

        private void botonClientes_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            // CargarUserControl(new UcClientes());
        }

        private void botonGrupo_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            // CargarUserControl(new UcGrupo());
        }

        private void botonAutos_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            // CargarUserControl(new UcAutos());
        }

        private void botonAlquilar_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            // CargarUserControl(new UcAlquilar());
        }

        private void botonFactura_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            // CargarUserControl(new UcFactura());
        }
    }
}