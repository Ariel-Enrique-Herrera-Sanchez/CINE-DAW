

namespace Cine;


public class SalaCine
{
    private Butaca[,] _butacas;


    public SalaCine()
    {
        _butacas = GeneradorDeDatos.Generar();
    }

    // Metodo que inicia al llamarse desde main
    public void Iniciar()
    {

        string opcion ;
        do
        {
            Console.WriteLine("Eliga una opcion");
            Console.WriteLine("1 COMPRAR ");
            Console.WriteLine("2 DEVOLVER");
            Console.WriteLine("3 LISTAR");
            Console.WriteLine("0 SALIR");
            opcion = Console.ReadLine() ?? "";
            
            // Menu
            switch (opcion)
            {
              case"1":
                  this.Comprar();
                  break;
              case"2":
                  this.Devolver();
                  break;
              case"3":
                  this.Listar();
                  break;
              case"0":
                  Console.WriteLine("Saliendo");
                  break;
              default:
                  Console.WriteLine("Opcion incorrecta");
                  break;
                      
                  
                  
                
             
            }
        } while (opcion != "0");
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
                if (_butacas[i, j].EstaOcupada())
                {
                    _butacas[i, j].Devuelve();
                    return;
                }
            }
        }
        Console.WriteLine("Su devolucion se ha realizado con exito");
    }

    //
}