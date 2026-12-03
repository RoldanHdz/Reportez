namespace Reportez.Models;

public record ReporteDetalle(
    int IdReporte, string Titulo, string Estado, DateTime FechaCreacion,
    string Categoria, string Colonia, string Reportante);

public record ConteoColoniaCategoria(string Colonia, string Categoria, int Total);
