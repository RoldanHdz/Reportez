using Reportez.ViewModels;

namespace Reportez.Views;

public partial class FormularioReportePage : ContentPage
{
    private readonly FormularioReporteViewModel _vm = new FormularioReporteViewModel();

    public FormularioReportePage()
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
