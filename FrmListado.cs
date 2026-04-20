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
    public partial class FrmListado : Form
    {
        public FrmListado()
        {
            InitializeComponent();
        }

        private void FrmListado_Load(object sender, EventArgs e)
        {

        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            lstListado.Text = null;

            if (FrmCliente.listacli.Count == 0)
            {
                MessageBox.Show("No hay clientes registrados en el sistema.");
                return;
            }

            int totalCli = 0;
            int totalAdq = 0;

            foreach (Cliente cliente in FrmCliente.listacli)
            {
                totalCli++;
                lstListado.AppendText("CLIENTE: ");
                lstListado.AppendText(cliente.rut.ToString()      + " | ");
                lstListado.AppendText(cliente.nombre.ToString()   + " ");
                lstListado.AppendText(cliente.apellido.ToString() + " | Fono: ");
                lstListado.AppendText(cliente.fono.ToString()     + "\r\n");

                int adqCliente = 0;
                foreach (Adquisicion adq in FrmAdquirir.listaadq)
                {
                    if (adq.rutCliente.ToString().Equals(cliente.rut.ToString()))
                    {
                        foreach (Poliza poliza in FrmPoliza.listapol)
                        {
                            if (poliza.codigo == adq.codigoPoliza)
                            {
                                lstListado.AppendText("    -> PÓLIZA: ");
                                lstListado.AppendText(poliza.codigo.ToString()    + "  ");
                                lstListado.AppendText(poliza.tipo.ToString()      + "  ");
                                lstListado.AppendText(poliza.vigencia.ToString()  + "  ");
                                lstListado.AppendText(poliza.valor.ToString()     + " UF  ");
                                lstListado.AppendText(poliza.cobertura.ToString() + " UF  ");
                                lstListado.AppendText("Fecha: " + adq.fecha + "\r\n");
                                adqCliente++;
                                totalAdq++;
                            }
                        }
                    }
                }

                if (adqCliente == 0)
                {
                    lstListado.AppendText("    -> (sin pólizas asociadas)\r\n");
                }

                lstListado.AppendText("\r\n");
            }

            lstListado.AppendText("==============================================\r\n");
            lstListado.AppendText("Totales -> Clientes: " + totalCli + "   Adquisiciones: " + totalAdq + "\r\n");
        }

        private void lstListado_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
