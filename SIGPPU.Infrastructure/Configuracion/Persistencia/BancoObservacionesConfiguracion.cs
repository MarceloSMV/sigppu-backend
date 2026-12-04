using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class BancoObservacionesConfiguracion : IEntityTypeConfiguration<BancoObservaciones>
{
    public void Configure(EntityTypeBuilder<BancoObservaciones> builder)
    {
        builder.ToTable("bancos_observaciones", "configuracion");

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasConversion(id => id.Valor, valor => new BancoObservacionesId(valor))
            .ValueGeneratedNever();

        builder.Property(b => b.Vigente).HasColumnName("vigente");

        builder.OwnsMany(b => b.Items, items =>
        {
            items.ToTable("items_observacion", "configuracion");
            items.WithOwner().HasForeignKey("banco_observaciones_id");

            items.Property(i => i.Id)
                .HasConversion(id => id.Valor, valor => new ItemObservacionId(valor))
                .ValueGeneratedNever();
            items.HasKey(i => i.Id);

            items.Property(i => i.Descripcion).HasColumnName("descripcion").HasMaxLength(300).IsRequired();
            items.Property(i => i.Activo).HasColumnName("activo");
        });
    }
}
