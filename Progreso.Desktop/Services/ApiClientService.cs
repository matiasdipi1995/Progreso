using System.Net.Http.Headers;
using System.Net.Http.Json;
using Progreso.Core.Data;
using Progreso.Core.Models;

namespace Progreso.Desktop.Services;

public record ResultadoSincronizacion(bool Exito, string Mensaje, DateTime? FechaSyncUtc);

public class ApiClientService : IDisposable
{
    public const string UrlProduccion = "https://progreso-api.onrender.com";

    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public ApiClientService(string baseUrl = UrlProduccion)
    {
        _baseUrl = string.IsNullOrWhiteSpace(baseUrl)
            ? UrlProduccion
            : baseUrl.TrimEnd('/');

        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
            {
                if (errors == System.Net.Security.SslPolicyErrors.None)
                    return true;

                // Permitir certificado dev solo en localhost durante pruebas locales
                string host = message.RequestUri?.Host ?? string.Empty;
                return host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || host == "127.0.0.1";
            }
        };

        _http = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(90)
        };
    }

    public async Task<(bool Ok, string Mensaje)> RegistrarAsync(string email, string password)
    {
        var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/registro", new RegistroRequest(email, password));
        string cuerpo = await resp.Content.ReadAsStringAsync();
        return (resp.IsSuccessStatusCode, cuerpo);
    }

    public async Task<(bool Ok, string Mensaje)> VerificarEmailAsync(string email, string codigo)
    {
        var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/verificar-email", new VerificarEmailRequest(email, codigo));
        string cuerpo = await resp.Content.ReadAsStringAsync();
        return (resp.IsSuccessStatusCode, cuerpo);
    }

    public async Task<(bool Ok, AuthResponse? Auth, string Error)> LoginAsync(string email, string password)
    {
        var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/login", new LoginRequest(email, password));
        if (!resp.IsSuccessStatusCode)
        {
            string err = await resp.Content.ReadAsStringAsync();
            return (false, null, string.IsNullOrWhiteSpace(err) ? "No se pudo iniciar sesión." : err);
        }

        var auth = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        return (auth is not null, auth, auth is null ? "Respuesta de login vacía." : string.Empty);
    }

    public async Task<(bool Ok, string Mensaje)> SolicitarRecuperacionAsync(string email)
    {
        var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/solicitar-recuperacion", new SolicitarRecuperacionRequest(email));
        string cuerpo = await resp.Content.ReadAsStringAsync();
        return (resp.IsSuccessStatusCode, cuerpo);
    }

    public async Task<(bool Ok, string Mensaje)> RestablecerPasswordAsync(string email, string codigo, string nuevaPassword)
    {
        var resp = await _http.PostAsJsonAsync($"{_baseUrl}/api/auth/restablecer-password",
            new RestablecerPasswordRequest(email, codigo, nuevaPassword));
        string cuerpo = await resp.Content.ReadAsStringAsync();
        return (resp.IsSuccessStatusCode, cuerpo);
    }

    public async Task<ResultadoSincronizacion> SincronizarAsync(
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
                return new ResultadoSincronizacion(false, $"Error HTTP {(int)resp.StatusCode}: {detalle}", null);
            }

            var remoto = await resp.Content.ReadFromJsonAsync<SyncPayloadDto>();
            if (remoto is null)
                return new ResultadoSincronizacion(false, "La API devolvió un payload vacío.", null);

            // Aplicamos el estado consolidado de la nube en SQLite y lo marcamos como sincronizado
            await AplicarRemotoEnLocalAsync(repoBilleteras, remoto.Billeteras, usuarioId);
            await AplicarRemotoEnLocalAsync(repoMovimientos, remoto.MovimientosBilletera, usuarioId);
            await AplicarRemotoEnLocalAsync(repoMetas, remoto.MetasAhorro, usuarioId);
            await AplicarRemotoEnLocalAsync(repoTareas, remoto.TareasTemporales, usuarioId);
            await AplicarRemotoEnLocalAsync(repoPasos, remoto.PasosTarea, usuarioId);
            await AplicarRemotoEnLocalAsync(repoRutinas, remoto.RutinasFijas, usuarioId);
            await AplicarRemotoEnLocalAsync(repoRegistrosRutina, remoto.RegistrosRutinaDiaria, usuarioId);
            await AplicarRemotoEnLocalAsync(repoPerfiles, remoto.PerfilesSalud, usuarioId);
            await AplicarRemotoEnLocalAsync(repoPesos, remoto.RegistrosPeso, usuarioId);
            await AplicarRemotoEnLocalAsync(repoHabitosTiempo, remoto.RegistrosHabitoTiempo, usuarioId);
            await AplicarRemotoEnLocalAsync(repoLibros, remoto.LibrosLectura, usuarioId);

            DateTime fechaSync = remoto.UltimaSincronizacionUtc ?? DateTime.UtcNow;
            return new ResultadoSincronizacion(true, "Sincronización completada correctamente.", fechaSync);
        }
        catch (Exception ex)
        {
            return new ResultadoSincronizacion(false, $"No se pudo sincronizar (modo offline): {ex.Message}", null);
        }
    }

    private static async Task AplicarRemotoEnLocalAsync<T>(
        RepositorioSincronizable<T> repo,
        IEnumerable<T> itemsRemotos,
        Guid usuarioId) where T : EntidadSincronizable, new()
    {
        foreach (var itemRemoto in itemsRemotos)
        {
            itemRemoto.UsuarioId = usuarioId;
            var existenteLocal = await repo.ObtenerPorIdAsync(itemRemoto.Id);

            if (existenteLocal is null || itemRemoto.UltimaModificacionUtc >= existenteLocal.UltimaModificacionUtc)
            {
                await repo.GuardarDesdeRemotoAsync(itemRemoto, usuarioId);
            }
        }
    }

    public void Dispose() => _http.Dispose();
}