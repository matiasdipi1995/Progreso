namespace Progreso.Core.Models;

public enum TipoMovimiento { Ingreso, Egreso }

public class Billetera : EntidadSincronizable
{
    public string Nombre { get; set; } = string.Empty; // Ej: Mercado Pago, Brubank
    public decimal TnaPorcentaje { get; set; } // Ej: 37.5m (37.5% anual)
}

public class MovimientoBilletera : EntidadSincronizable
{
    public Guid BilleteraId { get; set; }
    public TipoMovimiento Tipo { get; set; }
    public decimal Monto { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaMovimientoUtc { get; set; } = DateTime.UtcNow;

    // Opcional: si este movimiento fue un aporte a una meta específica
    public Guid? MetaAhorroId { get; set; }
}

public class MetaAhorro : EntidadSincronizable
{
    public string Nombre { get; set; } = string.Empty;
    public decimal MontoObjetivo { get; set; }
    public Guid BilleteraAsociadaId { get; set; }
    public decimal AporteSemanalComprometido { get; set; }
    public DayOfWeek DiaRecordatorio { get; set; } = DayOfWeek.Friday;
    public DateTime? UltimoCumplimientoSemanalUtc { get; set; }
}