class Banco
{
private readonly CuentaBancaria[] cuentas = new CuentaBancaria[5];
private readonly object cerrojo = new object();
private int aplicadas, rechazadas;
public Banco()
{
for (int i = 0; i < cuentas.Length; i++)
cuentas[i] = new CuentaBancaria(1000);
}
public int NumCuentas
{
get { return cuentas.Length; }
}
public void Transferir(Transaccion t)
{
lock (cerrojo)
{
if (cuentas[t.Origen].Saldo < t.Cantidad)
{
                rechazadas++;
                return;
            }
            cuentas[t.Origen].Reintegro(t.Cantidad);
            cuentas[t.Destino].Ingreso(t.Cantidad);
            aplicadas++;
        }
    }
    public int Saldo(int i)
    {
        lock (cerrojo) { return cuentas[i].Saldo; }
    }
    public int Aplicadas
    {
        get { lock (cerrojo) { return aplicadas; } }
    }
    public int Rechazadas
    {
        get { lock (cerrojo) { return rechazadas; } }
    }
}