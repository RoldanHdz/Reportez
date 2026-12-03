using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Reportez.Data;
using Reportez.Models;

namespace Reportez.ViewModels;

// ViewModel del formulario: sirve para CREAR un reporte nuevo
public partial class FormularioReporteViewModel : ObservableObject, IQueryAttributable
{
    private readonly ReporteRepositorio _reporteRepo = new ReporteRepositorio();
    private readonly UsuarioRepositorio _usuarioRepo = new UsuarioRepositorio();
    private readonly CategoriaRepositorio _categoriaRepo = new CategoriaRepositorio();
    private readonly ColoniaRepositorio _coloniaRepo = new ColoniaRepositorio();

    private Reporte? _reporteOriginal;
    private int _idReporte;
    private bool _yaCargado;

    public ObservableCollection<Categoria> Categorias { get; } = new ObservableCollection<Categoria>();
    public ObservableCollection<Colonia> Colonias { get; } = new ObservableCollection<Colonia>();
    public ObservableCollection<Usuario> Usuarios { get; } = new ObservableCollection<Usuario>();
    public List<string> Estados { get; } = new List<string> { "Pendiente", "En proceso", "Resuelto" };

    // Datos del formulario
    [ObservableProperty] private string titulo = "";
    [ObservableProperty] private string descripcion = "";
    [ObservableProperty] private string referencia = "";
    [ObservableProperty] private string datoEspecifico = "";
    [ObservableProperty] private string etiquetaDato = "Dato específico";
    [ObservableProperty] private string estadoSeleccionado = "Pendiente";
    [ObservableProperty] private Categoria? categoriaSeleccionada;
    [ObservableProperty] private Colonia? coloniaSeleccionada;
    [ObservableProperty] private Usuario? usuarioSeleccionado;
    [ObservableProperty] private string nombreUsuarioNuevo = "";
    [ObservableProperty] private string tituloPagina = "Nuevo reporte";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeElegirCategoria))]
    private bool esEdicion;

    public bool PuedeElegirCategoria => !EsEdicion;

    partial void OnCategoriaSeleccionadaChanged(Categoria? value)
    {
        if (value == null)
        {
            EtiquetaDato = "Dato específico";
        }
        else if (value.Id == 1)
        {
            EtiquetaDato = "Profundidad del bache (cm)";
        }
        else if (value.Id == 2)
        {
            EtiquetaDato = "Número de poste";
        }
        else if (value.Id == 3)
        {
            EtiquetaDato = "Tipo de contenedor";
        }
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("id") && int.TryParse(query["id"]?.ToString(), out int id) && id > 0)
        {
            _idReporte = id;
            EsEdicion = true;
            TituloPagina = "Editar reporte";
        }
    }

    [RelayCommand]
    public async Task CargarAsync()
    {
        if (_yaCargado)
            return;

        try
        {
            foreach (var c in await _categoriaRepo.ObtenerTodosAsync()) Categorias.Add(c);
            foreach (var c in await _coloniaRepo.ObtenerTodosAsync()) Colonias.Add(c);
            foreach (var u in await _usuarioRepo.ObtenerTodosAsync()) Usuarios.Add(u);

            if (_idReporte > 0)
            {
                var reporte = await _reporteRepo.ObtenerPorIdAsync(_idReporte);
                if (reporte != null)
                {
                    _reporteOriginal = reporte;
                    Titulo = reporte.Titulo;
                    Descripcion = reporte.Descripcion ?? "";
                    Referencia = reporte.Referencia ?? "";
                    DatoEspecifico = reporte.DatoEspecifico;
                    EstadoSeleccionado = reporte.Estado;
                    CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == reporte.IdCategoria);
                    ColoniaSeleccionada = Colonias.FirstOrDefault(c => c.Id == reporte.IdColonia);
                    UsuarioSeleccionado = Usuarios.FirstOrDefault(u => u.Id == reporte.IdUsuario);
                }
            }

            _yaCargado = true;
        }
        catch (Exception ex)
        {
            await Alerta("No se pudo leer la base de datos: " + ex.Message);
        }
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        try
        {
            if (CategoriaSeleccionada == null)
            {
                await Alerta("Elige una categoría.");
                return;
            }
            if (ColoniaSeleccionada == null)
            {
                await Alerta("Elige una colonia.");
                return;
            }
            if (UsuarioSeleccionado == null && string.IsNullOrWhiteSpace(NombreUsuarioNuevo))
            {
                await Alerta("Elige un usuario o escribe el nombre de uno nuevo.");
                return;
            }

            // 1 Se arma el reporte del tipo correcto. Si algún dato es inválido, las propiedades con validación lanzan un ArgumentException con el motivo.
            Reporte reporte = ReporteFactory.Crear(CategoriaSeleccionada.Id);
            reporte.Titulo = Titulo;
            reporte.Descripcion = Descripcion;
            reporte.Referencia = Referencia;
            reporte.DatoEspecifico = DatoEspecifico;
            reporte.Estado = EstadoSeleccionado;
            reporte.IdColonia = ColoniaSeleccionada.Id;

            // 2 Usuario: uno existente o uno nuevo (se registra solo si el reporte ya es válido)
            if (!string.IsNullOrWhiteSpace(NombreUsuarioNuevo))
            {
                var usuarioNuevo = new Usuario { Nombre = NombreUsuarioNuevo };
                await _usuarioRepo.InsertarAsync(usuarioNuevo);
                reporte.IdUsuario = usuarioNuevo.Id;
            }
            else
            {
                reporte.IdUsuario = UsuarioSeleccionado!.Id;
            }

            // 3) Se guarda: UPDATE si es edición, INSERT si es nuevo
            if (EsEdicion && _reporteOriginal != null)
            {
                reporte.Id = _idReporte;
                reporte.FechaCreacion = _reporteOriginal.FechaCreacion;
                await _reporteRepo.ActualizarAsync(reporte);
            }
            else
            {
                await _reporteRepo.InsertarAsync(reporte);
            }

            await Shell.Current.GoToAsync("..");   // regresa a la lista
        }
        catch (ArgumentException ex)
        {
            await Alerta(ex.Message);   // error de validación
        }
        catch (Exception ex)
        {
            await Alerta("No se pudo guardar: " + ex.Message);
        }
    }

    // Usa el método de la interfaz IResolvible
    [RelayCommand]
    private void MarcarResuelto()
    {
        if (_reporteOriginal == null)
            return;

        _reporteOriginal.MarcarResuelto();
        EstadoSeleccionado = _reporteOriginal.Estado;
    }

    [RelayCommand]
    private async Task EliminarAsync()
    {
        if (!EsEdicion)
            return;

        bool confirmar = await Shell.Current.DisplayAlert("Eliminar", "¿Seguro que quieres eliminar este reporte?", "Sí", "No");
        if (!confirmar)
            return;

        try
        {
            await _reporteRepo.EliminarAsync(_idReporte);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Alerta("No se pudo eliminar: " + ex.Message);
        }
    }

    [RelayCommand]
    private async Task CancelarAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private Task Alerta(string mensaje)
    {
        return Shell.Current.DisplayAlert("Aviso", mensaje, "OK");
    }
}
