using System;

namespace BioTech
{
    public class Helecho : Planta
    {
        public int HumedadRequerida { get; set; }

        public Helecho(int edadDias, int salud, int humedadRequerida)
            : base(edadDias, salud)
        {
            HumedadRequerida = humedadRequerida;
        }

        public override string AplicarClima(string clima)
        {
            if (clima.Equals("Seco", StringComparison.OrdinalIgnoreCase))
            {
                Salud -= 20;
                return $"Clima seco. Requiere riego urgente. Salud: {Salud}";
            }

            return $"Clima {clima}. Salud: {Salud}";
        }
    }
}