using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormAseguradora
{
    public class Poliza
    {   public int    codigo    { get; set; }//atributo, accesador y mutante
        public string tipo      { get; set; }
        public int    vigencia  { get; set; }
        public double valor     { get; set; }
        public double cobertura { get; set; }
        //Constructor s/p
        public Poliza() { }
        //Constructor con parametros
        public Poliza(int codigo, string tipo, int vigencia, double valor, double cobertura) {
            this.codigo    = codigo;
            this.tipo      = tipo;
            this.vigencia  = vigencia;
            this.valor     = valor;
            this.cobertura = cobertura;
        }
    }
}
