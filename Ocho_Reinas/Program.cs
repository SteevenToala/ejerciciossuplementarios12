using Ocho_Reinas.Models;
using Ocho_Reinas.Services;
using Ocho_Reinas.Utils;

namespace Ocho_Reinas;


class Program
{
    static void Main()
    {
        Tablero tablero = new Tablero(8);
        BacktrackingSolver solver = new BacktrackingSolver();

        if (solver.Resolver(tablero))
        {
            Console.WriteLine("Solución encontrada:\n");
            TableroPrinter.Imprimir(tablero);
        }
        else
        {
            Console.WriteLine("No existe solución.");
        }
    }
}