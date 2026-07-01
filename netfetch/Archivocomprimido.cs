using System;

namespace NetFetch
{
    public class ArchivoComprimido : Descarga
    {
        public bool EsSeguro { get; set; }

        public ArchivoComprimido(int tamanoMegas, bool esSeguro)
            : base(tamanoMegas)
        {
            EsSeguro = esSeguro;
        }

        public override string ActualizarProgreso(int megasDescargados)
        {
            Progreso += (megasDescargados * 100) / TamanoMegas;

            if (Progreso >= 100)
            {
                Progreso = 100;

                if (!EsSeguro)
                {
                    Progreso = 0;
                    return "Descarga abortada por amenaza detectada.";
                }

                return "Descarga completada correctamente.";
            }

            return $"Progreso: {Progreso}%";
        }
    }
}