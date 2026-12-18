class Transaccion
{
    public int Origen { get; }
    public int Destino { get; }
    public int Cantidad { get; }

    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
    }

    // Valor especial que avisa a un trabajador de que no quedan más transferencias
    public static Transaccion Fin()
    {
        return new Transaccion(-1, -1, 0);
    }

    public bool EsFin
    {
        get { return Origen < 0; }
    }
}