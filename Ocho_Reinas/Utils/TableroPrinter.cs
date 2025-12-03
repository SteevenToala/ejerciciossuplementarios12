using Ocho_Reinas.Models;

namespace Ocho_Reinas.Utils;


public static class TableroPrinter
{
  
    private static IVistaTablero _vistaActual = new VistaSimple();

    /// <summary>
    /// Cambia la estrategia de visualización.
    /// </summary>
    public static IVistaTablero VistaActual
    {
        get => _vistaActual;
        set => _vistaActual = value ?? new VistaSimple();
    }

    /// <summary>
    /// Imprime el tablero usando la estrategia actual.
    /// </summary>
    public static void Imprimir(Tablero tablero)
    {
        _vistaActual.Mostrar(tablero);
    }
  
    public static void UsarVistaSimple()
    {
        VistaActual = new VistaSimple();
    }

    public static void UsarVistaColorida()
    {
        VistaActual = new VistaColorida();
    }

    public static void UsarVistaEmojis()
    {
        VistaActual = new VistaEmojis();
    }
}