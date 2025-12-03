using Ocho_Reinas.Models;

namespace Ocho_Reinas.Services;

/// <summary>
/// Implementa el algoritmo Backtracking para resolver el problema de las 8 reinas.
/// No imprime, no dibuja, solo resuelve.
/// </summary>
public class BacktrackingSolver
{
    private readonly ValidadorDeReinas validador;

    public BacktrackingSolver()
    {
        validador = new ValidadorDeReinas();
    }

    /// <summary>
    /// Intenta colocar reinas fila por fila.
    /// Si se llena el tablero → se encontró solución.
    /// </summary>
    public bool Resolver(Tablero tablero, int fila = 0)
    {
        if (fila >= tablero.Tamaño)
            return true;

        for (int columna = 0; columna < tablero.Tamaño; columna++)
        {
            if (validador.EsPosicionSegura(tablero, fila, columna))
            {
                tablero.ColocarReina(fila, columna);

                if (Resolver(tablero, fila + 1))
                    return true;

                tablero.QuitarReina(fila); // Backtracking
            }
        }

        return false;
    }
}