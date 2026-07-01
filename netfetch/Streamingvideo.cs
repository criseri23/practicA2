using System;

namespace NetFetch
{
    public class StreamingVideo : Descarga
    {
        public int BufferMinimo { get; set; }

        public StreamingVideo(int tamanoMegas, int bufferMinimo)
            : base(tamanoMegas)
        {
            BufferMinimo = bufferMinimo;
        }

        public override string ActualizarProgreso(int megasDescargados)
        {
            Progreso += (megasDescargados * 100) / TamanoMegas;

            if (Progreso < BufferMinimo)
            {
                return $"Progreso: {Progreso}% - Cargando... Video pausado";
            }

            return $"Progreso: {Progreso}% - Reproducción iniciada.";
        }
    }
}