using Ocho_Reinas.Models;

namespace Ocho_Reinas.Utils;

public interface IVistaTablero
{
    void Mostrar(Tablero tablero);
    string Nombre { get; }
}
