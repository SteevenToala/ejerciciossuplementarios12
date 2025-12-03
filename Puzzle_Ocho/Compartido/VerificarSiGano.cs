using PuzzleOcho.Compartido;

namespace PuzzleOcho.Compartido;

/// <summary>
/// Verifica si un tablero está resuelto.
/// 
/// USADO POR:
/// - Modo Manual (para saber si ganaste)
/// - Modo Automático (para saber si llegó a la solución)
/// </summary>
public class VerificarSiGano
{
    /// <summary>
    /// El tablero está resuelto cuando está así:
    /// 1  2  3
    /// 4  5  6
    /// 7  8  [vacío]
    /// </summary>
    public bool EstaResuelto(Tablero tablero)
    {
        for (int i = 0; i < 8; i++)
        {
            if (tablero.Casillas[i] != i + 1)
                return false;
        }
        return tablero.Casillas[8] == 0;
    }
}
