namespace Cine;

public class Butaca
{
    private EstadoButaca Estado;

    public Butaca()
    {
        Estado = EstadoButaca.Libre;
    }
    



    public void Comprar()
    {
        
        
    }


    public void Devolver()
    {
        
    }

    public override string ToString()
    {
        return ($"{Estado}");

        
    }
    
    
    
    //
}