namespace Reportez.Models;

public class Usuario : EntidadBase
{
    private string _nombre = string.Empty;
    private string? _telefono;
    private string? _correo;

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre es obligatorio.");
            if (value.Trim().Length > 100)
                throw new ArgumentException("El nombre no puede pasar de 100 caracteres.");
            _nombre = value.Trim();
        }
    }

    public string? Telefono
    {
        get => _telefono;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length > 20)
                throw new ArgumentException("El teléfono no puede pasar de 20 caracteres.");
            _telefono = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }

    public string? Correo
    {
        get => _correo;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && !value.Contains('@'))
                throw new ArgumentException("El correo no es válido.");
            _correo = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }

    public override string ToString() => Nombre;
}

public class Categoria : EntidadBase
{
    private string _nombre = string.Empty;

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");
            _nombre = value.Trim();
        }
    }

    public string? Descripcion { get; set; }

    public override string ToString() => Nombre;
}

public class Colonia : EntidadBase
{
    private string _nombre = string.Empty;
    private string? _codigoPostal;

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre de la colonia es obligatorio.");
            _nombre = value.Trim();
        }
    }

    public string? CodigoPostal
    {
        get => _codigoPostal;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) &&
                (value.Trim().Length != 5 || !value.Trim().All(char.IsDigit)))
                throw new ArgumentException("El código postal debe tener 5 dígitos.");
            _codigoPostal = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }

    public override string ToString() => Nombre;
}
