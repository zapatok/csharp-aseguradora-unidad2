using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormAseguradora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void polizasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void adquisicionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listadoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void agregarClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {   //INSTANCIACION DE CLASES Y OBJETOS->CLASE OBJETO CREACION y CONSTRUCTOR
            FrmCliente frmCliente = new FrmCliente();
            frmCliente.Show();
        }

        private void agregarPolizasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPoliza frmPoliza = new FrmPoliza();
            frmPoliza.Show();
        }

        private void consultarClientesPolizasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConsulta frmConsulta = new FrmConsulta();
            frmConsulta.Show();
        }

        private void simularAdquisicionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAdquirir frmAdquirir = new FrmAdquirir();
            frmAdquirir.Show();
        }

        private void listadoClientesPolizasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmListado frmListado = new FrmListado();
            frmListado.Show();
        }

        private void salirDeAplicacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Abandona el Sistema de Aseguradora!!!");
            this.Close();
        }
    }
}
