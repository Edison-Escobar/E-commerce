using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Procesos
{
    public class Carrito
    {
        private List<Producto> productos = new List<Producto>();


        public void AgregarProductos (Producto producto)
        {
            productos.Add(producto);
            Console.WriteLine($"Producto '{producto.Nombre}' agregado al carrito.");
        }

        public void EliminarProducto (string nombre)
        {
            Producto productoEncontrado = null;

            foreach (Producto p in productos)
            {
                if(p.Nombre == nombre)
                {
                    productoEncontrado = p; break;
                }
            }

            if (productoEncontrado != null)
            {
                productos.Remove(productoEncontrado);
                Console.WriteLine($"Producto '{nombre}' eliminado del carrito.");
            }
            else
            {
                Console.WriteLine($"Producto '{nombre}' no encontrado en el carrito.");
            }
        }

        public void ListarProductos()
        {
            if (productos.Count == 0)
            {
                Console.WriteLine(" El carrito está vacío.");
                return;
            }
            Console.WriteLine("Productos en el carrito:");
            foreach (var p in productos)
            {
                p.MostrarDetalle();
                Console.WriteLine("--------------------------------------------------");
            }
        }

        public double CalculaTotal()
        {
            double total = 0;

            foreach (var p in productos)
            {
                total += p.Precio;
            }
            return total;
        }
    }
    
}
