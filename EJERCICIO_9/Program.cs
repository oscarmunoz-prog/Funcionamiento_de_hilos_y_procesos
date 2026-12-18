class Program
{
    const int TRABAJADORES = 3;
    static void Main()
    {
        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(10);
        Thread lector = new Thread(new Lector(buffer, TRABAJADORES, banco.NumCuentas).Run);
Thread[] trabajadores = new Thread[TRABAJADORES];
for (int i = 0; i < TRABAJADORES; i++)
trabajadores[i] = new Thread(new Trabajador(buffer, banco).Run);
lector.Start();
foreach (Thread t in trabajadores)
t.Start();
lector.Join();
foreach (Thread t in trabajadores)
t.Join();
int total = 0;
for (int i = 0; i < banco.NumCuentas; i++)
{
Console.WriteLine($"Cuenta {i}: {banco.Saldo(i)}");
total += banco.Saldo(i);
}
Console.WriteLine($"Suma de saldos: {total} (esperado 5000)");
        Console.WriteLine($"Aplicadas: {banco.Aplicadas}  Rechazadas: {banco.Rechazadas}");
        Console.WriteLine($"Aplicadas + rechazadas: {banco.Aplicadas + banco.Rechazadas} (esperado 200)");
}
}