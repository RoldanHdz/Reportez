namespace Reportez.Models;

public class ReporteBache : Reporte
{
    private int _profundidadCm;

    // Dato propio de esta clase
    public int ProfundidadCm
    {
        get => _profundidadCm;
        set
        {
            if (value < 0 || value > 200)
                throw new ArgumentException("La profundidad debe estar entre 0 y 200 cm.");
            _profundidadCm = value;
        }
    }

    public override int IdCategoria => 1;
    public override string Tipo => "Bache";

    public override string DatoEspecifico
    {
        get => ProfundidadCm.ToString();
        set
        {
            if (!int.TryParse(value, out var p))
                throw new ArgumentException("La profundidad debe ser un número.");
            ProfundidadCm = p;
        }
    }

    public override Prioridad CalcularPrioridad()
    {
        if (EstaResuelto) return Prioridad.Baja;
        if (ProfundidadCm >= 20) return Prioridad.Alta;
        if (ProfundidadCm >= 10) return Prioridad.Media;
        return Prioridad.Baja;
    }

    public override string ObtenerDescripcion() =>
        $"{base.ObtenerDescripcion()} (profundidad: {ProfundidadCm} cm)";
}
