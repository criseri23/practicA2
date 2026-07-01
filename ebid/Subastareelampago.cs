using System;

namespace EBid
{
    public class SubastaRelampago : Subasta
    {
        public int TiempoRestanteSegundos { get; set; }

        public SubastaRelampago(decimal precioActual, int tiempoRestanteSegundos)
            : base(precioActual)
        {
            TiempoRestanteSegundos = tiempoRestanteSegundos;
        }

        public override string RegistrarOferta(decimal oferta)
        {
            if (oferta > PrecioActual)
            {
                PrecioActual = oferta;

                if (TiempoRestanteSegundos < 10)
                {
                    TiempoRestanteSegundos += 30;

                    return $"¡Oferta de último segundo! Tiempo extendido. Nuevo precio: ${PrecioActual}. Tiempo restante: {TiempoRestanteSegundos} segundos.";
                }

                return $"Oferta aceptada. Nuevo precio: ${PrecioActual}";
            }

            return $"Oferta rechazada. Debe superar los ${PrecioActual}.";
        }
    }
}