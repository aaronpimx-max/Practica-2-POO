using MarketCraft;

List<ItemMercado> items = new List<ItemMercado>();

items.Add(new Pocion("Poción de Vida", 50, 6));
items.Add(new Pocion("Poción de Maná", 40, 15));
items.Add(new MineralRaro("Diamante", 200, 3, 2));
items.Add(new MineralRaro("Rubí", 150, 10, 2));

Console.WriteLine("\tMarketCraft\n");

foreach (ItemMercado item in items)
{
    Console.WriteLine(item.CotizarVenta(10));
}

Console.ReadKey();