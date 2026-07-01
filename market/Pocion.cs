using System;

namespace MarketCraft
{
    public class Pocion : ItemMercado
    {
        public Pocion(string nombre, decimal precioBase, int stock)
            : base(nombre, precioBase, stock)
        {
        }

        public override string CotizarVenta(int cantidad)
        {
            if (cantidad > Stock)
            {
                decimal total = Stock * PrecioBase;

                string mensaje =
                    $"Solo hay {Stock} unidades disponibles de {Nombre}. " +
                    $"Total a pagar: ${total}";

                Stock = 0;

                return mensaje;
            }

            decimal precio = cantidad * PrecioBase;
            Stock -= cantidad;

            return $"Venta de {cantidad} {Nombre}. Total: ${precio}. Stock restante: {Stock}";
        }
    }
}