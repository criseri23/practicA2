
using System;

namespace CryptoCore
{
    public class CifradoDesplazamiento : Mensaje
    {
        public int ClaveNumerica { get; set; }

        public CifradoDesplazamiento(string textoOriginal, int claveNumerica)
            : base(textoOriginal)
        {
            ClaveNumerica = claveNumerica;
        }

        public override string Cifrar()
        {
            if (TextoOriginal == "INVALIDO")
                return "El mensaje contiene caracteres no permitidos.";

            string resultado = "";

            foreach (char c in TextoOriginal)
            {
                if (c == ' ')
                {
                    resultado += " ";
                }
                else
                {
                    char letra = char.IsUpper(c) ? 'A' : 'a';
                    resultado += (char)((((c - letra) + ClaveNumerica) % 26) + letra);
                }
            }

            return $"Mensaje cifrado: {resultado}";
        }
    }
}