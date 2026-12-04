using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Infrastructure.Prerrevision.Persistencia;

public class PrerrevisionConfiguracion : IEntityTypeConfiguration<Domain.Prerrevision.Prerrevision>
{
    public void Configure(EntityTypeBuilder<Domain.Prerrevision.Prerrevision> builder)
    {
        builder.ToTable("prerrevisiones", "prerrevision");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(id => id.Valor, valor => new PrerrevisionId(valor))
            .ValueGeneratedNever();

        builder.Property(p => p.VersionInformeId)
            .HasConversion(id => id.Valor, valor => new VersionInformeId(valor))
            .HasColumnName("version_informe_id");

        builder.Property(p => p.Modalidad).HasColumnName("modalidad").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.MotivoManual).HasColumnName("motivo_manual");
        builder.Property(p => p.FechaInicio).HasColumnName("fecha_inicio");
        builder.Property(p => p.DuracionMs).HasColumnName("duracion_ms");

        builder.OwnsMany(p => p.Incumplimientos, incumplimientos =>
        {
            incumplimientos.ToTable("incumplimientos", "prerrevision");
            incumplimientos.WithOwner().HasForeignKey("prerrevision_id");

            incumplimientos.Property(i => i.Id)
                .HasConversion(id => id.Valor, valor => new IncumplimientoId(valor))
                .ValueGeneratedNever();
            incumplimientos.HasKey(i => i.Id);

            incumplimientos.Property(i => i.ReglaId)
                .HasConversion(id => id.HasValue ? id.Value.Valor : (Guid?)null, valor => valor.HasValue ? new ReglaPrerrevisionId(valor.Value) : null)
                .HasColumnName("regla_id");
            incumplimientos.Property(i => i.Origen).HasColumnName("origen").HasConversion<string>().HasMaxLength(10).IsRequired();
            incumplimientos.Property(i => i.Ubicacion).HasColumnName("ubicacion").HasMaxLength(200).IsRequired();
            incumplimientos.Property(i => i.Descripcion).HasColumnName("descripcion").IsRequired();
            incumplimientos.Property(i => i.Severidad).HasColumnName("severidad").HasConversion<string>().HasMaxLength(20).IsRequired();
        });
    }
}
