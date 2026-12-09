namespace Progreso.Core.Models;

public class PerfilSalud : EntidadSincronizable
{
    public double AlturaCm { get; set; }
    public double PesoInicialKg { get; set; } // Necesario para la barra de progreso invertida
    public double PesoObjetivoKg { get; set; }
}

public class RegistroPeso : EntidadSincronizable
{
    public double PesoKg { get; set; }
    public DateTime FechaRegistroUtc { get; set; } = DateTime.UtcNow;
}

public class RegistroHabitoTiempo : EntidadSincronizable
{
    public string NombreHabito { get; set; } = "Meditación";
    public int Minutos { get; set; }
    public string Notas { get; set; } = string.Empty;
    public DateTime FechaRegistroUtc { get; set; } = DateTime.UtcNow;
}

public class LibroLectura : EntidadSincronizable
{
    public string Titulo { get; set; } = string.Empty;
    public int TotalPaginas { get; set; }
    public int PaginasLeidas { get; set; }
}