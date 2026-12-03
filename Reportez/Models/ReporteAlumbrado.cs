namespace Reportez.Models;

public class ReporteAlumbrado : Reporte
{
    private string _numeroPoste = string.Empty;

    // Dato propio de esta clase
    public string NumeroPoste
    {
        get => _numeroPoste;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El número de poste es obligatorio.");
            if (value.Trim().Length > 50)
                throw new ArgumentException("El número de poste no puede pasar de 50 caracteres.");
            _numeroPoste = value.Trim();
        }
    }

    public override int IdCategoria => 2;
    public override string Tipo => "Alumbrado";

    public override string DatoEspecifico
    {
        get => NumeroPoste;
        set => NumeroPoste = value;
    }

    // Entre más días lleve apagado, más urgente
    public override Prioridad CalcularPrioridad()
    {
        if (EstaResuelto) return Prioridad.Baja;
        if (DiasTranscurridos >= 7) return Prioridad.Alta;
        if (DiasTranscurridos >= 3) return Prioridad.Media;
        return Prioridad.Baja;
    }

    public override string ObtenerDescripcion() =>
        $"{base.ObtenerDescripcion()} (poste: {NumeroPoste})";
}
