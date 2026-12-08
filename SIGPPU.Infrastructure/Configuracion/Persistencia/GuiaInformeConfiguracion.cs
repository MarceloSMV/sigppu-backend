using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class GuiaInformeConfiguracion : IEntityTypeConfiguration<GuiaInforme>
{
    public void Configure(EntityTypeBuilder<GuiaInforme> builder)
    {
        builder.ToTable("guias_informe", "configuracion");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id)
            .HasConversion(id => id.Valor, valor => new GuiaInformeId(valor))
            .ValueGeneratedNever();

        builder.Property(g => g.Version).HasColumnName("version").HasMaxLength(50).IsRequired();
        builder.Property(g => g.Vigente).HasColumnName("vigente");

        builder.OwnsMany(g => g.Puntos, puntos =>
        {
            puntos.ToTable("puntos_estructura", "configuracion");
            puntos.WithOwner().HasForeignKey("guia_informe_id");

            puntos.Property(p => p.Id)
                .HasConversion(id => id.Valor, valor => new PuntoEstructuraId(valor))
                .ValueGeneratedNever();
            puntos.HasKey(p => p.Id);

            puntos.Property(p => p.Codigo).HasColumnName("codigo").HasMaxLength(20).IsRequired();
            puntos.Property(p => p.Titulo).HasColumnName("titulo").HasMaxLength(300).IsRequired();
            puntos.Property(p => p.Orden).HasColumnName("orden");
            puntos.Property(p => p.Obligatorio).HasColumnName("obligatorio");
            // Cambio #56. Las filas anteriores quedan en Seccion (valor por defecto de la migracion).
            puntos.Property(p => p.RevisionIA).HasColumnName("revision_ia").HasConversion<string>().HasMaxLength(20).IsRequired();
        });

        builder.OwnsMany(g => g.Reglas, reglas =>
        {
            reglas.ToTable("reglas_prerrevision", "configuracion");
            reglas.WithOwner().HasForeignKey("guia_informe_id");

            reglas.Property(r => r.Id)
                .HasConversion(id => id.Valor, valor => new ReglaPrerrevisionId(valor))
                .ValueGeneratedNever();
            reglas.HasKey(r => r.Id);

            reglas.Property(r => r.Codigo).HasColumnName("codigo").HasMaxLength(20).IsRequired();
            reglas.Property(r => r.Tipo).HasColumnName("tipo").HasMaxLength(50).IsRequired();
            reglas.Property(r => r.ParametrosJson).HasColumnName("parametros_json");
            reglas.Property(r => r.Activa).HasColumnName("activa");
        });
    }
}
