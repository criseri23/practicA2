using System;
using System.Collections.Generic;

namespace EBid
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Subasta> subastas = new List<Subasta>()
            {
                new SubastaRelampago(1000, 5),
                new SubastaPremium(5000, 500)
            };

            Console.WriteLine("===== E-BID =====\n");

            foreach (Subasta subasta in subastas)
            {
                Console.WriteLine("Oferta baja:");
                Console.WriteLine(subasta.RegistrarOferta(1200));

                Console.WriteLine();

                Console.WriteLine("Oferta alta:");
                Console.WriteLine(subasta.RegistrarOferta(7000));

                Console.WriteLine("------------------------------");
            }

            Console.ReadKey();
        }
    }
}