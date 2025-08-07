using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Procesos
{
    public interface IPago
    {
        bool ProcesarPago(double monto);
    }

    public class PagoConTarejeta : IPago
    {
        private double SaldoTarejeta;

        public PagoConTarejeta (double saldoInicial)
        {
            SaldoTarejeta = saldoInicial;

        }

        public bool ProcesarPago (double monto)
        {
            if (SaldoTarejeta >= monto)
            {
                SaldoTarejeta -= monto;
                Console.WriteLine(" Pago con tarjeta realizado.");
                return true;
            }
            else
            {
                Console.WriteLine("❌ Saldo insuficiente en la tarjeta.");
                return false;
            }
        }

        public class PagoConTransferencia : IPago
        {
            private bool TransferenciaExitosa;

            public PagoConTransferencia(bool estadoTransferencia)
            {
                TransferenciaExitosa = estadoTransferencia;
            }

            public bool ProcesarPago(double monto)
            {
                if (TransferenciaExitosa)
                {
                    Console.WriteLine(" Transferencia bancaria realizada.");
                    return true;
                }
                else
                {
                    Console.WriteLine(" La transferencia no se pudo completar.");
                    return false;
                }
            }
        }

        public class PagoConPuntos : IPago
        {
            private int PuntosDisponibles;

            public PagoConPuntos (int PuntosIniciales)
            {
                PuntosDisponibles = PuntosIniciales;
            }

            public bool ProcesarPago (double monto)
            {
                int PuntosNecesarios = (int)(monto * 10);

                if (PuntosDisponibles >= PuntosNecesarios)
                {
                    PuntosDisponibles -= PuntosNecesarios;
                    Console.WriteLine("🎁 Pago con puntos realizado.");
                    return true;
                }
                else
                {
                    Console.WriteLine("No tiene los puntos suficientes");
                    return false;
                }
            }
        }

    }
}
