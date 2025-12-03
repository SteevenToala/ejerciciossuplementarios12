namespace PuzzleOcho.Compartido;

/// <summary>
/// Representa el tablero del puzzle en un momento específico.
/// Es como una "foto" del juego.
/// 
/// USADO POR:
/// - Modo Manual (cuando tú juegas)
/// - Modo Automático (cuando la computadora resuelve)
/// </summary>
public class Tablero
{
    /// <summary>
    /// Las 9 casillas del tablero (números del 0 al 8).
    /// El 0 es el espacio vacío.
    /// Ejemplo: [1, 2, 3, 4, 5, 6, 7, 8, 0]
    /// </summary>
    public int[] Casillas { get; }

    public Tablero(int[] casillas)
    {
        if (casillas == null || casillas.Length != 9)
            throw new ArgumentException("El tablero debe tener 9 casillas");

        Casillas = (int[])casillas.Clone();
    }

    /// <summary>
    /// ¿Dónde está el espacio vacío? (un número del 0 al 8)
    /// </summary>
    public int DondeEstaElHueco => Array.IndexOf(Casillas, 0);

    /// <summary>
    /// Identificador único de este tablero.
    /// Se usa para recordar tableros que ya vimos.
    /// </summary>
    public string Id => string.Join(",", Casillas);

    public override bool Equals(object? obj) =>
        obj is Tablero otro && Casillas.SequenceEqual(otro.Casillas);

    public override int GetHashCode() => Id.GetHashCode();
}
