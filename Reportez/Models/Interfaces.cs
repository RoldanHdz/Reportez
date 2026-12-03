namespace Reportez.Models;

public enum Prioridad
{
    Baja = 1,
    Media = 2,
    Alta = 3
}

// Interfaz 1
public interface IResolvible
{
    bool EstaResuelto { get; }
    void MarcarResuelto();
}

// Interfaz 2
public interface IExportable
{
    string ExportarTexto();
}
