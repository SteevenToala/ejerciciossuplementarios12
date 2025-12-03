using Ocho_Reinas.Models;
using Ocho_Reinas.Services;
using Ocho_Reinas.Utils;

namespace Ocho_Reinas.ModoManual;

/// <summary>
/// Permite al usuario colocar reinas manualmente en el tablero.
/// </summary>
public class JuegoManualReinas
{
    private readonly ValidadorDeReinas _validador;
    private Tablero _tablero;

    public JuegoManualReinas(int tamaño = 8)
    {
        _validador = new ValidadorDeReinas();
        _tablero = new Tablero(tamaño);
    }

    /// <summary>
    /// Inicia el modo de juego manual.
    /// </summary>
    public void Jugar()
    {
        Console.Clear();
        MostrarBienvenida();

        while (_tablero.Reinas.Count < _tablero.Tamaño)
        {
            Console.Clear();
            MostrarEstado();
            
            if (PedirPosicion(out int fila, out int columna))
            {
                if (columna == -1) // Comando especial
                    break;

                if (!_validador.EsPosicionSegura(_tablero, fila, columna))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n✗ ¡Esa posición es atacada por otra reina!");
                    Console.ResetColor();
                    Console.WriteLine("Presiona Enter para continuar...");
                    Console.ReadLine();
                    continue;
                }

                _tablero.ColocarReina(fila, columna);
            }
        }

        if (_tablero.Reinas.Count == _tablero.Tamaño)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("  ¡FELICIDADES! ¡Resolviste el puzzle!");
            Console.WriteLine("═══════════════════════════════════════");
            Console.ResetColor();
            Console.WriteLine();
            TableroPrinter.Imprimir(_tablero);
            Console.WriteLine("\nPresiona Enter para continuar...");
            Console.ReadLine();
        }
    }

    private void MostrarBienvenida()
    {
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("  MODO MANUAL - 8 REINAS");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine("Objetivo: Colocar 8 reinas sin que se ataquen");
        Console.WriteLine();
        Console.WriteLine("Reglas:");
        Console.WriteLine("  • Las reinas no pueden estar en la misma fila");
        Console.WriteLine("  • Las reinas no pueden estar en la misma columna");
        Console.WriteLine("  • Las reinas no pueden estar en la misma diagonal");
        Console.WriteLine();
        Console.WriteLine("Presiona Enter para comenzar...");
        Console.ReadLine();
    }

    private void MostrarEstado()
    {
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"  REINAS COLOCADAS: {_tablero.Reinas.Count}/{_tablero.Tamaño}");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine();
        TableroPrinter.Imprimir(_tablero);
        Console.WriteLine();
    }

    private bool PedirPosicion(out int fila, out int columna)
    {
        fila = -1;
        columna = -1;

        Console.WriteLine("Comandos:");
        Console.WriteLine("  • Escribe 'fila,columna' (ejemplo: 0,4)");
        Console.WriteLine("  • 'deshacer' para quitar la última reina");
        Console.WriteLine("  • 'reiniciar' para empezar de nuevo");
        Console.WriteLine("  • 'menu' para volver al menú");
        Console.WriteLine();
        Console.Write("Tu comando: ");

        string? input = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrEmpty(input))
            return false;

        if (input == "menu" || input == "salir")
        {
            columna = -1;
            return true;
        }

        if (input == "deshacer")
        {
            if (_tablero.Reinas.Count > 0)
            {
                var ultimaReina = _tablero.Reinas[^1];
                _tablero.QuitarReina(ultimaReina.Fila);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"✓ Reina quitada de ({ultimaReina.Fila},{ultimaReina.Columna})");
                Console.ResetColor();
                Thread.Sleep(1000);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ No hay reinas para quitar");
                Console.ResetColor();
                Thread.Sleep(1000);
            }
            return false;
        }

        if (input == "reiniciar")
        {
            _tablero = new Tablero(_tablero.Tamaño);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("✓ Tablero reiniciado");
            Console.ResetColor();
            Thread.Sleep(1000);
            return false;
        }

        // Parsear "fila,columna"
        var partes = input.Split(',');
        if (partes.Length != 2)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✗ Formato incorrecto. Usa: fila,columna (ejemplo: 0,4)");
            Console.ResetColor();
            Thread.Sleep(1500);
            return false;
        }

        if (!int.TryParse(partes[0].Trim(), out fila) || !int.TryParse(partes[1].Trim(), out columna))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✗ Debes ingresar números");
            Console.ResetColor();
            Thread.Sleep(1500);
            return false;
        }

        if (fila < 0 || fila >= _tablero.Tamaño || columna < 0 || columna >= _tablero.Tamaño)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ La posición debe estar entre 0 y {_tablero.Tamaño - 1}");
            Console.ResetColor();
            Thread.Sleep(1500);
            return false;
        }

        // Verificar si ya hay una reina en esa posición
        int filaTemp = fila;
        int columnaTemp = columna;
        if (_tablero.Reinas.Any(r => r.Fila == filaTemp && r.Columna == columnaTemp))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✗ Ya hay una reina en esa posición");
            Console.ResetColor();
            Thread.Sleep(1500);
            return false;
        }

        return true;
    }
}
