using System;
using System.Collections.Generic;

namespace FactoryAlert
{
    public class SensorPresion : Sensor
    {
        public List<double> HistorialLecturas { get; set; }

        public SensorPresion(string id)
            : base(id)
        {
            HistorialLecturas = new List<double>();
        }

        public override string EvaluarLectura(double valor)
        {
            HistorialLecturas.Add(valor);

            if (HistorialLecturas.Count >= 3)
            {
                int ultimo = HistorialLecturas.Count - 1;

                if (HistorialLecturas[ultimo - 2] <
                    HistorialLecturas[ultimo - 1] &&
                    HistorialLecturas[ultimo - 1] <
                    HistorialLecturas[ultimo])
                {
                    Estado = "Alerta";

                    return $"Sensor {Id}: Tendencia inestable.";
                }
            }

            Estado = "Ok";

            return $"Sensor {Id}: Presión normal ({valor})";
        }
    }
}