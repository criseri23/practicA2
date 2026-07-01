using System;

namespace NetFetch
{
    public class Descarga
    {
        private int tamanoMegas;
        private int progreso;

        public int TamanoMegas
        {
            get { return tamanoMegas; }
            set
            {
                if (value >= 0)
                    tamanoMegas = value;
                else
                    tamanoMegas = 0;
            }
        }

        public int Progreso
        {
            get { return progreso; }
            set
            {
                if (value < 0)
                    progreso = 0;
                else if (value > 100)
                    progreso = 100;
                else
                    progreso = value;
            }
        }

        public Descarga(int tamanoMegas)
        {
            TamanoMegas = tamanoMegas;
            Progreso = 0;
        }

        public virtual string ActualizarProgreso(int megasDescargados)
        {
            Progreso += (megasDescargados * 100) / TamanoMegas;

            return $"Progreso: {Progreso}%";
        }
    }
}