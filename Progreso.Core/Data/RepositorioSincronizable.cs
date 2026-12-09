using SQLite;
using Progreso.Core.Models;

namespace Progreso.Core.Data;

public class RepositorioSincronizable<T> where T : EntidadSincronizable, new()
{
    private readonly LocalDatabaseService _dbService;

    public RepositorioSincronizable(LocalDatabaseService dbService)
    {
        _dbService = dbService;
    }

    public async Task<List<T>> ObtenerActivosAsync(Guid usuarioId)
    {
        await _dbService.InicializarAsync();
        return await _dbService.Conexion.Table<T>()
            .Where(x => x.UsuarioId == usuarioId && !x.Eliminado)
            .ToListAsync();
    }

    public async Task<T?> ObtenerPorIdAsync(Guid id)
    {
        await _dbService.InicializarAsync();
        return await _dbService.Conexion.Table<T>()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task GuardarAsync(T entidad, Guid usuarioId)
    {
        await _dbService.InicializarAsync();
        entidad.UsuarioId = usuarioId;
        entidad.UltimaModificacionUtc = DateTime.UtcNow;
        entidad.PendienteSincronizacion = true;

        var existente = await ObtenerPorIdAsync(entidad.Id);
        if (existente is null)
            await _dbService.Conexion.InsertAsync(entidad);
        else
            await _dbService.Conexion.UpdateAsync(entidad);
    }

    // Soft delete: nunca borramos físicamente antes de sincronizar
    public async Task EliminarLogicoAsync(Guid id, Guid usuarioId)
    {
        var entidad = await ObtenerPorIdAsync(id);
        if (entidad is null) return;

        entidad.Eliminado = true;
        entidad.UsuarioId = usuarioId;
        entidad.UltimaModificacionUtc = DateTime.UtcNow;
        entidad.PendienteSincronizacion = true;

        await _dbService.Conexion.UpdateAsync(entidad);
    }

    public async Task<List<T>> ObtenerPendientesSincronizacionAsync(Guid usuarioId)
    {
        await _dbService.InicializarAsync();
        return await _dbService.Conexion.Table<T>()
            .Where(x => x.UsuarioId == usuarioId && x.PendienteSincronizacion)
            .ToListAsync();
    }

    public async Task MarcarComoSincronizadosAsync(IEnumerable<T> entidades)
    {
        await _dbService.InicializarAsync();
        foreach (var item in entidades)
        {
            item.PendienteSincronizacion = false;
            await _dbService.Conexion.UpdateAsync(item);
        }
    }

    public async Task BorrarTodoUsuarioAsync(Guid usuarioId)
    {
        await _dbService.InicializarAsync();
        await _dbService.Conexion.ExecuteAsync("DELETE FROM " + typeof(T).Name + " WHERE UsuarioId = ?", usuarioId);
    }

    public async Task GuardarDesdeRemotoAsync(T entidad, Guid usuarioId)
    {
        await _dbService.InicializarAsync();
        entidad.UsuarioId = usuarioId;
        entidad.PendienteSincronizacion = false;

        var existente = await ObtenerPorIdAsync(entidad.Id);
        if (existente is null)
            await _dbService.Conexion.InsertAsync(entidad);
        else
            await _dbService.Conexion.UpdateAsync(entidad);
    }
}