namespace Reportez.Models;

// Crea el tipo de reporte correcto según la Categoria de la base de datos
public static class ReporteFactory
{
    public static Reporte Crear(int idCategoria) => idCategoria switch
    {
        1 => new ReporteBache(),
        2 => new ReporteAlumbrado(),
        3 => new ReporteBasura(),
        _ => throw new ArgumentOutOfRangeException(nameof(idCategoria), "Categoría desconocida.")
    };
}
