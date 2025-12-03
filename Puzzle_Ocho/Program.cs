using PuzzleOcho.Compartido;
using PuzzleOcho.ModoManual;
using PuzzleOcho.ModoAutomatico;

/// <summary>
/// PATRÓN STRATEGY aplicado de forma simple:
/// - IEstrategiaDeResolucion: define el contrato
/// - ResolverAutomaticamente: estrategia con IDA*
/// - ResolucionPorAnchura: estrategia con BFS
/// 
/// Permite cambiar el algoritmo fácilmente sin modificar el resto del código.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Cosas que se usan en ambos modos
        var mostrar = new MostrarTablero();

        // El modo manual
        var modoManual = new JuegoManual();

        // PATRÓN STRATEGY: Puedes elegir qué estrategia usar
        IEstrategiaDeResolucion estrategiaActual = new ResolverAutomaticamente();

        var verificar = new VerificarSiGano();

        // Tablero inicial (puedes cambiarlo)
        int[] fichas = { 1, 2, 3, 4, 5, 6, 0, 7, 8 };
        var tableroActual = new Tablero(fichas);

        // ═══════════════════════════════════════════════════════════════
        // MENÚ PRINCIPAL
        // ═══════════════════════════════════════════════════════════════

        while (true)
        {
            mostrar.Limpiar();
            mostrar.MostrarMensaje("═══════════════════════════════════════");
            mostrar.MostrarMensaje("  PUZZLE DE 8 FICHAS");
            mostrar.MostrarMensaje("═══════════════════════════════════════");
            mostrar.MostrarMensaje("");
            mostrar.MostrarMensaje("Tablero actual:");
            mostrar.Mostrar(tableroActual);

            mostrar.MostrarMensaje("¿Qué quieres hacer?");
            mostrar.MostrarMensaje("");
            mostrar.MostrarMensaje("  1 - Que la computadora lo resuelva");
            mostrar.MostrarMensaje("  2 - Jugar yo mismo");
            mostrar.MostrarMensaje("  3 - Cambiar el tablero");
            mostrar.MostrarMensaje("  0 - Salir");
            mostrar.MostrarMensaje("");
            Console.Write("Tu opción: ");

            string? opcion = Console.ReadLine()?.Trim();

            // ═══════════════════════════════════════════════════════════
            // OPCIÓN 0: SALIR
            // ═══════════════════════════════════════════════════════════
            if (opcion == "0")
            {
                mostrar.MostrarMensaje("\n¡Hasta luego!");
                break;
            }

            // ═══════════════════════════════════════════════════════════
            // OPCIÓN 1: MODO AUTOMÁTICO
            // ═══════════════════════════════════════════════════════════
            if (opcion == "1")
            {
                // Primero elegir la estrategia
                mostrar.Limpiar();
                mostrar.MostrarMensaje("═══════════════════════════════════════");
                mostrar.MostrarMensaje("  SELECCIONAR ALGORITMO");
                mostrar.MostrarMensaje("═══════════════════════════════════════");
                mostrar.MostrarMensaje("");
                mostrar.MostrarMensaje("Algoritmo actual: " + estrategiaActual.Nombre);
                mostrar.MostrarMensaje("");
                mostrar.MostrarMensaje("  1 - IDA* (rápido, más complejo)");
                mostrar.MostrarMensaje("  2 - BFS (simple, más lento)");
                mostrar.MostrarMensaje("  0 - Volver");
                mostrar.MostrarMensaje("");
                Console.Write("Tu opción: ");
                
                string? opcionAlgoritmo = Console.ReadLine()?.Trim();
                
                if (opcionAlgoritmo == "0")
                    continue;
                    
                if (opcionAlgoritmo == "1")
                    estrategiaActual = new ResolverAutomaticamente();
                else if (opcionAlgoritmo == "2")
                    estrategiaActual = new ResolucionPorAnchura();
                else
                {
                    mostrar.MostrarError("Opción no válida.");
                    Thread.Sleep(1500);
                    continue;
                }

                // Ahora resolver con la estrategia elegida
                mostrar.Limpiar();
                mostrar.MostrarMensaje("═══════════════════════════════════════");
                mostrar.MostrarMensaje("  MODO AUTOMÁTICO");
                mostrar.MostrarMensaje("═══════════════════════════════════════");
                mostrar.MostrarMensaje("");
                mostrar.MostrarMensaje("Usando: " + estrategiaActual.Nombre);
                mostrar.MostrarMensaje("");
                mostrar.Mostrar(tableroActual);

                if (verificar.EstaResuelto(tableroActual))
                {
                    mostrar.MostrarExito("¡Ya está resuelto!");
                    mostrar.MostrarMensaje("\nPresiona Enter...");
                    Console.ReadLine();
                    continue;
                }

                mostrar.MostrarMensaje("La computadora está pensando...");
                mostrar.MostrarMensaje("");

                var cronometro = System.Diagnostics.Stopwatch.StartNew();
                var solucion = estrategiaActual.Resolver(tableroActual);
                cronometro.Stop();

                if (solucion == null)
                {
                    mostrar.MostrarError("No se pudo resolver.");
                    mostrar.MostrarMensaje("\nPresiona Enter...");
                    Console.ReadLine();
                    continue;
                }

                mostrar.MostrarExito($"¡Resuelto en {cronometro.ElapsedMilliseconds} ms!");
                mostrar.MostrarMensaje($"Se necesitan {solucion.Count - 1} movimientos.");
                mostrar.MostrarMensaje("\nPresiona Enter para ver la solución...");
                Console.ReadLine();

                // Mostrar solución paso a paso
                for (int i = 0; i < solucion.Count; i++)
                {
                    mostrar.Limpiar();
                    mostrar.MostrarMensaje($"═══ Paso {i} de {solucion.Count - 1} ═══");
                    mostrar.MostrarMensaje("");
                    mostrar.Mostrar(solucion[i]);
                    if (i < solucion.Count - 1)
                        Thread.Sleep(400);
                }

                mostrar.MostrarExito("¡Puzzle resuelto!");
                mostrar.MostrarMensaje("\nPresiona Enter...");
                Console.ReadLine();

                tableroActual = solucion[^1];
                continue;
            }

            // ═══════════════════════════════════════════════════════════
            // OPCIÓN 2: MODO MANUAL
            // ═══════════════════════════════════════════════════════════
            if (opcion == "2")
            {
                tableroActual = modoManual.Jugar(tableroActual);
                continue;
            }

            // ═══════════════════════════════════════════════════════════
            // OPCIÓN 3: CAMBIAR TABLERO
            // ═══════════════════════════════════════════════════════════
            if (opcion == "3")
            {
                mostrar.Limpiar();
                mostrar.MostrarMensaje("═══════════════════════════════════════");
                mostrar.MostrarMensaje("  CAMBIAR TABLERO");
                mostrar.MostrarMensaje("═══════════════════════════════════════");
                mostrar.MostrarMensaje("");
                mostrar.MostrarMensaje("Escribe 9 números del 0 al 8, separados por espacios.");
                mostrar.MostrarMensaje("Ejemplo: 1 2 3 4 5 6 0 7 8");
                mostrar.MostrarMensaje("");
                Console.Write("Nuevo tablero: ");

                string? entrada = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(entrada))
                {
                    mostrar.MostrarError("No escribiste nada.");
                    Thread.Sleep(1500);
                    continue;
                }

                try
                {
                    var numeros = entrada.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(int.Parse)
                                        .ToArray();

                    if (numeros.Length != 9)
                    {
                        mostrar.MostrarError("Deben ser 9 números.");
                        Thread.Sleep(1500);
                        continue;
                    }

                    if (!numeros.OrderBy(n => n).SequenceEqual(Enumerable.Range(0, 9)))
                    {
                        mostrar.MostrarError("Usa números del 0 al 8, sin repetir.");
                        Thread.Sleep(1500);
                        continue;
                    }

                    tableroActual = new Tablero(numeros);
                    mostrar.MostrarExito("¡Tablero cambiado!");
                    Thread.Sleep(1500);
                }
                catch
                {
                    mostrar.MostrarError("Formato incorrecto.");
                    Thread.Sleep(1500);
                }
                continue;
            }

            // ═══════════════════════════════════════════════════════════
            // OPCIÓN NO VÁLIDA
            // ═══════════════════════════════════════════════════════════
            mostrar.MostrarError("Opción no válida. Escribe 0, 1, 2 o 3.");
            Thread.Sleep(1500);
        }
    }
}
