using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace E_commerce.Procesos
{

    public abstract class Producto
    {

        private string _nombre;
        private double _precio;
        private string _categoria;
        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (value != " ")
                    _nombre = value;
                else
                    _nombre = "Sin nombre";
            }
        }
        public double Precio
        {
            get { return _precio; }
            set
            {
                if (value > 0)
                {
                    _precio = value;
                }
                else
                {
                    Console.WriteLine("Ingrese un precio mayor a 0");
                }
            }
        }
        public string Categoria
        {
                get { return _categoria; }
                set { _categoria = value; }
        }

        public Producto(string nombre, double precio, string categoria)
        {
            Nombre = nombre;
            Precio = precio;
            Categoria = categoria;
        }

        public abstract void MostrarDetalle();

    }
}
