using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace E_commerce.Procesos
{
    public class ProductoDigital : Producto
    {
        public double Tamanio { get; set; }

        public ProductoDigital (string nombre, double precio, string categoria, double tamanio)
            : base (nombre, precio, categoria)
        {
            Tamanio = tamanio;
        }

        public override void MostrarDetalle()
        {
            Console.WriteLine($"Producto Digital: {Nombre}, Precio: {Precio}, Categoría: {Categoria}, Tamaño: {Tamanio}MB");
        }
    }
}
