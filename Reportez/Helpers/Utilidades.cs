namespace Reportez.Helpers;

public static class Utilidades
{
    // sirve para filtrar una lista del tipo que sea (reportes, colonias, usuarios...)
    public static List<T> Filtrar<T>(List<T> lista, Func<T, bool> condicion)
    {
        List<T> resultado = new List<T>();

        foreach (T elemento in lista)
        {
            if (condicion(elemento))
            {
                resultado.Add(elemento);
            }
        }

        return resultado;
    }
}