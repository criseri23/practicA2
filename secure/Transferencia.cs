using System;

namespace SecureBank
{
    public class Transferencia : Transaccion
    {
        public decimal Monto { get; set; }
        public string CuentaDestino { get; set; }

        public Transferencia(string token, decimal monto, string cuentaDestino)
            : base(token)
        {
            Monto = monto;
            CuentaDestino = cuentaDestino;
        }

        public override string Procesar()
        {
            if (TokenSeguridad == "INVALIDO")
                return "Transferencia rechazada. Token inválido.";

            if (Monto > 500000)
                return "Requiere autorización presencial.";

            return $"Transferencia de ${Monto} realizada a la cuenta {CuentaDestino}.";
        }
    }
}