using System;

namespace SecureBank
{
    public class Transaccion
    {
        private string tokenSeguridad;

        public string TokenSeguridad
        {
            get { return tokenSeguridad; }
            set
            {
                if (value.Length == 8)
                    tokenSeguridad = value;
                else
                    tokenSeguridad = "INVALIDO";
            }
        }

        public Transaccion(string tokenSeguridad)
        {
            TokenSeguridad = tokenSeguridad;
        }

        public virtual string Procesar()
        {
            if (TokenSeguridad == "INVALIDO")
                return "Transacción rechazada. Token inválido.";

            return "Transacción procesada correctamente.";
        }
    }
}