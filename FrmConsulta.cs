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
    public partial class FrmConsulta : Form
    {
        public FrmConsulta()
        {
            InitializeComponent();
        }

        private void FrmConsulta_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtRut_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            lstResultado.Text = null;
            string r = txtRut.Text;
            bool encontrado = false;
            int totalPolizas = 0;

            foreach (Cliente cliente in FrmCliente.listacli)
            {
                if (cliente.rut.Equals(r))
                {
                    encontrado = true;
                    lstResultado.AppendText("=== DATOS DEL CLIENTE ===\r\n");
                    lstResultado.AppendText("RUT      : " + cliente.rut + "\r\n");
                    lstResultado.AppendText("Nombre   : " + cliente.nombre + "\r\n");
                    lstResultado.AppendText("Apellido : " + cliente.apellido + "\r\n");
                    lstResultado.AppendText("Teléfono : " + cliente.fono + "\r\n");
                    lstResultado.AppendText("\r\n=== PÓLIZAS ASOCIADAS ===\r\n");

                    foreach (Adquisicion adq in FrmAdquirir.listaadq)
                    {
                        if (adq.rutCliente.Equals(cliente.rut))
                        {
                            foreach (Poliza poliza in FrmPoliza.listapol)
                            {
                                if (poliza.codigo == adq.codigoPoliza)
                                {
                                    lstResultado.AppendText("Código    : " + poliza.codigo.ToString() + "\r\n");
                                    lstResultado.AppendText("Tipo      : " + poliza.tipo + "\r\n");
                                    lstResultado.AppendText("Vigencia  : " + poliza.vigencia.ToString() + "\r\n");
                                    lstResultado.AppendText("Valor     : " + poliza.valor.ToString() + " UF\r\n");
                                    lstResultado.AppendText("Cobertura : " + poliza.cobertura.ToString() + " UF\r\n");
                                    lstResultado.AppendText("Fecha adq.: " + adq.fecha + "\r\n");
                                    lstResultado.AppendText("---------------------------\r\n");
                                    totalPolizas++;
                                }
                            }
                        }
                    }
                }
            }

            if (!encontrado)
            {
                MessageBox.Show("El cliente con RUT " + r + " no existe en la lista.");
            }
            else
            {
                lstResultado.AppendText("\r\nTotal de pólizas asociadas: " + totalPolizas);
            }
        }

        private void lstResultado_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
