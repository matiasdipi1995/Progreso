namespace Progreso.Core.Models;

public class SyncPayloadDto
{
    public DateTime? UltimaSincronizacionUtc { get; set; }

    // Finanzas
    public List<Billetera> Billeteras { get; set; } = new();
    public List<MovimientoBilletera> MovimientosBilletera { get; set; } = new();
    public List<MetaAhorro> MetasAhorro { get; set; } = new();

    // Productividad
    public List<TareaTemporal> TareasTemporales { get; set; } = new();
    public List<PasoTarea> PasosTarea { get; set; } = new();
    public List<RutinaFija> RutinasFijas { get; set; } = new();
    public List<RegistroRutinaDiaria> RegistrosRutinaDiaria { get; set; } = new();

    // Salud y hábitos
    public List<PerfilSalud> PerfilesSalud { get; set; } = new();
    public List<RegistroPeso> RegistrosPeso { get; set; } = new();
    public List<RegistroHabitoTiempo> RegistrosHabitoTiempo { get; set; } = new();
    public List<LibroLectura> LibrosLectura { get; set; } = new();
}