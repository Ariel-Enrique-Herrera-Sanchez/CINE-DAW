namespace Cine;

public static class GeneradorDeDatos
{
    // Crea las butacas con que arranca el programa

    public static Butaca[,] Generar()
    {
        var semillas = new Butaca[,]
        {
            { new Butaca(), new Butaca(), new Butaca(), new Butaca(), new Butaca(), },
            { new Butaca(), new Butaca(), new Butaca(), new Butaca(), new Butaca(), },
            { new Butaca(), new Butaca(), new Butaca(), new Butaca(), new Butaca() }

        };

        return semillas;
    }
}