using Reportez.Models;
using Reportez.ViewModels;

namespace Reportez.Views;

public partial class ListaReportesPage : ContentPage
{
    private readonly ListaReportesViewModel _vm = new ListaReportesViewModel();

    public ListaReportesPage()
    {
        InitializeComponent();
        BindingContext = _vm;
    }

    // Se ejecuta cada vez que la página aparece (también al regresar del formulario),
    // así la lista siempre está actualizada
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarAsync();
    }

    // Al tocar un reporte, se abre el formulario para editarlo
    private async void Reportes_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Reporte reporte)
        {
            ((CollectionView)sender!).SelectedItem = null;   // quita la selección para poder tocarlo otra vez
            await _vm.EditarCommand.ExecuteAsync(reporte);
        }
    }
}
