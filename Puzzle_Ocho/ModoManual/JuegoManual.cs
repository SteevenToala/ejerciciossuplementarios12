using PuzzleOcho.Compartido;

namespace PuzzleOcho.ModoManual;

/// <summary>
/// MODO MANUAL - Aquí juegas TÚ.
/// 
/// Esta clase se encarga de:
/// - Mostrarte el tablero
/// - Leer tus comandos
/// - Mover las fichas según lo que escribas
/// - Avisarte si ganaste
/// </summary>
public class JuegoManual
{
    private readonly MoverFichas _moverFichas;
    private readonly VerificarSiGano _verificar;
    private readonly MostrarTablero _mostrar;

    public JuegoManual()
    {
        _moverFichas = new MoverFichas();
        _verificar = new VerificarSiGano();
        _mostrar = new MostrarTablero();
    }

    /// <summary>
    /// Inicia el modo manual donde tú juegas.
    /// </summary>
    public Tablero Jugar(Tablero tableroInicial)
    {
        var tableroActual = tableroInicial;

        while (true)
        {
            _mostrar.Limpiar();
            _mostrar.MostrarMensaje("═══════════════════════════════════════");
            _mostrar.MostrarMensaje("  MODO MANUAL - ¡Juega tú!");
            _mostrar.MostrarMensaje("═══════════════════════════════════════");
            _mostrar.MostrarMensaje("");
            _mostrar.Mostrar(tableroActual);

            // ¿Ganaste?
            if (_verificar.EstaResuelto(tableroActual))
            {
                _mostrar.MostrarExito("¡FELICIDADES! ¡Resolviste el puzzle!");
                _mostrar.MostrarMensaje("");
                _mostrar.MostrarMensaje("Presiona Enter para volver al menú...");
                Console.ReadLine();
                break;
            }

            _mostrar.MostrarMensaje("Mueve el espacio vacío:");
            _mostrar.MostrarMensaje("  • arriba / abajo / izquierda / derecha");
            _mostrar.MostrarMensaje("  • También: w / s / a / d");
            _mostrar.MostrarMensaje("  • Escribe 'menu' para volver");
            _mostrar.MostrarMensaje("");
            Console.Write("Tu movimiento: ");

            string? comando = Console.ReadLine()?.Trim();

            if (comando == "menu" || comando == "volver")
                break;

            var nuevoTablero = _moverFichas.Mover(tableroActual, comando ?? "");

            if (nuevoTablero == null)
            {
                _mostrar.MostrarError("Movimiento no válido. Intenta otra dirección.");
                Thread.Sleep(1500);
            }
            else
            {
                tableroActual = nuevoTablero;
            }
        }

        return tableroActual;
    }
}
