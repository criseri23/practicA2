using System;
using using System;

namespace FactoryAlert
{
    public class SensorTemperatura : Sensor
    {
        public double LimiteCritico { get; set; }

        public SensorTemperatura(string id, double limiteCritico)
            : base(id)
        {
            LimiteCritico = limiteCritico;
        }

        public override string EvaluarLectura(double valor)
        {
            if (valor > LimiteCritico)
            {
                Estado = "Peligro";

                return $"SENSOR {Id} EN PELIGRO. TEMPERATURA: {valor}°C"
                    .ToUpper();
            }

            Estado = "Ok";

            return $"Sensor {Id}: Temperatura normal ({valor}°C)";
        }
    }
}