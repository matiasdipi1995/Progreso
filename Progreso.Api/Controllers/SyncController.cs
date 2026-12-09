using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Progreso.Api.Data;
using Progreso.Core.Models;

namespace Progreso.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SyncController : ControllerBase
{
    private readonly ProgresoDbContext _db;

    public SyncController(ProgresoDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<SyncPayloadDto>> Sincronizar([FromBody] SyncPayloadDto clientePayload)
    {
        Guid usuarioId = ObtenerUsuarioId();

        // Finanzas
        await AplicarLastWriteWinsAsync(_db.Billeteras, clientePayload.Billeteras, usuarioId);
        await AplicarLastWriteWinsAsync(_db.MovimientosBilletera, clientePayload.MovimientosBilletera, usuarioId);
        await AplicarLastWriteWinsAsync(_db.MetasAhorro, clientePayload.MetasAhorro, usuarioId);

        // Productividad
        await AplicarLastWriteWinsAsync(_db.TareasTemporales, clientePayload.TareasTemporales, usuarioId);
        await AplicarLastWriteWinsAsync(_db.PasosTarea, clientePayload.PasosTarea, usuarioId);
        await AplicarLastWriteWinsAsync(_db.RutinasFijas, clientePayload.RutinasFijas, usuarioId);
        await AplicarLastWriteWinsAsync(_db.RegistrosRutinaDiaria, clientePayload.RegistrosRutinaDiaria, usuarioId);

        // Salud y hábitos
        await AplicarLastWriteWinsAsync(_db.PerfilesSalud, clientePayload.PerfilesSalud, usuarioId);
        await AplicarLastWriteWinsAsync(_db.RegistrosPeso, clientePayload.RegistrosPeso, usuarioId);
        await AplicarLastWriteWinsAsync(_db.RegistrosHabitoTiempo, clientePayload.RegistrosHabitoTiempo, usuarioId);
        await AplicarLastWriteWinsAsync(_db.LibrosLectura, clientePayload.LibrosLectura, usuarioId);

        await _db.SaveChangesAsync();

        // Devolvemos el estado consolidado del usuario en la nube
        var respuesta = new SyncPayloadDto
        {
            UltimaSincronizacionUtc = DateTime.UtcNow,
            Billeteras = await _db.Billeteras.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            MovimientosBilletera = await _db.MovimientosBilletera.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            MetasAhorro = await _db.MetasAhorro.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            TareasTemporales = await _db.TareasTemporales.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            PasosTarea = await _db.PasosTarea.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            RutinasFijas = await _db.RutinasFijas.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            RegistrosRutinaDiaria = await _db.RegistrosRutinaDiaria.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            PerfilesSalud = await _db.PerfilesSalud.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            RegistrosPeso = await _db.RegistrosPeso.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            RegistrosHabitoTiempo = await _db.RegistrosHabitoTiempo.Where(x => x.UsuarioId == usuarioId).ToListAsync(),
            LibrosLectura = await _db.LibrosLectura.Where(x => x.UsuarioId == usuarioId).ToListAsync()
        };

        return Ok(respuesta);
    }

    private static async Task AplicarLastWriteWinsAsync<T>(
        DbSet<T> dbSet,
        IEnumerable<T> itemsCliente,
        Guid usuarioId) where T : EntidadSincronizable
    {
        var listaCliente = itemsCliente.ToList();
        if (listaCliente.Count == 0) return;

        var ids = listaCliente.Select(x => x.Id).ToList();
        var existentesNube = await dbSet
            .Where(x => x.UsuarioId == usuarioId && ids.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id);

        foreach (var itemCliente in listaCliente)
        {
            itemCliente.UsuarioId = usuarioId;
            DateTime fechaCliente = itemCliente.UltimaModificacionUtc.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(itemCliente.UltimaModificacionUtc, DateTimeKind.Utc)
                : itemCliente.UltimaModificacionUtc.ToUniversalTime();
            itemCliente.UltimaModificacionUtc = fechaCliente;

            if (!existentesNube.TryGetValue(itemCliente.Id, out var existenteNube))
            {
                dbSet.Add(itemCliente);
            }
            else
            {
                DateTime fechaNube = existenteNube.UltimaModificacionUtc.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(existenteNube.UltimaModificacionUtc, DateTimeKind.Utc)
                    : existenteNube.UltimaModificacionUtc.ToUniversalTime();

                // Last Write Wins: solo gana el cliente si su modificación es estrictamente más reciente
                if (fechaCliente > fechaNube)
                {
                    dbSet.Entry(existenteNube).CurrentValues.SetValues(itemCliente);
                    existenteNube.UsuarioId = usuarioId;
                    existenteNube.UltimaModificacionUtc = fechaCliente;
                }
            }
        }
    }

    private Guid ObtenerUsuarioId()
    {
        string? sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(sub, out Guid usuarioId))
            throw new UnauthorizedAccessException("Token JWT sin identificador de usuario válido.");

        return usuarioId;
    }
}