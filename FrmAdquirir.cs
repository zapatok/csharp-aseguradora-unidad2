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
    public partial class FrmAdquirir : Form
    {   //Valor UF referencial en pesos chilenos
        const double UF = 39500;

        public static ArrayList listaadq = new ArrayList();
        public Adquisicion adq = new Adquisicion();
        bool cotizado = false;
        int cont = 0;

        public FrmAdquirir()
        {
            InitializeComponent();
        }

        private void FrmAdquirir_Load(object sender, EventArgs e)
        {
            lblUF.Text = "Valor UF actual: $ " + UF.ToString("N0") + " CLP";

            lstCli.Text = null;
            foreach (Cliente cliente in FrmCliente.listacli)
            {
                lstCli.AppendText(cliente.rut.ToString() + "  ");
                lstCli.AppendText(cliente.nombre.ToString() + "  ");
                lstCli.AppendText(cliente.apellido.ToString() + "\r\n");
            }

            lstPol.Text = null;
            foreach (Poliza poliza in FrmPoliza.listapol)
            {
                lstPol.AppendText(poliza.codigo.ToString() + "  ");
                lstPol.AppendText(poliza.tipo.ToString() + "  ");
                lstPol.AppendText(poliza.valor.ToString() + " UF  ");
                lstPol.AppendText(poliza.cobertura.ToString() + " UF\r\n");
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtRut_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCotizar_Click(object sender, EventArgs e)
        {
            string r = txtRut.Text;
            int cod = int.Parse(txtCodigo.Text);

            bool existeCli = false;
            string nomCli = "";
            string apeCli = "";
            foreach (Cliente cliente in FrmCliente.listacli)
            {
                if (cliente.rut.Equals(r))
                {
                    existeCli = true;
                    nomCli = cliente.nombre;
                    apeCli = cliente.apellido;
                }
            }
            if (!existeCli)
            {
                MessageBox.Show("El cliente con RUT " + r + " no está registrado.");
                return;
            }

            bool existePol = false;
            string tipo    = "";
            int    vig     = 0;
            double valUF   = 0;
            double cobUF   = 0;
            foreach (Poliza poliza in FrmPoliza.listapol)
            {
                if (poliza.codigo == cod)
                {
                    existePol = true;
                    tipo  = poliza.tipo;
                    vig   = poliza.vigencia;
                    valUF = poliza.valor;
                    cobUF = poliza.cobertura;
                }
            }
            if (!existePol)
            {
                MessageBox.Show("La póliza con código " + cod + " no existe.");
                return;
            }

            double valorCLP  = valUF * UF;
            double cobertCLP = cobUF * UF;

            cotizado = true;

            lstResumen.Text = null;
            lstResumen.AppendText("== COTIZACIÓN ==\r\n");
            lstResumen.AppendText("Cliente    : " + r + " - " + nomCli + " " + apeCli + "\r\n");
            lstResumen.AppendText("Código     : " + cod.ToString() + "\r\n");
            lstResumen.AppendText("Tipo       : " + tipo + "\r\n");
            lstResumen.AppendText("Vigencia   : " + vig.ToString() + "\r\n");
            lstResumen.AppendText("Valor UF   : " + valUF.ToString() + " UF\r\n");
            lstResumen.AppendText("Valor CLP  : $ " + valorCLP.ToString("N0") + " CLP\r\n");
            lstResumen.AppendText("Cober. UF  : " + cobUF.ToString() + " UF\r\n");
            lstResumen.AppendText("Cober. CLP : $ " + cobertCLP.ToString("N0") + " CLP\r\n");
            lstResumen.AppendText("=======================================\r\n");
        }

        private void btnAdquirir_Click(object sender, EventArgs e)
        {
            if (!cotizado)
            {
                MessageBox.Show("Primero debe cotizar antes de adquirir.");
                return;
            }

            string r   = txtRut.Text;
            int    cod = int.Parse(txtCodigo.Text);
            string fec = DateTime.Now.ToShortDateString();

            adq = new Adquisicion(r, cod, fec);
            listaadq.Add(adq);
            cont++;
            MessageBox.Show("Póliza Adquirida y Registrada en la Lista : " + cont);

            cotizado = false;
            lstResumen.Text = null;
            txtCodigo.Text  = "";
            txtRut.Text     = "";
        }

        private void lstResumen_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
