using PowerGrid;

List<Bateria> baterias = new List<Bateria>();

baterias.Add(new BateriaLitio(40));
baterias.Add(new BateriaSolar(50, 10));

Console.WriteLine("\tPowerGrid\n");

for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Ronda {i}");

    foreach (Bateria bateria in baterias)
    {
        Console.WriteLine(bateria.ConsumirEnergia(20));
    }

    Console.WriteLine();
}

Console.ReadKey();