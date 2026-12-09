namespace Progreso.Core.Models;

public class TareaTemporal : EntidadSincronizable
{
    public string Titulo { get; set; } = string.Empty;
    public bool Completada { get; set; }
}

public class PasoTarea : EntidadSincronizable
{
    public Guid TareaTemporalId { get; set; }
    public int Orden { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaProgramadaUtc { get; set; }
    public bool Completado { get; set; }
}

public class RutinaFija : EntidadSincronizable
{
    public string Titulo { get; set; } = string.Empty;
    // Guardamos los días como texto separado por comas ej: "1,2,3,4,5" (Lunes a Viernes)
    // Es mucho más simple de mapear tanto en SQLite como en PostgreSQL
    public string DiasSemanaCsv { get; set; } = string.Empty;
}

public class RegistroRutinaDiaria : EntidadSincronizable
{
    public Guid RutinaFijaId { get; set; }
    public DateTime FechaCumplimientoUtc { get; set; } // Solo la parte Date (00:00:00)
}