using System;
using System.Collections.Generic;

namespace FactoryAlert
{
    class Program1
    {
        static void Main(string[] args)
        {
            List<Sensor> sensores = new List<Sensor>()
            {
                new SensorTemperatura("TEMP-01",80),
                new SensorTemperatura("TEMP-02",60),
                new SensorPresion("PRES-01"),
                new SensorPresion("PRES-02")
            };

            Console.WriteLine("===== FACTORY ALERT =====\n");

            foreach (Sensor sensor in sensores)
            {
                if (sensor is SensorTemperatura)
                {
                    Console.WriteLine(sensor.EvaluarLectura(95));
                }
                else
                {
                    Console.WriteLine(sensor.EvaluarLectura(20));
                    Console.WriteLine(sensor.EvaluarLectura(30));
                    Console.WriteLine(sensor.EvaluarLectura(45));
                }
            }

            Console.ReadKey();
        }
    }
}