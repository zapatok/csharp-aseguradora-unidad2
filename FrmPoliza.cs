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
    public partial class FrmPoliza : Form
    {   public static ArrayList listapol = new ArrayList();
        public Poliza poliza = new Poliza();
        int cont = 0;
        int pos = -1;//Ajuste fuera de la lista

        public FrmPoliza()
        {
            InitializeComponent();
        }

        private void FrmPoliza_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            poliza = new Poliza(
                int.Parse(txtCodigo.Text),
                txtTipo.Text,
                int.Parse(txtVigencia.Text),
                double.Parse(txtValor.Text),
                double.Parse(txtCobertura.Text));
            listapol.Add(poliza);
            cont++;
            MessageBox.Show("Registro de Póliza Ingresado a la Lista : " + cont);
            txtCodigo.Text    = "";
            txtTipo.Text      = "";
            txtVigencia.Text  = "";
            txtValor.Text     = "";
            txtCobertura.Text = "";
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            lstPolizas.Text = null;
            foreach (Poliza poliza in listapol)
            {
                lstPolizas.AppendText(poliza.codigo.ToString() + "  ");
                lstPolizas.AppendText(poliza.tipo.ToString() + "  ");
                lstPolizas.AppendText(poliza.vigencia.ToString() + "  ");
                lstPolizas.AppendText(poliza.valor.ToString() + " UF  ");
                lstPolizas.AppendText(poliza.cobertura.ToString() + " UF\r\n");
            }
        }
    }
}
