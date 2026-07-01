using System;

namespace SmartToll
{
    public class Camion : Vehiculo
    {
        public int Ejes { get; set; }

        public Camion(string patente, decimal saldo, int ejes)
            : base(patente, saldo)
        {
            Ejes = ejes;
        }

        public override string PagarPeaje(decimal tarifa)
        {
            decimal total = tarifa * Ejes;

            if (Ejes > 4)
            {
                total -= total * 0.10m;
            }

            if (Saldo >= total)
            {
                Saldo -= total;

                string mensaje = $"Camión {Patente} pagó ${total}. Saldo restante: ${Saldo}";

                if (Ejes > 4)
                {
                    mensaje += " Se aplicó un descuento del 10% por tener más de 4 ejes.";
                }

                return mensaje;
            }

            return $"Camión {Patente}: saldo insuficiente para pagar ${total}.";
        }
    }
}