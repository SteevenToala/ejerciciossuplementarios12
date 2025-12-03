using PuzzleOcho.Compartido;

namespace PuzzleOcho.ModoAutomatico;

/// <summary>


/// ¿CÓMO FUNCIONA?
/// ---------------
/// 1. Empieza con el tablero inicial en una "cola de espera"
/// 2. Saca el primer tablero de la cola
/// 3. Prueba mover arriba, abajo, izquierda y derecha
/// 4. Si algún movimiento resuelve el puzzle: ¡Éxito!
/// 5. Si no, agrega esos nuevos tableros al FINAL de la cola
/// 6. Repite desde el paso 2

/// EJEMPLO VISUAL:
/// ---------------
/// Si el tablero inicial tiene 4 movimientos posibles:
/// 
///     [Inicio] ← Nivel 0 (1 tablero)
///     /  |  |  \
///    M1 M2 M3 M4 ← Nivel 1 (4 tableros)
///    /\  /\  /\  /\
///   ... ... ... ... ← Nivel 2 (hasta 16 tableros)
/// 
/// BFS explora TODOS los tableros de cada nivel antes de pasar al siguiente.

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

        // ═══════════════════════════════════════════════════════════════
        // ESTRUCTURA PRINCIPAL: La Cola (Queue)
        // ═══════════════════════════════════════════════════════════════
        // Una cola funciona como la fila de un banco: 
        // - Los primeros en entrar son los primeros en salir (FIFO)
        // - Enqueue() agrega al FINAL
        // - Dequeue() saca del PRINCIPIO
        //
        // Guardamos dos cosas en cada entrada:
        // 1. tablero: El estado actual del tablero
        // 2. camino: La lista completa de pasos para llegar ahí
        //
        // Ejemplo: (TableroActual, [TableroInicio, Mov1, Mov2, TableroActual])
        // ═══════════════════════════════════════════════════════════════
        var cola = new Queue<(Tablero tablero, List<Tablero> camino)>();

        var visitados = new HashSet<string> { tableroInicial.Id };

        // Empezar con el tablero inicial
        cola.Enqueue((tableroInicial, new List<Tablero> { tableroInicial }));

        int nodosExplorados = 0;
        const int maxNodos = 100_000; // Máximo 100,000 tableros

        // BUCLE PRINCIPAL: Explorar nivel por nivel
        while (cola.Count > 0)
        {
            // Sacar el primer elemento de la cola
            var (tableroActual, camino) = cola.Dequeue();

            // Incrementar contador de nodos explorados
            nodosExplorados++;
            if (nodosExplorados > maxNodos)
                return null; // Límite alcanzado, no hay solución práctica

            // ───────────────────────────────────────────────────────────
            // Probar TODAS las direcciones posibles desde aquí
            // ───────────────────────────────────────────────────────────
            // ObtenerTodosLosMovimientos intenta mover en las 4 direcciones
            // y devuelve solo los tableros válidos (que se pudieron mover)
            foreach (var siguiente in _mover.ObtenerTodosLosMovimientos(tableroActual))
            {
                if (visitados.Contains(siguiente.Id))
                    continue;

                var nuevoCamino = new List<Tablero>(camino) { siguiente };

                // ───────────────────────────────────────────────────────
                // ¿Este nuevo tablero es la solución?
                // ───────────────────────────────────────────────────────
                if (_verificar.EstaResuelto(siguiente))
                    return nuevoCamino;

                // Marcar como visitado y agregar al FINAL de la cola

                visitados.Add(siguiente.Id);
                cola.Enqueue((siguiente, nuevoCamino));
            }
            
            // Repetir con el siguiente elemento en la cola...
        }

        return null;
    }
}
