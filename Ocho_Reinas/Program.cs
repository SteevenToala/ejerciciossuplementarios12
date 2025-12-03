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
            Console.WriteLine($"Vista actual: {TableroPrinter.VistaActual.Nombre}");
            Console.WriteLine();
            Console.WriteLine("Elije una opcion");
            Console.WriteLine();
            Console.WriteLine("  1 - Resolver automaticamente");
            Console.WriteLine("  2 - Jugar");
            Console.WriteLine("  3 - Cambiar vista del tablero");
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
            else if (opcion == "3")
            {
                CambiarVista();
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

    static void CambiarVista()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("  CAMBIAR VISTA DEL TABLERO");
        Console.WriteLine("  (Patrón Strategy)");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine("Selecciona una vista:");
        Console.WriteLine();
        Console.WriteLine("  1 - Vista Simple (. y R)");
        Console.WriteLine("  2 - Vista Colorida (Ajedrez)");
        Console.WriteLine("  3 - Vista Emojis (👑)");
        Console.WriteLine();
        Console.Write("Tu opción: ");

        string? opcion = Console.ReadLine()?.Trim();

        // ═══════════════════════════════════════════════════════════
        // PATRÓN STRATEGY: Cambiar la estrategia de visualización
        // ═══════════════════════════════════════════════════════════
        switch (opcion)
        {
            case "1":
                TableroPrinter.UsarVistaSimple();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Vista cambiada a Simple");
                Console.ResetColor();
                break;
            case "2":
                TableroPrinter.UsarVistaColorida();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Vista cambiada a Colorida");
                Console.ResetColor();
                break;
            case "3":
                TableroPrinter.UsarVistaEmojis();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Vista cambiada a Emojis");
                Console.ResetColor();
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n✗ Opción no válida");
                Console.ResetColor();
                break;
        }

        Thread.Sleep(1500);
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