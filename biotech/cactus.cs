using System;

namespace BioTech
{
    public class Cactus : Planta
    {
        public Cactus(int edadDias, int salud)
            : base(edadDias, salud)
        {
        }

        public override string AplicarClima(string clima)
        {
            if (clima.Equals("Lluvioso", StringComparison.OrdinalIgnoreCase))
            {
                Salud -= 15;
                return $"Clima lluvioso. El cactus se está ahogando. Salud: {Salud}";
            }

            if (clima.Equals("Desértico", StringComparison.OrdinalIgnoreCase))
            {
                Salud += 10;
                return $"Cactus en su hábitat óptimo. Salud: {Salud}";
            }

            return $"Clima {clima}. Salud: {Salud}";
        }
    }
}