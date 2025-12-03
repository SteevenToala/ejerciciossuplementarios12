using PuzzleOcho.Compartido;

namespace PuzzleOcho.Compartido;

/// <summary>
/// Se encarga de mover fichas en el tablero.
/// 
/// USADO POR:
/// - Modo Manual (para validar y ejecutar tus movimientos)
/// - Modo Automático (para generar todos los movimientos posibles)
/// </summary>
public class MoverFichas
{
    /// <summary>
    /// Intenta mover el hueco en una dirección.
    /// Si es válido, devuelve un nuevo tablero.
    /// Si no es válido, devuelve null.
    /// </summary>
    public Tablero? Mover(Tablero tablero, string direccion)
    {
        int hueco = tablero.DondeEstaElHueco;
        int fila = hueco / 3;
        int columna = hueco % 3;

        int nuevaFila = fila;
        int nuevaColumna = columna;

        switch (direccion.ToLower())
        {
            case "arriba":
            case "w":
                nuevaFila--;
                break;
            case "abajo":
            case "s":
                nuevaFila++;
                break;
            case "izquierda":
            case "a":
                nuevaColumna--;
                break;
            case "derecha":
            case "d":
                nuevaColumna++;
                break;
            default:
                return null;
        }

        // ¿Está dentro del tablero?
        if (nuevaFila < 0 || nuevaFila > 2 || nuevaColumna < 0 || nuevaColumna > 2)
            return null;

        int nuevaPosicion = nuevaFila * 3 + nuevaColumna;

        // Intercambiar casillas
        int[] nuevasCasillas = (int[])tablero.Casillas.Clone();
        nuevasCasillas[hueco] = nuevasCasillas[nuevaPosicion];
        nuevasCasillas[nuevaPosicion] = 0;

        return new Tablero(nuevasCasillas);
    }

    /// <summary>
    /// Genera todos los movimientos posibles desde un tablero.
    /// USADO SOLO POR: Modo Automático
    /// </summary>
    public List<Tablero> ObtenerTodosLosMovimientos(Tablero tablero)
    {
        var movimientos = new List<Tablero>();
        string[] direcciones = { "arriba", "abajo", "izquierda", "derecha" };

        foreach (var dir in direcciones)
        {
            var nuevo = Mover(tablero, dir);
            if (nuevo != null)
                movimientos.Add(nuevo);
        }

        return movimientos;
    }
}
