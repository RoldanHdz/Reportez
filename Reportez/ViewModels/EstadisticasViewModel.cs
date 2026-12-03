using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Reportez.Data;
using Reportez.Helpers;
using Reportez.Models;
using Reportez.Services;

namespace Reportez.ViewModels;

// ViewModel de la página de estadísticas: muestra los 2 JOIN y exporta los reportes con hilos
public partial class EstadisticasViewModel : ObservableObject
{
    private readonly ConsultasRepositorio _consultas = new ConsultasRepositorio();
    private List<ConteoColoniaCategoria> _todosLosConteos = new List<ConteoColoniaCategoria>();

    // Se usa para poder cancelar la exportación
    private CancellationTokenSource? _cts;

    // Consultas JOIN 
    public ObservableCollection<ReporteDetalle> Detalles { get; } = new ObservableCollection<ReporteDetalle>();
    public ObservableCollection<ConteoColoniaCategoria> Conteos { get; } = new ObservableCollection<ConteoColoniaCategoria>();

    [ObservableProperty]
    private string filtroColonia = "";

    [ObservableProperty]
    private string mensaje = "";

    partial void OnFiltroColoniaChanged(string value)
    {
        AplicarFiltro();
    }

    // Exportación
    public ObservableCollection<string> Registro { get; } = new ObservableCollection<string>();

    [ObservableProperty] private double progreso;
    [ObservableProperty] private string textoProgreso = "";
    [ObservableProperty] private string estadoExportacion = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeExportar))]
    private bool estaExportando;

    public bool PuedeExportar => !EstaExportando;

    [RelayCommand]
    public async Task CargarAsync()
    {
        try
        {
            Mensaje = "";

            // JOIN 1
            Detalles.Clear();
            foreach (var detalle in await _consultas.ObtenerReportesDetalleAsync())
            {
                Detalles.Add(detalle);
            }

            // JOIN 2
            _todosLosConteos = await _consultas.ObtenerConteoPorColoniaAsync();
            AplicarFiltro();
        }
        catch (Exception ex)
        {
            Mensaje = "No se pudo leer la base de datos: " + ex.Message;
        }
    }

    private void AplicarFiltro()
    {
        string texto = FiltroColonia ?? "";

        // Filtrar<T>
        var filtrados = Utilidades.Filtrar(_todosLosConteos,
            c => c.Colonia.Contains(texto, StringComparison.OrdinalIgnoreCase));

        Conteos.Clear();
        foreach (var conteo in filtrados)
        {
            Conteos.Add(conteo);
        }
    }

    [RelayCommand]
    private async Task ExportarAsync()
    {
        if (EstaExportando)
            return;

        var cts = new CancellationTokenSource();
        _cts = cts;

        EstaExportando = true;
        Progreso = 0;
        TextoProgreso = "";
        EstadoExportacion = "Leyendo reportes...";
        Registro.Clear();

        try
        {
            // async/await: se lee la base de datos sin congelar la pantalla
            List<Reporte> reportes = await new ReporteRepositorio().ObtenerTodosAsync(cts.Token);

            // Progress<T>
            var reporteDeProgreso = new Progress<ProgresoExportacion>(p =>
            {
                Progreso = p.Fraccion;
                TextoProgreso = $"Procesados {p.Procesados} de {p.Total}";
            });

            string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string ruta = Path.Combine(carpeta, $"Reportes_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

            var exportador = new ExportadorReportes();
            exportador.AlRegistrar = EscribirRegistro;

            EstadoExportacion = "Exportando...";
            await exportador.ExportarAsync(reportes, ruta, reporteDeProgreso, cts.Token);

            EstadoExportacion = "Exportación terminada. Archivo guardado en: " + ruta;
        }
        catch (OperationCanceledException)
        {
            EstadoExportacion = "Exportación cancelada. No se creó ningún archivo.";
        }
        catch (Exception ex)
        {
            EstadoExportacion = "Error al exportar: " + ex.Message;
        }
        finally
        {
            EstaExportando = false;
            cts.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private void CancelarExportacion()
    {
        // Avisa a todos los hilos que deben detenerse
        _cts?.Cancel();
    }

    // Este método lo llaman los hilos de fondo. La pantalla solo se puede modificar desde el hilo principal
    private void EscribirRegistro(string texto)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Registro.Add(texto);
        });
    }
}
