using System;
using System.Collections.Generic;

namespace AeroCheck
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Aeronave> aeronaves = new List<Aeronave>()
            {
                new AvionComercial(8500,180),
                new AvionComercial(12000,250),

                new Helicoptero(1000,30),
                new Helicoptero(2500,25)
            };

            Console.WriteLine("===== AEROCHECK =====\n");

            foreach (Aeronave aeronave in aeronaves)
            {
                Console.WriteLine(aeronave.GenerarReporteMantenimiento());
            }

            Console.ReadKey();
        }
    }
}