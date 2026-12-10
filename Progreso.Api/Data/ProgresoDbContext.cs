using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Progreso.Core.Models;

namespace Progreso.Api.Data;

public class ProgresoDbContext : DbContext
{
    public ProgresoDbContext(DbContextOptions<ProgresoDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    // Finanzas
    public DbSet<Billetera> Billeteras => Set<Billetera>();
    public DbSet<MovimientoBilletera> MovimientosBilletera => Set<MovimientoBilletera>();
    public DbSet<MetaAhorro> MetasAhorro => Set<MetaAhorro>();

    // Productividad
    public DbSet<TareaTemporal> TareasTemporales => Set<TareaTemporal>();
    public DbSet<PasoTarea> PasosTarea => Set<PasoTarea>();
    public DbSet<RutinaFija> RutinasFijas => Set<RutinaFija>();
    public DbSet<RegistroRutinaDiaria> RegistrosRutinaDiaria => Set<RegistroRutinaDiaria>();

    // Salud y hábitos
    public DbSet<PerfilSalud> PerfilesSalud => Set<PerfilSalud>();
    public DbSet<RegistroPeso> RegistrosPeso => Set<RegistroPeso>();
    public DbSet<RegistroHabitoTiempo> RegistrosHabitoTiempo => Set<RegistroHabitoTiempo>();
    public DbSet<LibroLectura> LibrosLectura => Set<LibroLectura>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<UtcDateTimeConverter>();

        configurationBuilder.Properties<DateTime?>()
            .HaveConversion<NullableUtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
        });

        ConfigurarEntidadSincronizable<Billetera>(modelBuilder);
        ConfigurarEntidadSincronizable<MovimientoBilletera>(modelBuilder);
        ConfigurarEntidadSincronizable<MetaAhorro>(modelBuilder);
        ConfigurarEntidadSincronizable<TareaTemporal>(modelBuilder);
        ConfigurarEntidadSincronizable<PasoTarea>(modelBuilder);
        ConfigurarEntidadSincronizable<RutinaFija>(modelBuilder);
        ConfigurarEntidadSincronizable<RegistroRutinaDiaria>(modelBuilder);
        ConfigurarEntidadSincronizable<PerfilSalud>(modelBuilder);
        ConfigurarEntidadSincronizable<RegistroPeso>(modelBuilder);
        ConfigurarEntidadSincronizable<RegistroHabitoTiempo>(modelBuilder);
        ConfigurarEntidadSincronizable<LibroLectura>(modelBuilder);
    }

    private static void ConfigurarEntidadSincronizable<T>(ModelBuilder modelBuilder)
        where T : EntidadSincronizable
    {
        modelBuilder.Entity<T>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UsuarioId);

            // Ignoramos el flag local de SQLite en PostgreSQL para no ensuciar la tabla de la nube
            entity.Ignore(e => e.PendienteSincronizacion);
        });
    }

    private sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(
                v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
        {
        }
    }

    private sealed class NullableUtcDateTimeConverter : ValueConverter<DateTime?, DateTime?>
    {
        public NullableUtcDateTimeConverter()
            : base(
                v => v.HasValue
                    ? (v.Value.Kind == DateTimeKind.Utc ? v.Value : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc))
                    : null,
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null)
        {
        }
    }
}