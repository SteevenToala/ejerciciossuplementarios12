namespace Ocho_Reinas.Models;

public class Reina
{
    public int Fila { get; }
    public int Columna { get; }

    public Reina(int fila, int columna)
    {
        Fila = fila;
        Columna = columna;
    }
}
