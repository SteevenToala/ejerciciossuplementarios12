using PuzzleOcho.Compartido;

namespace PuzzleOcho.Compartido;

/// <summary>
/// Muestra el tablero en la pantalla de forma bonita.
/// 
/// USADO POR:
/// - Modo Manual (para mostrarte el tablero mientras juegas)
/// - Modo Automático (para mostrar la solución paso a paso)
/// </summary>
public class MostrarTablero
{
    public void Mostrar(Tablero tablero)
    {
        Console.WriteLine();
        Console.WriteLine("┌─────┬─────┬─────┐");

        for (int fila = 0; fila < 3; fila++)
        {
            Console.Write("│");
            for (int col = 0; col < 3; col++)
            {
                int pos = fila * 3 + col;
                int valor = tablero.Casillas[pos];

                if (valor == 0)
                    Console.Write("     │");
                else
                    Console.Write($"  {valor}  │");
            }
            Console.WriteLine();

            if (fila < 2)
                Console.WriteLine("├─────┼─────┼─────┤");
        }

        Console.WriteLine("└─────┴─────┴─────┘");
        Console.WriteLine();
    }

    public void MostrarMensaje(string texto)
    {
        Console.WriteLine(texto);
    }

    public void MostrarExito(string texto)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ {texto}");
        Console.ResetColor();
    }

    public void MostrarError(string texto)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"✗ {texto}");
        Console.ResetColor();
    }

    public void Limpiar()
    {
        Console.Clear();
    }
}
