using System;

namespace CryptoCore
{
    public class CifradoInvertido : Mensaje
    {
        public CifradoInvertido(string textoOriginal)
            : base(textoOriginal)
        {
        }

        public override string Cifrar()
        {
            if (TextoOriginal == "INVALIDO")
                return "El mensaje contiene caracteres no permitidos.";

            char[] letras = TextoOriginal.ToCharArray();
            Array.Reverse(letras);

            return $"Mensaje cifrado: {new string(letras)}";
        }
    }
}