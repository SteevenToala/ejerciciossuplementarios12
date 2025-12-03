using Ocho_Reinas.Models;
using Ocho_Reinas.Services;
using Ocho_Reinas.Utils;
using Ocho_Reinas.ModoManual;

namespace Ocho_Reinas;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("  PROBLEMA DE LAS 8 REINAS");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine();
            Console.WriteLine("¿Qué quieres hacer?");
            Console.WriteLine();
            Console.WriteLine("  1 - Resolver automáticamente (Backtracking)");
            Console.WriteLine("  2 - Jugar manualmente");
            Console.WriteLine("  0 - Salir");
            Console.WriteLine();
            Console.Write("Tu opción: ");

            string? opcion = Console.ReadLine()?.Trim();

            if (opcion == "0")
            {
                Console.WriteLine("\n¡Hasta luego!");
                break;
            }

            if (opcion == "1")
            {
                ResolverAutomaticamente();
            }
            else if (opcion == "2")
            {
                var juegoManual = new JuegoManualReinas(8);
                juegoManual.Jugar();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n✗ Opción no válida");
                Console.ResetColor();
                Thread.Sleep(1500);
            }
        }
    }

    static void ResolverAutomaticamente()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("  RESOLUCIÓN AUTOMÁTICA");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine();

        Tablero tablero = new Tablero(8);
        BacktrackingSolver solver = new BacktrackingSolver();

        Console.WriteLine("Buscando solución...");
        Console.WriteLine();

        if (solver.Resolver(tablero))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ Solución encontrada:");
            Console.ResetColor();
            Console.WriteLine();
            TableroPrinter.Imprimir(tablero);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✗ No existe solución.");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("Presiona Enter para continuar...");
        Console.ReadLine();
    }
}