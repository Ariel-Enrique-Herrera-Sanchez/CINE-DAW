namespace Cine;

public class SalaCine
{
    private Butaca[,] _butacas;


    public SalaCine()
    {
        _butacas = GeneradorDeDatos.Generar();
    }

    //Intentamos llamar a listar
    public void Iniciar()
    {
        Console.Write("Iniciando...");
        this.Listar();
        Console.Write("Comprando...");
        this.Comprar();
        Console.WriteLine();
        this.Listar();
        Console.WriteLine();
        this.Comprar();
        Console.WriteLine();
        this.Listar();
        
    }

    public void Listar()
    {
        for (int i = 0; i < _butacas.GetLength(0); i++)
        {
            for (int j = 0; j < _butacas.GetLength(1); j++)
            {
                Console.Write($"[{_butacas[i, j]}]");
            }

            Console.WriteLine();
        }
    }


    // Metodo Comprar
    public Entrada? Comprar()
    {
        for (int i = 0; i < _butacas.GetLength(0); i++)
        {
            for (int j = 0; j < _butacas.GetLength(1); j++)
            {
                if (_butacas[i, j].EstaLibre())
                {
                    _butacas[i,j].Compra();
                    string coordenada =$"fila:{i} columna :{j}";
                    Entrada ticket =  new Entrada (coordenada, 7.50, DateTime.Now);
                    Console.Write(ticket);
                    return ticket;
                }
            }
        }

        
        Console.WriteLine("No se pudo comprar");
        return null;
    }

    public void Devolver()
    {
        for (int i = 0; i < _butacas.GetLength(0); i++)
        {
            for (int j = 0; j < _butacas.GetLength(1); j++)
            {
                if (_butacas[i, j].EstaLibre())
                {
                    _butacas[i, j].Devolver();
                    Console.WriteLine("Su devolucion se ha realizado con exito");
                }
            }
        }
    }

    //
}