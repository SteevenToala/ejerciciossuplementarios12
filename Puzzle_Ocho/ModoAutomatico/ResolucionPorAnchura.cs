using PuzzleOcho.Compartido;

namespace PuzzleOcho.ModoAutomatico;

/// <summary>
/// PATRÓN STRATEGY - Estrategia alternativa: Búsqueda en Anchura (BFS).
/// 
/// Explora todos los movimientos posibles nivel por nivel.
/// Es más lento que IDA* pero garantiza encontrar la solución más corta.
/// </summary>
public class ResolucionPorAnchura : IEstrategiaDeResolucion
{
    private readonly MoverFichas _mover;
    private readonly VerificarSiGano _verificar;

    public string Nombre => "BFS (Búsqueda en Anchura)";

    public ResolucionPorAnchura()
    {
        _mover = new MoverFichas();
        _verificar = new VerificarSiGano();
    }

    public List<Tablero>? Resolver(Tablero tableroInicial)
    {
        if (_verificar.EstaResuelto(tableroInicial))
            return new List<Tablero> { tableroInicial };

        var cola = new Queue<(Tablero tablero, List<Tablero> camino)>();
        var visitados = new HashSet<string> { tableroInicial.Id };

        cola.Enqueue((tableroInicial, new List<Tablero> { tableroInicial }));

        int nodosExplorados = 0;
        const int maxNodos = 100_000; // Límite más bajo que IDA*

        while (cola.Count > 0)
        {
            var (tableroActual, camino) = cola.Dequeue();

            nodosExplorados++;
            if (nodosExplorados > maxNodos)
                return null;

            foreach (var siguiente in _mover.ObtenerTodosLosMovimientos(tableroActual))
            {
                if (visitados.Contains(siguiente.Id))
                    continue;

                var nuevoCamino = new List<Tablero>(camino) { siguiente };

                if (_verificar.EstaResuelto(siguiente))
                    return nuevoCamino;

                visitados.Add(siguiente.Id);
                cola.Enqueue((siguiente, nuevoCamino));
            }
        }

        return null;
    }
}
