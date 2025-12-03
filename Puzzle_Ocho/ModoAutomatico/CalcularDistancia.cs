using PuzzleOcho.Compartido;

namespace PuzzleOcho.ModoAutomatico;

/// <summary>
/// MODO AUTOMÁTICO - Calcula qué tan cerca estamos de ganar.
/// 
/// Cuenta cuántos pasos necesita cada ficha para llegar a su lugar correcto.
/// Un número bajo = estamos cerca de ganar.
/// Un número alto = estamos lejos de ganar.
/// 
/// Ejemplo: Si la ficha 5 está a 2 casillas de su posición correcta, suma 2.
/// </summary>
public class CalcularDistancia
{
    /// <summary>
    /// Calcula cuántos pasos faltan para resolver el puzzle.
    /// </summary>
    public int CuantosFaltan(Tablero tablero)
    {
        int totalPasos = 0;

        for (int i = 0; i < 9; i++)
        {
            int ficha = tablero.Casillas[i];

            if (ficha == 0)
                continue;

            // ¿Dónde está esta ficha ahora?
            int filaActual = i / 3;
            int columnaActual = i % 3;

            // ¿Dónde debería estar?
            int lugarCorrecto = ficha - 1;
            int filaCorrecta = lugarCorrecto / 3;
            int columnaCorrecta = lugarCorrecto % 3;

            // Contar pasos necesarios
            int pasos = Math.Abs(filaActual - filaCorrecta) + 
                       Math.Abs(columnaActual - columnaCorrecta);

            totalPasos += pasos;
        }

        return totalPasos;
    }
}
