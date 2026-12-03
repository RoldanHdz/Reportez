using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Reportez.Data;
using Reportez.Helpers;
using Reportez.Models;

namespace Reportez.ViewModels;

// ViewModel de la página principal: lista de reportes con filtro y navegación a formulario y estadísticas
public partial class ListaReportesViewModel : ObservableObject
{
    private readonly ReporteRepositorio _repo = new ReporteRepositorio();
    private List<Reporte> _todos = new List<Reporte>();

    // ObservableCollection: cuando se agregan o quitan elementos, la pantalla se actualiza sola
    public ObservableCollection<Reporte> Reportes { get; } = new ObservableCollection<Reporte>();

    public List<string> Filtros { get; } = new List<string> { "Todos", "Pendiente", "En proceso", "Resuelto" };

    // [ObservableProperty] genera la propiedad "FiltroSeleccionado" con aviso de cambios
    [ObservableProperty]
    private string filtroSeleccionado = "Todos";

    [ObservableProperty]
    private string mensaje = "";

    // Se ejecuta automáticamente cada vez que cambia FiltroSeleccionado
    partial void OnFiltroSeleccionadoChanged(string value)
    {
        AplicarFiltro();
    }

    [RelayCommand]
    public async Task CargarAsync()
    {
        try
        {
            Mensaje = "";
            _todos = await _repo.ObtenerTodosAsync();
            AplicarFiltro();
        }
        catch (Exception ex)
        {
            Mensaje = "No se pudo leer la base de datos: " + ex.Message;
        }
    }

    private void AplicarFiltro()
    {
        List<Reporte> resultado;

        if (FiltroSeleccionado == null || FiltroSeleccionado == "Todos")
        {
            resultado = _todos;
        }
        else
        {
            // Filtrar<T>
            resultado = Utilidades.Filtrar(_todos, r => r.Estado == FiltroSeleccionado);
        }

        Reportes.Clear();
        foreach (var reporte in resultado)
        {
            Reportes.Add(reporte);
        }
    }

    [RelayCommand]
    private async Task NuevoAsync()
    {
        await Shell.Current.GoToAsync("formulario");
    }

    // Navegación con parámetro
    [RelayCommand]
    private async Task EditarAsync(Reporte reporte)
    {
        await Shell.Current.GoToAsync($"formulario?id={reporte.Id}");
    }

    [RelayCommand]
    private async Task IrEstadisticasAsync()
    {
        await Shell.Current.GoToAsync("estadisticas");
    }
}
