namespace SecureBank
{
    public class Transaccion
    {
        private string _tokenSeguridad;

        public string TokenSeguridad
        {
            get { return _tokenSeguridad; }
            set
            {
                if (value.Length == 8)
                    _tokenSeguridad = value;
                else
                    _tokenSeguridad = "INVALIDO";
            }
        }

        public Transaccion(string tokenSeguridad)
        {
            TokenSeguridad = tokenSeguridad;
        }

        public virtual string Procesar()
        {
            if (TokenSeguridad == "INVALIDO")
                return "Token inválido.";

            return "Transacción procesada correctamente.";
        }
    }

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
                return "Token inválido.";

            if (Monto > 500000)
                return "Requiere autorización presencial.";

            return $"Transferencia realizada a {CuentaDestino} | Monto: ${Monto}";
        }
    }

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
                return "Token inválido.";

            decimal total = Monto;

            if (DiasVencido > 0)
            {
                total += Monto * 0.02m * DiasVencido;
                return $"Pago con interés por mora. Total: ${total}";
            }

            return $"Pago realizado. Total: ${Monto}";
        }
    }
}