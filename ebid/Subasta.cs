using System;

namespace EBid
{
    public class Subasta
    {
        private decimal precioActual;

        public decimal PrecioActual
        {
            get { return precioActual; }
            set
            {
                if (value >= 0)
                    precioActual = value;
                else
                    precioActual = 0;
            }
        }

        public Subasta(decimal precioActual)
        {
            PrecioActual = precioActual;
        }

        public virtual string RegistrarOferta(decimal oferta)
        {
            if (oferta > PrecioActual)
            {
                PrecioActual = oferta;
                return $"Oferta aceptada. Nuevo precio: ${PrecioActual}";
            }

            return $"Oferta rechazada. Debe ser mayor a ${PrecioActual}.";
        }
    }
}