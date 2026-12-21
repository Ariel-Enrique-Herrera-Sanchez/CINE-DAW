namespace Cine;
// Record en vez de clase mas corto.
public record Entrada(string Coordenada, double Precio, DateTime Fecha){

    public override string ToString()
    {
        return $"🎟️=== ENTRADA CINE ===🎟️\nButaca:💺 {Coordenada}\nPrecio:💵 {Precio:0.00} €\nFecha:📅 {Fecha:dd/MM/yyyy HH:mm}\n====================";
    }
    
}