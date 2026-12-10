using System.Net.Http.Headers;
using System.Net.Http.Json;
using Progreso.Core.Data;
using Progreso.Core.Models;

namespace Progreso.Mobile.Services;

public record ResultadoSyncMobile(bool Exito, string Mensaje, DateTime? FechaSyncUtc);

public class MobileApiClientService
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public MobileApiClientService(string baseUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(90)
        };
    }

    public async Task<(bool Ok, string Mensaje)> RegistrarAsync(string email, string password)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/registro", new RegistroRequest(email, password));
            return (resp.IsSuccessStatusCode, await resp.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return (false, $"Error de conexión: {ex.Message}");
        }
    }

    public async Task<(bool Ok, string Mensaje)> VerificarEmailAsync(string email, string codigo)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/verificar-email", new VerificarEmailRequest(email, codigo));
            return (resp.IsSuccessStatusCode, await resp.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return (false, $"Error de conexión: {ex.Message}");
        }
    }

    public async Task<(bool Ok, AuthResponse? Auth, string Error)> LoginAsync(string email, string password)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/login", new LoginRequest(email, password));
            if (!resp.IsSuccessStatusCode)
            {
                string err = await resp.Content.ReadAsStringAsync();
                return (false, null, string.IsNullOrWhiteSpace(err) ? "No se pudo iniciar sesión." : err);
            }

            var auth = await resp.Content.ReadFromJsonAsync<AuthResponse>();
            return (auth is not null, auth, auth is null ? "Respuesta vacía." : string.Empty);
        }
        catch (Exception ex)
        {
            return (false, null, $"Error de conexión: {ex.Message}");
        }
    }

    public async Task<ResultadoSyncMobile> SincronizarAsync(
        LocalDatabaseService dbService,
        Guid usuarioId,
        string tokenJwt)
    {
        try
        {
            await dbService.InicializarAsync();

            var repoBilleteras = new RepositorioSincronizable<Billetera>(dbService);
            var repoMovimientos = new RepositorioSincronizable<MovimientoBilletera>(dbService);
            var repoMetas = new RepositorioSincronizable<MetaAhorro>(dbService);
            var repoTareas = new RepositorioSincronizable<TareaTemporal>(dbService);
            var repoPasos = new RepositorioSincronizable<PasoTarea>(dbService);
            var repoRutinas = new RepositorioSincronizable<RutinaFija>(dbService);
            var repoRegistrosRutina = new RepositorioSincronizable<RegistroRutinaDiaria>(dbService);
            var repoPerfiles = new RepositorioSincronizable<PerfilSalud>(dbService);
            var repoPesos = new RepositorioSincronizable<RegistroPeso>(dbService);
            var repoHabitosTiempo = new RepositorioSincronizable<RegistroHabitoTiempo>(dbService);
            var repoLibros = new RepositorioSincronizable<LibroLectura>(dbService);

            var payload = new SyncPayloadDto
            {
                UltimaSincronizacionUtc = DateTime.UtcNow,
                Billeteras = await repoBilleteras.ObtenerPendientesSincronizacionAsync(usuarioId),
                MovimientosBilletera = await repoMovimientos.ObtenerPendientesSincronizacionAsync(usuarioId),
                MetasAhorro = await repoMetas.ObtenerPendientesSincronizacionAsync(usuarioId),
                TareasTemporales = await repoTareas.ObtenerPendientesSincronizacionAsync(usuarioId),
                PasosTarea = await repoPasos.ObtenerPendientesSincronizacionAsync(usuarioId),
                RutinasFijas = await repoRutinas.ObtenerPendientesSincronizacionAsync(usuarioId),
                RegistrosRutinaDiaria = await repoRegistrosRutina.ObtenerPendientesSincronizacionAsync(usuarioId),
                PerfilesSalud = await repoPerfiles.ObtenerPendientesSincronizacionAsync(usuarioId),
                RegistrosPeso = await repoPesos.ObtenerPendientesSincronizacionAsync(usuarioId),
                RegistrosHabitoTiempo = await repoHabitosTiempo.ObtenerPendientesSincronizacionAsync(usuarioId),
                LibrosLectura = await repoLibros.ObtenerPendientesSincronizacionAsync(usuarioId)
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/api/sync")
            {
                Content = JsonContent.Create(payload)
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenJwt);

            var resp = await _http.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                string detalle = await resp.Content.ReadAsStringAsync();
                return new ResultadoSyncMobile(false, $"Error HTTP {(int)resp.StatusCode}: {detalle}", null);
            }

            var remoto = await resp.Content.ReadFromJsonAsync<SyncPayloadDto>();
            if (remoto is null)
                return new ResultadoSyncMobile(false, "Payload vacío.", null);

            await AplicarRemotoAsync(repoBilleteras, remoto.Billeteras, usuarioId);
            await AplicarRemotoAsync(repoMovimientos, remoto.MovimientosBilletera, usuarioId);
            await AplicarRemotoAsync(repoMetas, remoto.MetasAhorro, usuarioId);
            await AplicarRemotoAsync(repoTareas, remoto.TareasTemporales, usuarioId);
            await AplicarRemotoAsync(repoPasos, remoto.PasosTarea, usuarioId);
            await AplicarRemotoAsync(repoRutinas, remoto.RutinasFijas, usuarioId);
            await AplicarRemotoAsync(repoRegistrosRutina, remoto.RegistrosRutinaDiaria, usuarioId);
            await AplicarRemotoAsync(repoPerfiles, remoto.PerfilesSalud, usuarioId);
            await AplicarRemotoAsync(repoPesos, remoto.RegistrosPeso, usuarioId);
            await AplicarRemotoAsync(repoHabitosTiempo, remoto.RegistrosHabitoTiempo, usuarioId);
            await AplicarRemotoAsync(repoLibros, remoto.LibrosLectura, usuarioId);

            return new ResultadoSyncMobile(true, "Sincronización completada.", remoto.UltimaSincronizacionUtc ?? DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            return new ResultadoSyncMobile(false, $"Sin conexión o error de red: {ex.Message}", null);
        }
    }

    private static async Task AplicarRemotoAsync<T>(
        RepositorioSincronizable<T> repo,
        IEnumerable<T> itemsRemotos,
        Guid usuarioId) where T : EntidadSincronizable, new()
    {
        foreach (var item in itemsRemotos)
        {
            item.UsuarioId = usuarioId;
            var local = await repo.ObtenerPorIdAsync(item.Id);
            if (local is null || item.UltimaModificacionUtc >= local.UltimaModificacionUtc)
                await repo.GuardarDesdeRemotoAsync(item, usuarioId);
        }
    }
}