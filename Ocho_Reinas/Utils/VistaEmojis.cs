using Ocho_Reinas.Models;

namespace Ocho_Reinas.Utils;


public class VistaEmojis : IVistaTablero
{
    public string Nombre => "Vista Emojis (👑)";

    public void Mostrar(Tablero tablero)
    {
        Console.WriteLine($"\n   {Nombre}\n");

        // Encabezado de columnas
        Console.Write("   ");
        for (int c = 0; c < tablero.Tamaño; c++)
            Console.Write($" {c} ");
        Console.WriteLine();

        // Filas
        for (int fila = 0; fila < tablero.Tamaño; fila++)
        {
            Console.Write($"{fila}  ");

            for (int col = 0; col < tablero.Tamaño; col++)
            {
                bool hayReina = tablero.Reinas.Any(r => r.Fila == fila && r.Columna == col);
                bool casillaBlanca = (fila + col) % 2 == 0;

                if (hayReina)
                {
                    Console.Write("👑 ");
                }
                else
                {
                    Console.Write(casillaBlanca ? "⬜ " : "⬛ ");
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine();
    }
}
