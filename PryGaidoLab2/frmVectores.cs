using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PryGaidoLab2
{
    public partial class frmVectores : Form
    {
        public frmVectores()
        {
            InitializeComponent();
        }

        String[] Usuarios = new String[10];

        Int32 Indice = 0;

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (Indice < 10)
            {

                Usuarios[0] = txtNyA.Text;
                Indice++;
                //MessageBox.Show("el dato se ah cargado correctamente");
                txtNyA.Text = "";
                listar();
            }
            else
            {
                MessageBox.Show("No se puede cargar mas datos");


            }
        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            for (Int32 i = 0; i < Indice; i++)
            {

                lstbPersonas.Items.Add(Usuarios[i]);
            
            }
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            Int32 i = 0;
            while (i < Indice)
            {
                lstbPersonas.Items.Add(Usuarios[i]);
                i++;
                
            }
        }
        private void listar()
        {
            lstbPersonas.Items.Clear();
            for (Int32 i = 0; i < Indice; i++)
            {

                lstbPersonas.Items.Add(Usuarios[i]);

            }

        }
    }
}
