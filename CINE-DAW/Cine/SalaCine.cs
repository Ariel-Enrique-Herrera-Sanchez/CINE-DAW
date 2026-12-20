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
    public void Comprar()
    {
        for (int i = 0; i < _butacas.GetLength(0); i++)
        {
            for (int j = 0; j < _butacas.GetLength(1); j++)
            {
                if (_butacas[i, j].EstaLibre())
                {
                    _butacas[i,j].Compra();
                    Console.Write($" Butaca comprada en fila:  {i} columna : {j} ");
                    return;
                }
            }
        }
        Console.WriteLine("No se pudo comprar");
        
    }

    //
}