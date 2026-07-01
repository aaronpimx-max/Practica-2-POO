using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartToll
{
    public class Vehiculo
    {
        private string _patente;
        private decimal _saldo;

        public string Patente 
        {
            get { return _patente; }
            set 
            {
                if (!string.IsNullOrEmpty(value))
                _patente = value;
            }
        }
        public decimal Saldo 
        { 
            get { return _saldo; }
            set 
            {
                if (value>=0)
                _saldo = value;
            }
        }
        public Vehiculo (string _patente, decimal _saldo) 
        { 
            Patente = _patente;
            Saldo = _saldo;
        }
        public virtual string PagarPeaje (decimal tarifa) 
        {
            if (Saldo >= tarifa) 
            {
                Saldo -= tarifa;
                return $"{Patente}: Peaje pagado | Saldo restante: ${Saldo}";
            }
            return $"{Patente}: Saldo insuficiente... | Saldo: ${Saldo}";
        }
    }
    public class Particular : Vehiculo
    {
        public Particular(string _patente, decimal _saldo)
        : base(_patente, _saldo)
        {
        }
        public override string PagarPeaje(decimal tarifa)
        {
            if (Saldo < tarifa)
            {
                return $"{Patente}: Paso denegado... | Saldo: ${Saldo}";
            }
            return base.PagarPeaje(tarifa);
        }
    }
    public class Camion : Vehiculo
    {
        public int Ejes { get; set; }

        public Camion(string patente, decimal saldo, int ejes)
        : base(patente, saldo)
        {
            Ejes = ejes;
        }

        public override string PagarPeaje(decimal tarifa)
        {
            decimal total = tarifa * Ejes;

            if (Ejes > 4)
                total *= 0.90m;

            if (Saldo >= total)
            {
                Saldo -= total;

                if (Ejes > 4)
                {
                    return $"{Patente}: Peaje pagado (${total}). Descuento del 10% | Saldo restante: ${Saldo}";
                }
                return $"{Patente}: Peaje pagado (${total}) | Saldo restante: ${Saldo}";
            }

            return $"{Patente}: Saldo insuficiente.";
        }
    }
}