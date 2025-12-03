using Ocho_Reinas.Models;

/// <summary>
/// Servicio encargado de validar si una reina puede colocarse en una posición segura.
/// Aplica reglas del ajedrez: fila, columna y diagonales.
/// </summary>
public class ValidadorDeReinas
{
    /// <summary>
    /// Verifica si una posición es segura revisando que ninguna reina existente ataque a la nueva.
    /// </summary>
    public bool EsPosicionSegura(Tablero tablero, int fila, int columna)
    {
        Reina nueva = new Reina(fila, columna);

        foreach (var r in tablero.Reinas)
        {
            if (Atacan(r, nueva))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Indica si dos reinas se atacan según las reglas del ajedrez.
    /// </summary>
    private bool Atacan(Reina a, Reina b)
    {
        if (a.Fila == b.Fila) return true;
        if (a.Columna == b.Columna) return true;

        // Diagonal: diferencia absoluta entre filas y columnas
        return Math.Abs(a.Fila - b.Fila) == Math.Abs(a.Columna - b.Columna);
    }
}