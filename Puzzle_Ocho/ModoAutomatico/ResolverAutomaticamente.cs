using PuzzleOcho.Compartido;

namespace PuzzleOcho.ModoAutomatico;

/// <summary>
/// MODO AUTOMÁTICO - La computadora resuelve el puzzle usando IDA*.
/// 
/// PATRÓN STRATEGY: Esta es una estrategia concreta de resolución.
/// Implementa la interfaz IEstrategiaDeResolucion.
/// 
/// Usa un algoritmo inteligente llamado IDA* que:
/// 1. Explora los caminos que parecen más prometedores primero
/// 2. Si un camino no funciona, retrocede y prueba otro
/// 3. Recuerda tableros que ya vio para no repetir
/// 4. Aumenta gradualmente qué tan lejos explora
/// 
/// Es como buscar un tesoro: primero cerca, luego más lejos.
/// </summary>
public class ResolverAutomaticamente : IEstrategiaDeResolucion
{
    private readonly MoverFichas _mover;
    private readonly VerificarSiGano _verificar;
    private readonly CalcularDistancia _calcular;

    // Variables que usa mientras busca
    private List<Tablero> _camino;
    private HashSet<string> _tablerosVistos;

    public string Nombre => "IDA* (Iterative Deepening A*)";

    public ResolverAutomaticamente()
    {
        _mover = new MoverFichas();
        _verificar = new VerificarSiGano();
        _calcular = new CalcularDistancia();
        _camino = new List<Tablero>();
        _tablerosVistos = new HashSet<string>();
    }

    /// <summary>
    /// Intenta resolver el puzzle.
    /// Devuelve todos los pasos para resolverlo, o null si no puede.
    /// </summary>
    public List<Tablero>? Resolver(Tablero tableroInicial)
    {
        // ¿Ya está resuelto?
        if (_verificar.EstaResuelto(tableroInicial))
            return new List<Tablero> { tableroInicial };

        // Empezar con un límite pequeño
        int limite = _calcular.CuantosFaltan(tableroInicial);

        _camino = new List<Tablero> { tableroInicial };
        _tablerosVistos = new HashSet<string> { tableroInicial.Id };

        int intentos = 0;
        const int maximoIntentos = 2_000_000;

        // Ir aumentando el límite hasta encontrar la solución
        while (true)
        {
            int nuevoLimite = int.MaxValue;

            var resultado = Buscar(0, limite, ref nuevoLimite, ref intentos, maximoIntentos);

            if (resultado == Resultado.Encontrado)
                return new List<Tablero>(_camino);

            if (resultado == Resultado.DemasiadosIntentos)
                return null;

            limite = nuevoLimite;
        }
    }

    private enum Resultado
    {
        Encontrado,
        NecesitaMasEspacio,
        DemasiadosIntentos
    }

    /// <summary>
    /// Busca la solución explorando diferentes caminos.
    /// </summary>
    private Resultado Buscar(int pasosDados, int limite, ref int nuevoLimite, ref int intentos, int maxIntentos)
    {
        var tableroActual = _camino[^1];

        intentos++;
        if (intentos > maxIntentos)
            return Resultado.DemasiadosIntentos;

        // ¿Qué tan prometedor es este camino?
        int valor = pasosDados + _calcular.CuantosFaltan(tableroActual);

        // Si es demasiado largo, cortamos
        if (valor > limite)
        {
            if (valor < nuevoLimite)
                nuevoLimite = valor;
            return Resultado.NecesitaMasEspacio;
        }

        // ¿Ganamos?
        if (_verificar.EstaResuelto(tableroActual))
            return Resultado.Encontrado;

        bool necesitamosExplorMas = false;

        // Probar todos los movimientos posibles
        foreach (var siguiente in _mover.ObtenerTodosLosMovimientos(tableroActual))
        {
            // ¿Ya vimos este tablero?
            if (_tablerosVistos.Contains(siguiente.Id))
                continue;

            // Agregar al camino
            _camino.Add(siguiente);
            _tablerosVistos.Add(siguiente.Id);

            // Buscar desde aquí
            var resultado = Buscar(pasosDados + 1, limite, ref nuevoLimite, ref intentos, maxIntentos);

            if (resultado == Resultado.Encontrado)
                return Resultado.Encontrado;

            if (resultado == Resultado.NecesitaMasEspacio)
                necesitamosExplorMas = true;

            // Retroceder
            _tablerosVistos.Remove(siguiente.Id);
            _camino.RemoveAt(_camino.Count - 1);
        }

        return necesitamosExplorMas ? Resultado.NecesitaMasEspacio : Resultado.DemasiadosIntentos;
    }
}
