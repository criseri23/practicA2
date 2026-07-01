using System;

namespace SmartToll
{
    public class Particular : Vehiculo
    {
        public Particular(string patente, decimal saldo)
            : base(patente, saldo)
        {
        }

        public override string PagarPeaje(decimal tarifa)
        {
            if (Saldo >= tarifa)
            {
                Saldo -= tarifa;
                return $"Particular {Patente} pasó el peaje. Saldo restante: ${Saldo}";
            }

            return $"Particular {Patente}: Paso denegado.";
        }
    }
}