using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Prerrevision.Persistencia;

public class ClasificacionInformeConfiguracion : IEntityTypeConfiguration<ClasificacionInforme>
{
    public void Configure(EntityTypeBuilder<ClasificacionInforme> builder)
    {
        builder.ToTable("clasificaciones_informe", "prerrevision");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasConversion(id => id.Valor, valor => new ClasificacionInformeId(valor))
            .ValueGeneratedNever();
        builder.Property(c => c.VersionInformeId)
            .HasConversion(id => id.Valor, valor => new VersionInformeId(valor))
            .HasColumnName("version_informe_id");
        builder.HasIndex(c => c.VersionInformeId).IsUnique();
        builder.Property(c => c.AreaPrincipal).HasColumnName("area_principal").HasMaxLength(30).IsRequired();
        builder.Property(c => c.AreaSecundaria).HasColumnName("area_secundaria").HasMaxLength(30);
        builder.Property(c => c.Justificacion).HasColumnName("justificacion").HasMaxLength(600);
        builder.Property(c => c.Origen).HasColumnName("origen").HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.AreaPrincipalIA).HasColumnName("area_principal_ia").HasMaxLength(30).IsRequired();
        builder.Property(c => c.AreaSecundariaIA).HasColumnName("area_secundaria_ia").HasMaxLength(30);
        builder.Property(c => c.Fecha).HasColumnName("fecha");
        builder.Property(c => c.AreaSugeridaNombre).HasColumnName("area_sugerida_nombre").HasMaxLength(80);
        builder.Property(c => c.AreaSugeridaDescripcion).HasColumnName("area_sugerida_descripcion").HasMaxLength(300);
    }
}

public class ClasificacionInformeRepositorio(SigppuDbContext contexto) : IClasificacionInformeRepositorio
{
    public Task<ClasificacionInforme?> BuscarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default) =>
        contexto.ClasificacionesInforme.FirstOrDefaultAsync(c => c.VersionInformeId == versionId, cancelacion);

    public async Task EliminarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default)
    {
        var existentes = await contexto.ClasificacionesInforme.Where(c => c.VersionInformeId == versionId).ToListAsync(cancelacion);
        contexto.ClasificacionesInforme.RemoveRange(existentes);
    }

    public async Task AgregarAsync(ClasificacionInforme clasificacion, CancellationToken cancelacion = default) =>
        await contexto.ClasificacionesInforme.AddAsync(clasificacion, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => contexto.SaveChangesAsync(cancelacion);
}
