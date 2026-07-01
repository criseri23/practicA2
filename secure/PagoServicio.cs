using System;

namespace SecureBank
{
    public class PagoServicio : Transaccion
    {
        public decimal Monto { get; set; }
        public int DiasVencido { get; set; }

        public PagoServicio(string token, decimal monto, int diasVencido)
            : base(token)
        {
            Monto = monto;
            DiasVencido = diasVencido;
        }

        public override string Procesar()
        {
            if (TokenSeguridad == "INVALIDO")
                return "Pago rechazado. Token inválido.";

            decimal total = Monto;

            if (DiasVencido > 0)
            {
                double interes = Math.Pow(1.02, DiasVencido);
                total = Monto * (decimal)interes;

                return $"Pago con interés por mora. Total a pagar: ${total:F2}";
            }

            return $"Pago realizado correctamente. Total: ${Monto:F2}";
        }
    }
}