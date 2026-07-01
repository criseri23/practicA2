using System;
using System.Collections.Generic;

namespace MarketCraft
{
    class Program2
    {
        static void Main(string[] args)
        {
            List<ItemMercado> items = new List<ItemMercado>()
            {
                new Pocion("Poción de Vida",50,8),
                new Pocion("Poción de Maná",35,20),

                new MineralRaro("Diamante",1000,3,2.5m),
                new MineralRaro("Oro",500,15,1.5m)
            };

            Console.WriteLine("===== MARKETCRAFT =====\n");

            foreach (ItemMercado item in items)
            {
                Console.WriteLine(item.CotizarVenta(10));
            }

            Console.ReadKey();
        }
    }
}