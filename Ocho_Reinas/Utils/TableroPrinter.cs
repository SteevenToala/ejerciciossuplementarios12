using Ocho_Reinas.Models;

namespace Ocho_Reinas.Utils;

/// <summary>
/// Clase encargada SOLO de imprimir el tablero en la consola.
/// </summary>
public static class TableroPrinter
{
    public static void Imprimir(Tablero tablero)
    {
        Console.WriteLine("\n   TABLERO DE AJEDREZ (R = Reina)\n");

        // Encabezado de columnas
        Console.Write("    ");
        for (int c = 0; c < tablero.Tamaño; c++)
            Console.Write($"{c}  ");
        Console.WriteLine();
        Console.WriteLine("   " + new string('-', tablero.Tamaño * 3));

        // Filas
        for (int fila = 0; fila < tablero.Tamaño; fila++)
        {
            Console.Write($"{fila} | "); // Número de fila

            for (int col = 0; col < tablero.Tamaño; col++)
            {
                bool hayReina = tablero.Reinas.Any(r => r.Fila == fila && r.Columna == col);
                Console.Write(hayReina ? "R  " : ".  ");
            }

            Console.WriteLine();
        }

        Console.WriteLine();
    }
}