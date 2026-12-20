namespace Cine;

public class Butaca
{ 
    private EstadoButaca Estado;

    public Butaca()
    {
        Estado = EstadoButaca.Libre;
    }
// Metodo para verificar si esta libre
    public bool EstaLibre()
    {
        if (Estado == EstadoButaca.Libre)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    public void Compra()
    {
        if (Estado == EstadoButaca.Libre)
        {
            Estado = EstadoButaca.Ocupada;
        }
    }


    public void Devolver()
    {

        if (Estado == EstadoButaca.Ocupada)
        {
            Estado = EstadoButaca.Libre;
        }
        
    }

    
    public override string ToString()
    {
        if (Estado == EstadoButaca.Libre)
            return "L";
        if (Estado == EstadoButaca.Ocupada)
            return "O";
        if (Estado == EstadoButaca.FueraServicio)
            return "F";

        return "[No valido]";
    }


        

    
    
    
    
    //
}