namespace Reportez.Models;

// Clase abstracta 2
public abstract class Reporte : EntidadBase, IResolvible, IExportable
{
    public static readonly string[] EstadosValidos = { "Pendiente", "En proceso", "Resuelto" };

    private string _titulo = string.Empty;
    private string? _descripcion;
    private string? _referencia;
    private string _estado = "Pendiente";

    public string Titulo
    {
        get => _titulo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El título es obligatorio.");
            if (value.Trim().Length > 100)
                throw new ArgumentException("El título no puede pasar de 100 caracteres.");
            _titulo = value.Trim();
        }
    }

    public string? Descripcion
    {
        get => _descripcion;
        set
        {
            if (value != null && value.Length > 500)
                throw new ArgumentException("La descripción no puede pasar de 500 caracteres.");
            _descripcion = value?.Trim();
        }
    }

    public string? Referencia
    {
        get => _referencia;
        set
        {
            if (value != null && value.Length > 200)
                throw new ArgumentException("La referencia no puede pasar de 200 caracteres.");
            _referencia = value?.Trim();
        }
    }

    public string Estado
    {
        get => _estado;
        set
        {
            var valido = EstadosValidos.FirstOrDefault(e =>
                e.Equals(value?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (valido is null)
                throw new ArgumentException("Estado inválido. Usa: Pendiente, En proceso o Resuelto.");
            _estado = valido;
        }
    }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public int IdUsuario { get; set; }
    public int IdColonia { get; set; }

    // Cada clase derivada
    public abstract int IdCategoria { get; }
    public abstract string Tipo { get; }
    public abstract string DatoEspecifico { get; set; }
    public abstract Prioridad CalcularPrioridad();

    // Virtual
    public virtual string ObtenerDescripcion() => $"[{Tipo}] {Titulo} - {Estado}";

    public virtual string ExportarTexto() =>
        $"{Id}|{Tipo}|{Titulo}|{Estado}|{FechaCreacion:yyyy-MM-dd}|{CalcularPrioridad()}";

    
    public string Resumen => ObtenerDescripcion();
    public string PrioridadTexto => CalcularPrioridad().ToString();

    public bool EstaResuelto => Estado == "Resuelto";
    public void MarcarResuelto() => Estado = "Resuelto";

    protected int DiasTranscurridos => (DateTime.Now - FechaCreacion).Days;
}