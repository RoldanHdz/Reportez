using Reportez.ViewModels;

namespace Reportez.Views;

public partial class EstadisticasPage : ContentPage
{
    private readonly EstadisticasViewModel _vm = new EstadisticasViewModel();

    public EstadisticasPage()
    {
        InitializeComponent();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarAsync();
    }
}
