using System;

namespace AeroCheck
{
    public class Aeronave
    {
        private int horasVuelo;

        public int HorasVuelo
        {
            get { return horasVuelo; }
            set
            {
                if (value >= 0)
                    horasVuelo = value;
                else
                    horasVuelo = 0;
            }
        }

        public Aeronave(int horasVuelo)
        {
            HorasVuelo = horasVuelo;
        }

        public virtual string GenerarReporteMantenimiento()
        {
            return $"Horas de vuelo: {HorasVuelo}. Mantenimiento normal.";
        }
    }
}