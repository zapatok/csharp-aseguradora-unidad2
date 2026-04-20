using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormAseguradora
{
    public class Adquisicion
    {   public string rutCliente   { get; set; }//atributo, accesador y mutante
        public int    codigoPoliza { get; set; }
        public string fecha        { get; set; }
        //Constructor s/p
        public Adquisicion() { }
        //Constructor con parametros
        public Adquisicion(string rutCliente, int codigoPoliza, string fecha) {
            this.rutCliente   = rutCliente;
            this.codigoPoliza = codigoPoliza;
            this.fecha        = fecha;
        }
    }
}
