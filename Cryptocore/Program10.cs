using System;
using System.Collections.Generic;

namespace CryptoCore
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Mensaje> mensajes = new List<Mensaje>()
            {
                new CifradoInvertido("Hola Mundo"),
                new CifradoDesplazamiento("Hola Mundo",3)
            };

            Console.WriteLine("===== CRYPTOCORE =====\n");

            foreach (Mensaje mensaje in mensajes)
            {
                Console.WriteLine(mensaje.Cifrar());
            }

            Console.ReadKey();
        }
    }
}