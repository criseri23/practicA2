using System;
using System.Text.RegularExpressions;

namespace CryptoCore
{
    public class Mensaje
    {
        private string textoOriginal;

        public string TextoOriginal
        {
            get { return textoOriginal; }
            set
            {
                if (Regex.IsMatch(value, "^[a-zA-Z ]+$"))
                    textoOriginal = value;
                else
                    textoOriginal = "INVALIDO";
            }
        }

        public Mensaje(string textoOriginal)
        {
            TextoOriginal = textoOriginal;
        }

        public virtual string Cifrar()
        {
            if (TextoOriginal == "INVALIDO")
                return "El mensaje contiene caracteres no permitidos.";

            return TextoOriginal;
        }
    }
}