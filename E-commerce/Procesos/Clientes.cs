using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Procesos
{
    public class Clientes
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }

        public Clientes (string nombre, string correo)
        {
            Nombre = nombre;
            Correo = correo;
        }
    }
}
