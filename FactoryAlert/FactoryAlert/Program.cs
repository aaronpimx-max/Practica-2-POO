using FactoryAlert;

List<Sensor> sensores = new List<Sensor>();

sensores.Add(new SensorTemperatura("T01", 80));
sensores.Add(new SensorPresion("P01"));

Console.WriteLine("\tFactoryAlert");

foreach (Sensor sensor in sensores)
{
    Console.WriteLine(sensor.EvaluarLectura(90));

    if (sensor is SensorPresion)
    {
        Console.WriteLine(sensor.EvaluarLectura(95));
        Console.WriteLine(sensor.EvaluarLectura(100));
    }
}
Console.ReadKey();