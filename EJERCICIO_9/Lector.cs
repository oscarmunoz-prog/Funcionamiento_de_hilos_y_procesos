class Lector
{
    private readonly BufferTransacciones buffer;
    private readonly int numTrabajadores;
    private readonly int numCuentas;
    private readonly Random azar = new Random();
    public Lector(BufferTransacciones buffer, int numTrabajadores, int 
numCuentas)
    {
        this.buffer = buffer;
        this.numTrabajadores = numTrabajadores;
        this.numCuentas = numCuentas;
    }
    public void Run()
    {
        for (int i = 0; i < 200; i++)
        {
            int origen = azar.Next(numCuentas);
            int destino = azar.Next(numCuentas - 1);
            if (destino >= origen)
                destino++; // así el destino nunca es igual al origen
            int cantidad = azar.Next(1, 601);
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        }
        // Un valor de fin por cada trabajador
        for (int i = 0; i < numTrabajadores; i++)
            buffer.Almacenar(Transaccion.Fin());
    }
}