/*=======================================
 * CINE DAW 
 * ======================================
 */


using Cine;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;


Console.WriteLine("Bienvenido al cine Luis Vives");

SalaCine Sala = new SalaCine();
Sala.Iniciar();