using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class ParametrosTramiteConfiguracion : IEntityTypeConfiguration<ParametrosTramite>
{
    public void Configure(EntityTypeBuilder<ParametrosTramite> builder)
    {
        builder.ToTable("parametros_tramite", "configuracion");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(id => id.Valor, valor => new ParametrosTramiteId(valor))
            .ValueGeneratedNever();

        builder.Property(p => p.DuracionMinimaMeses).HasColumnName("duracion_minima_meses");
        builder.Property(p => p.PlazoSubsanacionDiasHabiles).HasColumnName("plazo_subsanacion_dias_habiles");
        builder.Property(p => p.TamanoMaximoMb).HasColumnName("tamano_maximo_mb");
        builder.Property(p => p.CicloMinimo).HasColumnName("ciclo_minimo");
        builder.Property(p => p.CreditosMinimos).HasColumnName("creditos_minimos");
        builder.Property(p => p.HorasMinimas).HasColumnName("horas_minimas").HasDefaultValue(300);

        builder.Property(p => p.RequisitosObligatorios)
            .HasColumnName("requisitos_obligatorios")
            .HasConversion(
                lista => string.Join(',', lista),
                texto => string.IsNullOrWhiteSpace(texto)
                    ? new List<TipoDocumento>()
                    : texto.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Enum.Parse<TipoDocumento>).ToList(),
                new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyList<TipoDocumento>>(
                    (a, b) => a!.SequenceEqual(b!),
                    a => a.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
                    a => a.ToList()));
    }
}
