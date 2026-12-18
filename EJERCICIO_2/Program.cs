using System.Threading;

class Ej2
{
    const int LIMITE = 10;

    // Mismo método para los dos hilos el parámetro indica desde dónde empieza
    static void Contar(object? inicio)
    {
        for (int n = (int)inicio!; n <= LIMITE; n += 2)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {n}");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread pares = new Thread(Contar) { Name = "pares" };
        Thread impares = new Thread(Contar) { Name = "impares" };

        pares.Start(0);
        impares.Start(1);

        pares.Join();
        impares.Join();
        Console.WriteLine("Fin");
    }
}