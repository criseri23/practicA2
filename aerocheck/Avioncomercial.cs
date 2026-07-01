using System;

namespace AeroCheck
{
    public class AvionComercial : Aeronave
    {
        public int PasajerosMaximos { get; set; }

        public AvionComercial(int horasVuelo, int pasajerosMaximos)
            : base(horasVuelo)
        {
            PasajerosMaximos = pasajerosMaximos;
        }

        public override string GenerarReporteMantenimiento()
        {
            if (HorasVuelo > 10000)
            {
                return $"Avión Comercial - Horas: {HorasVuelo} - Revisión de Turbinas Tipo A obligatoria.";
            }

            return $"Avión Comercial - Horas: {HorasVuelo} - Mantenimiento normal.";
        }
    }
}