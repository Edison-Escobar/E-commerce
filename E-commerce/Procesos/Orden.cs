using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Procesos
{
    public class Orden
    {
        private Carrito carrito;
        private Clientes clientes;
        private IPago MetodoDePago;
        private bool Confirmada;

        public Orden(Carrito carrito, Clientes clientes, IPago metododepago)
        {
            this.carrito = carrito;
            this.clientes = clientes;
            this.MetodoDePago = metododepago;
            this.Confirmada = false;

        }

        public void MostrarResumen()
        {
            Console.WriteLine("=== RESUMEN DE LA ORDEN ===");
            Console.WriteLine($"Cliente: {clientes.Nombre}");
            carrito.ListarProductos();
            Console.WriteLine($"Total: Q{carrito.CalculaTotal():0.00}");
            Console.WriteLine($"Método de pago: {MetodoDePago.GetType().Name}");
            Console.WriteLine($"Estado: {(Confirmada ? "Confirmada" : "Pendiente")}");
        }

        public void Confirmar()
        {
            if (Confirmada)
            {
                Console.WriteLine("La orden ya está confirmada.");
                return;
            }

            double total = carrito.CalculaTotal();

            if (MetodoDePago.ProcesarPago(total))
            {
                Confirmada = true;
                Console.WriteLine(" Orden confirmada y pagada con éxito.");
            }
            else
            {
                Console.WriteLine("❌ No se pudo procesar el pago. Orden no confirmada.");
            }

            
        }

        public void Cancelar()
        {
            if (Confirmada)
            {
                Console.WriteLine("No se puede cancelar una orden ya confirmada.");
                return;
            }
            Console.WriteLine("❌ Orden cancelada.");
        }
    }
}
