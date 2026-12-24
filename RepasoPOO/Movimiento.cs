namespace RepasoPOO;

public class Movimiento
{
    public TipoMovimiento Tipo {get; set;}
    public DateTime Fecha {get; set;}
    public double Valor {get; set;}

    public void Imprimir()
    {
        string detalle = Tipo == TipoMovimiento.Deposito ? "DEP " : "RET ";
        detalle += Valor.ToString("##.##");
        detalle += " ";
        detalle += Fecha.ToString("dd-MM-yyyy HH:mm");
        
        Console.WriteLine(detalle);
    }
}