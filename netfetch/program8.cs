using System;
using System.Collections.Generic;

namespace NetFetch
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Descarga> descargas = new List<Descarga>()
            {
                new StreamingVideo(100,30),
                new ArchivoComprimido(100,true),
                new ArchivoComprimido(100,false)
            };

            Console.WriteLine("===== NETFETCH =====\n");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"--- Ciclo {i} ---");

                foreach (Descarga descarga in descargas)
                {
                    Console.WriteLine(descarga.ActualizarProgreso(25));
                }

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}