using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace E_commerce.Procesos
{
    public class ProductoFisico : Producto
    {
        public double Peso { get; set; }

        public ProductoFisico (string nombre, double precio, string categoria, double peso) 
            : base (nombre, precio, categoria)
        {
            Peso = peso;
        }

        public override void MostrarDetalle()
        {
            Console.WriteLine($"Producto Físico: {Nombre}, Precio: {Precio}, Categoría: {Categoria}, Peso: {Peso}kg");
        }
    }
}
