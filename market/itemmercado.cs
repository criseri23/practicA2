using System;

namespace MarketCraft
{
    public class ItemMercado
    {
        private string nombre;
        private decimal precioBase;
        private int stock;

        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    nombre = value;
                else
                    nombre = "Sin nombre";
            }
        }

        public decimal PrecioBase
        {
            get { return precioBase; }
            set
            {
                if (value >= 0)
                    precioBase = value;
                else
                    precioBase = 0;
            }
        }

        public int Stock
        {
            get { return stock; }
            set
            {
                if (value >= 0)
                    stock = value;
                else
                    stock = 0;
            }
        }

        public ItemMercado(string nombre, decimal precioBase, int stock)
        {
            Nombre = nombre;
            PrecioBase = precioBase;
            Stock = stock;
        }

        public virtual string CotizarVenta(int cantidad)
        {
            if (cantidad <= Stock)
            {
                decimal total = cantidad * PrecioBase;
                Stock -= cantidad;

                return $"Venta realizada de {cantidad} {Nombre}. Total: ${total}. Stock restante: {Stock}";
            }

            return $"No hay suficiente stock de {Nombre}.";
        }
    }
}