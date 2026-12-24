//Console.WriteLine("Hello, World!");

using RepasoPOO;

CuentaBancaria cuenta = 
    new CuentaBancaria("Angel Pincay", 12345);

bool escogioSalir =  false;

while (!escogioSalir)
{
    Console.WriteLine($"Estimado {cuenta.Propietario}, escoja una opción");
    Console.WriteLine("1: Consultar Saldo");
    Console.WriteLine("2: Depositar");
    Console.WriteLine("3: Retirar");
    Console.WriteLine("4: Mostrar Movimientos");
    Console.WriteLine("5: Salir");
    
    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.WriteLine($"Su saldo es: {cuenta.CalcularSaldo()}");
            break;
        case "2":
            Console.WriteLine("Ingrese el valor a depositar: ");
            string valor = Console.ReadLine();

            if (double.TryParse(valor, out double valorIngresado))
            {
                cuenta.Depositar(valorIngresado);
                Console.WriteLine("Depósito exitoso");
            }
            else
            {
                Console.WriteLine("Valor ingresado incorrecto");
            }
            
            break;
        
        case "3":
            Console.WriteLine("Ingrese el valor a retirar: ");
            
            string valorRetirar = Console.ReadLine();

            if (double.TryParse(valorRetirar, out double valorRetirarIngresado))
            {
                try
                {
                    cuenta.Retirar(valorRetirarIngresado);
                    Console.WriteLine("Retiro exitoso");
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }

            break;
        case "4":
            cuenta.ImprimirMovimientos();
            break;
        case "5":
            Console.WriteLine("Gracias por usar nuestros servicios");
            escogioSalir = true;
            break;
        default:
            Console.WriteLine("Opción no válida");
            break;
    }
}