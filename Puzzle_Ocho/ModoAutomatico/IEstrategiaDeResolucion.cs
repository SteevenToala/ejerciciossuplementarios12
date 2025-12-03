using PuzzleOcho.Compartido;

namespace PuzzleOcho.ModoAutomatico;

/// <summary>
/// PATRÓN STRATEGY - Interfaz que define el contrato para resolver el puzzle.
/// Permite intercambiar diferentes algoritmos de resolución.
/// </summary>
public interface IEstrategiaDeResolucion
{
    List<Tablero>? Resolver(Tablero tableroInicial);
    string Nombre { get; }
}
