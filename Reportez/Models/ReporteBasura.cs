namespace Reportez.Models;

public class ReporteBasura : Reporte
{
    private string _tipoContenedor = string.Empty;

    // Dato propio de esta clase
    public string TipoContenedor
    {
        get => _tipoContenedor;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El tipo de contenedor es obligatorio.");
            if (value.Trim().Length > 50)
                throw new ArgumentException("El tipo de contenedor no puede pasar de 50 caracteres.");
            _tipoContenedor = value.Trim();
        }
    }

    public override int IdCategoria => 3;
    public override string Tipo => "Basura";

    public override string DatoEspecifico
    {
        get => TipoContenedor;
        set => TipoContenedor = value;
    }

    // La basura se vuelve problema de salud más rápido, por eso los plazos son más cortos
    public override Prioridad CalcularPrioridad()
    {
        if (EstaResuelto) return Prioridad.Baja;
        if (DiasTranscurridos >= 3) return Prioridad.Alta;
        if (DiasTranscurridos >= 1) return Prioridad.Media;
        return Prioridad.Baja;
    }

    public override string ObtenerDescripcion() =>
        $"{base.ObtenerDescripcion()} (contenedor: {TipoContenedor})";
}
