using System;
using System.Collections;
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
    public partial class FrmCliente : Form
    {   public static ArrayList listacli = new ArrayList();// DECLARACION GLOBAL Y PUBLICA DEL ARRAYLIST
        public Cliente cliente = new Cliente();
        int cont = 0;
        int pos = -1;//Ajuste fuera de la lista

        public FrmCliente()
        {
            InitializeComponent();
        }

        private void FrmCliente_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRut_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            cliente = new Cliente(txtRut.Text, txtNombre.Text, txtApellido.Text, txtFono.Text);
            listacli.Add(cliente);
            cont++;
            MessageBox.Show("Registro de Cliente Ingresado a la Lista : " + cont);
            txtRut.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtFono.Text = "";
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            lstClientes.Text = null;
            foreach (Cliente cliente in listacli)
            {
                lstClientes.AppendText(cliente.rut.ToString() + "  ");
                lstClientes.AppendText(cliente.nombre.ToString() + "  ");
                lstClientes.AppendText(cliente.apellido.ToString() + "  ");
                lstClientes.AppendText(cliente.fono.ToString() + "\r\n");
            }
        }

        private void lstClientes_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int cnt = 0;
            string r = txtRutBus.Text;
            foreach (Cliente cliente in listacli)
            {
                if (cliente.rut.Equals(r))
                {
                    txtRutEd.Text      = cliente.rut.ToString();
                    txtNombreEd.Text   = cliente.nombre.ToString();
                    txtApellidoEd.Text = cliente.apellido.ToString();
                    txtFonoEd.Text     = cliente.fono.ToString();
                }
                cnt++;
            }
        }
    }
}
