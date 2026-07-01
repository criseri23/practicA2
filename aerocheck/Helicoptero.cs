using System;

namespace AeroCheck
{
    public class Helicoptero : Aeronave
    {
        public int CiclosRotor { get; set; }

        public Helicoptero(int horasVuelo, int ciclosRotor)
            : base(horasVuelo)
        {
            CiclosRotor = ciclosRotor;
        }

        public override string GenerarReporteMantenimiento()
        {
            int resultado = HorasVuelo * CiclosRotor;

            if (resultado > 50000)
            {
                return $"Helicóptero - Resultado: {resultado}. Alerta: Reemplazo de palas requerido.";
            }

            return $"Helicóptero - Resultado: {resultado}. Estado correcto.";
        }
    }
}