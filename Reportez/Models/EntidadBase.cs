namespace Reportez.Models;

// Clase abstracta 1: base de todas las entidades de la base de datos
public abstract class EntidadBase
{
    private int _id;

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "El Id no puede ser negativo.");
            _id = value;
        }
    }
}
