namespace Ocho_Reinas.Models;


public class Tablero
{
    public int Tamaño { get; }

    public List<Reina> Reinas { get; }

    public Tablero(int tamaño)
    {
        Tamaño = tamaño;
        Reinas = new List<Reina>();
    }

    /// <summary>
    /// Coloca una reina en la posición especificada.
    /// </summary>
    public void ColocarReina(int fila, int columna)
    {
        Reinas.Add(new Reina(fila, columna));
    }

    /// <summary>
    /// Quita una reina ubicada en la fila específica (para backtracking).
    /// </summary>
    public void QuitarReina(int fila)
    {
        Reinas.RemoveAll(r => r.Fila == fila);
    }
}