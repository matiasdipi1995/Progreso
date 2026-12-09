using Progreso.Core.Data;
using Progreso.Desktop;
using Progreso.Desktop.Services;

namespace Progreso.Desktop;

public partial class Form1 : Form
{
    private readonly LocalDatabaseService _dbService;
    private readonly SesionLocalService _sesionService;
    private readonly ApiClientService _apiClient;

    public Form1(LocalDatabaseService dbService, SesionLocalService sesionService, ApiClientService apiClient)
    {
        InitializeComponent();
        _dbService = dbService;
        _sesionService = sesionService;
        _apiClient = apiClient;

        var sesion = _sesionService.CargarSesion();
        Text = sesion is not null ? $"Progreso - {sesion.Email}" : "Progreso";

        if (sesion is not null)
        {
            _ = ucFinanzas.InicializarAsync(_dbService, _sesionService);
            _ = ucProductividad.InicializarAsync(_dbService, _sesionService);
            _ = ucSalud.InicializarAsync(_dbService, _sesionService);
            ucConfiguracion.Inicializar(_dbService, _sesionService, _apiClient);
            ucConfiguracion.DatosActualizadosAsync += RefrescarModulosAsync;
        }
    }

    private async Task RefrescarModulosAsync()
    {
        await ucFinanzas.RefrescarTodoAsync();
        await ucProductividad.RefrescarTodoAsync();
        await ucSalud.RefrescarTodoAsync();
    }
}





