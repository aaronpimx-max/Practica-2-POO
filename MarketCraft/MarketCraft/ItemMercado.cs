
namespace MarketCraft
{
    public class ItemMercado
    {
        private string _nombre;
        private decimal _precioBase;
        private int _stock;

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _nombre = value;
            }
        }
        public decimal PrecioBase
        {
            get { return _precioBase; }
            set
            {
                if (value > 0)
                _precioBase = value;
            }
        }
        public int Stock
        {
            get { return _stock; }
            set
            {
                if (value >= 0)
                    _stock = value;
            }
        }

        public ItemMercado(string nombre, decimal precioBase, int stock)
        {
            Nombre = nombre;
            PrecioBase = precioBase;
            Stock = stock;
        }

        public virtual string CotizarVenta(int cantidad)
        {
            decimal total = PrecioBase * cantidad;
            return $"{Nombre}: Total = ${total}";
        }
    }

    public class Pocion : ItemMercado
    {
        public Pocion(string nombre, decimal precioBase, int stock)
        : base(nombre, precioBase, stock)
        {
        }

        public override string CotizarVenta(int cantidad)
        {
            if (cantidad > Stock)
            {
                decimal total = PrecioBase * Stock;
                return $"{Nombre}: Solo hay {Stock} unidades disponibles. Total: ${total}";
            }

            return base.CotizarVenta(cantidad);
        }
    }

    public class MineralRaro : ItemMercado
    {
        public decimal FactorEscasez { get; set; }

        public MineralRaro(string nombre, decimal precioBase, int stock, decimal factorEscasez)
        : base(nombre, precioBase, stock)
        {
            FactorEscasez = factorEscasez;
        }

        public override string CotizarVenta(int cantidad)
        {
            decimal precio = PrecioBase;

            if (Stock < 5)
            {
                precio *= FactorEscasez;
                return $"{Nombre}: Precio inflado por alta demanda. Total: ${precio * cantidad}";
            }

            return $"{Nombre}: Total = ${precio * cantidad}";
        }
    }
}