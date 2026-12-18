class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin; // tramo [ini, fin)
    public long Resultado { get; private set; }
    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }
    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++)
            suma += datos[i];
        Resultado = suma;
    }
}
class Ej3
{
    const int N = 1000, HILOS = 8;
    static void Main()
    {
        int[] datos = new int[N];
        for (int i = 0; i < N; i++)
            datos[i] = i + 1;
        int tramo = N / HILOS;
        Sumador[] sumadores = new Sumador[HILOS];
        Thread[] hilos = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            sumadores[i] = new Sumador(datos, i * tramo, (i + 1) * tramo);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start();
        }
//foreach (Thread h in hilos)
//h.Join();
long total = 0;
foreach (Sumador s in sumadores)
total += s.Resultado;
Console.WriteLine($"Total: {total} (esperado 500500)");
}
}