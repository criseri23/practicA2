using System;
using System.Collections.Generic;

namespace SecureBank
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Transaccion> transacciones = new List<Transaccion>()
            {
                new Transferencia("ABC12345",250000,"AR123456789"),
                new Transferencia("123",800000,"AR987654321"),

                new PagoServicio("ZXCV5678",12000,5),
                new PagoServicio("TOKEN123",5000,0)
            };

            Console.WriteLine("===== SECURE BANK =====\n");

            foreach (Transaccion t in transacciones)
            {
                Console.WriteLine(t.Procesar());
            }

            Console.ReadKey();
        }
    }
}
