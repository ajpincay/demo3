namespace RepasoPOO;

public class CuentaBancaria
{
    public string Propietario { get; set; }
    public int NumeroCuenta { get; set; }
    private double SaldoCuenta { get; set; }
    private List<Movimiento> Movimientos { get; set; }

    public CuentaBancaria(string propietario, int numeroCuenta)
    {
        Propietario = propietario;
        NumeroCuenta = numeroCuenta;
        SaldoCuenta = 0;
        Movimientos = new List<Movimiento>();
    }

    public void Depositar(double valor)
    {
        SaldoCuenta += valor;
        
        Movimiento movDeposito = new Movimiento();
        movDeposito.Tipo = TipoMovimiento.Deposito;
        movDeposito.Valor = valor;
        movDeposito.Fecha = DateTime.Now;
        Movimientos.Add(movDeposito);
    }
    
    public void Retirar(double valor)
    {
        if (SaldoCuenta < valor)
            throw new Exception("Saldo insuficiente");
        
        SaldoCuenta -= valor;
        
        Movimiento movDeposito = new Movimiento();
        movDeposito.Tipo = TipoMovimiento.Retiro;
        movDeposito.Valor = valor;
        movDeposito.Fecha = DateTime.Now;
        Movimientos.Add(movDeposito);
    }

    public double CalcularSaldo()
    {
        return SaldoCuenta;
    }

    public void ImprimirMovimientos()
    {
        if (Movimientos.Count == 0)
        {
            Console.WriteLine("No se han registrado movimientos");
            return;
        }

        foreach (var movimiento in Movimientos)
        {
            movimiento.Imprimir();
        }
    }
}