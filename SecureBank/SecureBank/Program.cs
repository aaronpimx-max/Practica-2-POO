using SecureBank;

List<Transaccion> transacciones = new List<Transaccion>();

transacciones.Add(new Transferencia("ABC12345", 250000, "Cuenta 001"));
transacciones.Add(new Transferencia("XYZ98765", 700000, "Cuenta 002"));
transacciones.Add(new PagoServicio("12345678", 10000, 5));
transacciones.Add(new PagoServicio("123", 5000, 0));

Console.WriteLine("\tSecureBank\n");

foreach (Transaccion t in transacciones)
{
    Console.WriteLine(t.Procesar());
}

Console.ReadKey();