using System;

namespace MarketCraft
{
    public class MineralRaro : ItemMercado
    {
        public decimal FactorEscasez { get; set; }

        public MineralRaro(string nombre,
                           decimal precioBase,
                           int stock,
                           decimal factorEscasez)
            : base(nombre, precioBase, stock)
        {
            FactorEscasez = factorEscasez;
        }

        public override string CotizarVenta(int cantidad)
        {
            if (cantidad > Stock)
            {
                return $"No hay suficiente stock de {Nombre}.";
            }

            decimal precioFinal = cantidad * PrecioBase;

            if (Stock < 5)
            {
                precioFinal *= FactorEscasez;

                Stock -= cantidad;

                return $"¡Precio inflado por alta demanda! Total: ${precioFinal}. Stock restante: {Stock}";
            }

            Stock -= cantidad;

            return $"Venta realizada. Total: ${precioFinal}. Stock restante: {Stock}";
        }
    }
}