using Microsoft.EntityFrameworkCore;

namespace SIGPPU.Infrastructure.Identidad.Universidad;

public sealed class EstudianteUniversidadFila
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public int CicloActual { get; set; }
    public int CreditosAprobados { get; set; }
    public bool Matriculado { get; set; }
    public string? CorreoInstitucional { get; set; }
}

public class UniversidadDbContext(DbContextOptions<UniversidadDbContext> opciones) : DbContext(opciones)
{
    public const string Esquema = "universidad";
    public const string Tabla = "estudiantes";

    public DbSet<EstudianteUniversidadFila> Estudiantes => Set<EstudianteUniversidadFila>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EstudianteUniversidadFila>(e =>
        {
            e.ToTable(Tabla, Esquema);
            e.HasKey(x => x.Codigo);
            e.Property(x => x.Codigo).HasColumnName("codigo");
            e.Property(x => x.Nombres).HasColumnName("nombres");
            e.Property(x => x.ApellidoPaterno).HasColumnName("apellido_paterno");
            e.Property(x => x.ApellidoMaterno).HasColumnName("apellido_materno");
            e.Property(x => x.Carrera).HasColumnName("carrera");
            e.Property(x => x.CicloActual).HasColumnName("ciclo_actual");
            e.Property(x => x.CreditosAprobados).HasColumnName("creditos_aprobados");
            e.Property(x => x.Matriculado).HasColumnName("matriculado");
            e.Property(x => x.CorreoInstitucional).HasColumnName("correo_institucional");
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess) =>
        throw new InvalidOperationException("La base de datos de la universidad es de solo lectura para SIGPPU.");

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("La base de datos de la universidad es de solo lectura para SIGPPU.");
}
