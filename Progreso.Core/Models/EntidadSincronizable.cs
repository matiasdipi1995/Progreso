using SQLite;

namespace Progreso.Core.Models;

public abstract class EntidadSincronizable
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid UsuarioId { get; set; }

    public DateTime UltimaModificacionUtc { get; set; } = DateTime.UtcNow;
    public bool Eliminado { get; set; } = false;
    public bool PendienteSincronizacion { get; set; } = true;
}