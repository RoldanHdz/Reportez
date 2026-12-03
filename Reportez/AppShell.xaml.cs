namespace Reportez;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Rutas de las páginas a las que se navega con Shell.Current.GoToAsync(...)
        Routing.RegisterRoute("formulario", typeof(Views.FormularioReportePage));
        Routing.RegisterRoute("estadisticas", typeof(Views.EstadisticasPage));
    }
}
