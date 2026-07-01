using System;

namespace FactoryAlert
{
    public class Sensor
    {
        private string id;
        private string estado;

        public string Id
        {
            get { return id; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    id = value;
                else
                    id = "SIN-ID";
            }
        }

        public string Estado
        {
            get { return estado; }
            set
            {
                if (value == "Ok" || value == "Alerta" || value == "Peligro")
                    estado = value;
                else
                    estado = "Ok";
            }
        }

        public Sensor(string id)
        {
            Id = id;
            Estado = "Ok";
        }

        public virtual string EvaluarLectura(double valor)
        {
            return $"Sensor {Id} - Lectura: {valor} - Estado: {Estado}";
        }
    }
}