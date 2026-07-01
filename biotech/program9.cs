using System;
using System.Collections.Generic;

namespace BioTech
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Planta> plantas = new List<Planta>()
            {
                new Cactus(120,80),
                new Helecho(60,90,70)
            };

            string[] climas = { "Seco", "Lluvioso" };

            Console.WriteLine("===== BIOTECH =====\n");

            foreach (string clima in climas)
            {
                Console.WriteLine($"--- Clima: {clima} ---");

                foreach (Planta planta in plantas)
                {
                    Console.WriteLine(planta.AplicarClima(clima));
                }

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}