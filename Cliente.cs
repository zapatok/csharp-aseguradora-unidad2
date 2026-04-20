using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormAseguradora
{
    public class Cliente
    {   public string rut      { get; set; }//atributo, accesador y mutante
        public string nombre   { get; set; }
        public string apellido { get; set; }
        public string fono     { get; set; }
        //Constructor s/p
        public Cliente() { }
        //Constructor con parametros
        public Cliente(string rut, string nombre, string apellido, string fono) {
            this.rut      = rut;
            this.nombre   = nombre;
            this.apellido = apellido;
            this.fono     = fono;
        }
    }
}
