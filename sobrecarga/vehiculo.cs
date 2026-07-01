using System;

namespace SmartToll
{
    public class Vehiculo
    {
        private string patente;
        private decimal saldo;

        public string Patente
        {
            get { return patente; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    patente = value;
                else
                    patente = "SIN PATENTE";
            }
        }

        public decimal Saldo
        {
            get { return saldo; }
            set
            {
                if (value >= 0)
                    saldo = value;
                else
                    saldo = 0;
            }
        }

        public Vehiculo(string patente, decimal saldo)
        {
            Patente = patente;
            Saldo = saldo;
        }

        public virtual string PagarPeaje(decimal tarifa)
        {
            if (Saldo >= tarifa)
            {
                Saldo -= tarifa;
                return $"Vehículo {Patente} pasó el peaje. Saldo restante: ${Saldo}";
            }

            return $"Vehículo {Patente}: saldo insuficiente.";
        }
    }
}