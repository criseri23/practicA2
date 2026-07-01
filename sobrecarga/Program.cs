using System;
using System.Collections.Generic;

namespace SmartToll
{
    class Program
    {
        static void Main(string[] args)
        {
            decimal tarifaBase = 1000;

            List<Vehiculo> vehiculos = new List<Vehiculo>()
            {
                new Particular("AA111AA",3000),
                new Particular("BB222BB",500),

                new Camion("CC333CC",10000,2),
                new Camion("DD444DD",15000,5),
                new Camion("EE555EE",1000,6)
            };

            Console.WriteLine("=== SISTEMA SMARTTOLL ===\n");

            foreach (Vehiculo v in vehiculos)
            {
                Console.WriteLine(v.PagarPeaje(tarifaBase));
            }

            Console.ReadKey();
        }
    }
}