using System;

namespace EBid
{
    public class SubastaPremium : Subasta
    {
        public decimal MontoMinimoIncremento { get; set; }

        public SubastaPremium(decimal precioActual, decimal montoMinimoIncremento)
            : base(precioActual)
        {
            MontoMinimoIncremento = montoMinimoIncremento;
        }

        public override string RegistrarOferta(decimal oferta)
        {
            if (oferta >= PrecioActual + MontoMinimoIncremento)
            {
                PrecioActual = oferta;
                return $"Oferta aceptada. Nuevo precio: ${PrecioActual}";
            }

            return $"Oferta rechazada. Debe superar ${PrecioActual + MontoMinimoIncremento}.";
        }
    }
}