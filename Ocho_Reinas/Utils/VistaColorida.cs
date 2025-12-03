using Ocho_Reinas.Models;

namespace Ocho_Reinas.Utils;


public class VistaColorida : IVistaTablero
{
    public string Nombre => "Vista Colorida (Ajedrez)";

    public void Mostrar(Tablero tablero)
    {
        Console.WriteLine($"\n   {Nombre}\n");

        // Encabezado de columnas
        Console.Write("    ");
        for (int c = 0; c < tablero.Tamaño; c++)
            Console.Write($"{c}  ");
        Console.WriteLine();
        Console.WriteLine("   " + new string('-', tablero.Tamaño * 3));

        // Filas
        for (int fila = 0; fila < tablero.Tamaño; fila++)
        {
            Console.Write($"{fila} | ");

            for (int col = 0; col < tablero.Tamaño; col++)
            {
                // Alternar colores como tablero de ajedrez
                bool casillaBlanca = (fila + col) % 2 == 0;
                bool hayReina = tablero.Reinas.Any(r => r.Fila == fila && r.Columna == col);

                if (hayReina)
                {
                    // Reina en rojo brillante
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("♛  ");
                    Console.ResetColor();
                }
                else
                {
                    // Casilla vacía con color de fondo
                    if (casillaBlanca)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write("   ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        Console.Write("   ");
                        Console.ResetColor();
                    }
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine();
    }
}
