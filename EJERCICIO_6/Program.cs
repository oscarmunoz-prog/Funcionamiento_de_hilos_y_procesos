class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get { lock (cerrojo) { return saldo; } }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Ingresa {cantidad}. Saldo: {saldo}");
            Monitor.PulseAll(cerrojo); // avisa a los que esperan saldo
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            while (saldo < cantidad)
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Quiere retirar {cantidad} pero hay {saldo}. Espera...");
                Monitor.Wait(cerrojo);
            }
            saldo -= cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Retira {cantidad}. Saldo: {saldo}");
        }
    }
}

class Ej6B
{
    static void Main()
    {
        Cuenta c = new Cuenta(0);
        Thread retira = new Thread(() => c.Retirar(50)) { Name = "retira" };
        Thread ingresa = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                c.Ingresar(10);
                Thread.Sleep(100);
            }
        }) { Name = "ingresa" };

        retira.Start();
        ingresa.Start();
        retira.Join();
        ingresa.Join();

        Console.WriteLine($"Saldo final: {c.Saldo} (esperado 0)");
    }
}