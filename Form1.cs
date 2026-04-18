using Guna.UI2.WinForms; 
using System;
using System.Drawing;
using System.Windows.Forms;
using topicos_autosbd.UsersControl;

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
        private void ResaltarBoton(Guna2Button botonActivo)
        {
            foreach (Control ctrl in botonActivo.Parent.Controls)
            {
                if (ctrl is Guna2Button)
                {
                    ((Guna2Button)ctrl).FillColor = Color.Transparent;
                }
            }
            botonActivo.FillColor = Color.FromArgb(120, 90, 90, 90);
        }
        private void CargarUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            contenedorPanel.Controls.Clear();
            contenedorPanel.Controls.Add(uc);
            uc.BringToFront();
        }
        private void botonOficina_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            CargarUserControl(new oficina());
        }

        private void botonClientes_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            CargarUserControl(new cliente());
        }

        public void IrAClientes()
        {
            ResaltarBoton(botonClientes);
            CargarUserControl(new cliente());
        }

        private void botonGrupo_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            CargarUserControl(new grupoCarros());
        }

        private void botonAutos_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            CargarUserControl(new autos());
        }

        public void IrAAlquilar(string matricula, string marcaModelo, System.Drawing.Image foto, string idGrupo)
        {
            ResaltarBoton(botonAlquilar);
            alquilar alq = new alquilar();
            CargarUserControl(alq);
            alq.PreCargarCoche(matricula, marcaModelo, foto, idGrupo);
        }

        private void botonAlquilar_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            CargarUserControl(new alquilar());
        }

        public void IrAFactura()
        {
            ResaltarBoton(botonFactura);
            var f = new factura();
            CargarUserControl(f);
        }

        private void botonFactura_Click(object sender, EventArgs e)
        {
            ResaltarBoton((Guna2Button)sender);
            CargarUserControl(new factura());
        }
    }
}
