using System;

namespace BioTech
{
    public class Planta
    {
        private int edadDias;
        private int salud;

        public int EdadDias
        {
            get { return edadDias; }
            set
            {
                if (value >= 0)
                    edadDias = value;
                else
                    edadDias = 0;
            }
        }

        public int Salud
        {
            get { return salud; }
            set
            {
                if (value < 0)
                    salud = 0;
                else if (value > 100)
                    salud = 100;
                else
                    salud = value;
            }
        }

        public Planta(int edadDias, int salud)
        {
            EdadDias = edadDias;
            Salud = salud;
        }

        public virtual string AplicarClima(string clima)
        {
            return $"Clima: {clima}. Salud actual: {Salud}";
        }
    }
}