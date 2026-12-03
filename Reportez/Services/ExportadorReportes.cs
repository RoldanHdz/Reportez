using Reportez.Models;

namespace Reportez.Services;

public class ProgresoExportacion
{
    public int Procesados { get; set; }
    public int Total { get; set; }

    public double Fraccion => Total == 0 ? 0 : (double)Procesados / Total;
}

// Exporta los reportes a un archivo de texto. Cada reporte se procesa en su propio hilo.
public class ExportadorReportes
{
    // ----- Recursos compartidos entre todos los hilos -----
    private readonly object _candado = new object();                          
    private readonly Dictionary<int, string> _resultados = new Dictionary<int, string>();
    private int _procesados;                                                 

    public Action<string>? AlRegistrar { get; set; }

    public async Task ExportarAsync(
        List<Reporte> reportes,
        string rutaArchivo,
        IProgress<ProgresoExportacion> progreso,
        CancellationToken token)
    {
        _resultados.Clear();
        _procesados = 0;
        int total = reportes.Count;

        var tareas = new List<Task>();

        foreach (var reporte in reportes)
        {
            // Task.Run: cada reporte se procesa en un hilo del ThreadPool, sin bloquear la pantalla
            tareas.Add(Task.Run(async () =>
            {
                // Simula un trabajo largo (entre 1.5 y 5 segundos). Si se cancela, aquí se lanza la excepción.
                await Task.Delay(Random.Shared.Next(1500, 5000), token);

                // polimorfismo, cada tipo de reporte da su propio texto y prioridad
                string linea = reporte.ExportarTexto();

                lock (_candado)
                {
                    _resultados[reporte.Id] = linea;
                }

                // suma 1 al contador de forma segura aunque varios hilos terminen al mismo tiempo
                int actual = Interlocked.Increment(ref _procesados);

                AlRegistrar?.Invoke($"Reporte {reporte.Id} procesado (hilo {Environment.CurrentManagedThreadId})");

                // avisa el avance a la barra de progreso
                progreso.Report(new ProgresoExportacion { Procesados = actual, Total = total });
            }, token));
        }

        // Espera a que terminen todos los hilos. Si se canceló, aquí se lanza OperationCanceledException.
        await Task.WhenAll(tareas);
        token.ThrowIfCancellationRequested();

        // Se escribe el archivo en orden por id
        var lineas = new List<string> { "Id|Tipo|Titulo|Estado|Fecha|Prioridad" };
        foreach (int id in _resultados.Keys.OrderBy(k => k))
        {
            lineas.Add(_resultados[id]);
        }
        await File.WriteAllLinesAsync(rutaArchivo, lineas, token);
    }
}
