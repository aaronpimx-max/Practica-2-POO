using SmartToll;

List<Vehiculo> vehiculos = new List<Vehiculo>();

vehiculos.Add(new Particular("AAA111", 300));
vehiculos.Add(new Particular("BBB222", 50));
vehiculos.Add(new Camion("CCC333", 1500, 6));
vehiculos.Add(new Camion("DDD444", 300, 3));

Console.WriteLine("\tSistema de Peaje");

decimal tarifaBase = 100;

foreach (Vehiculo vehiculo in vehiculos)
{
    Console.WriteLine(vehiculo.PagarPeaje(tarifaBase));
}

Console.ReadKey();
