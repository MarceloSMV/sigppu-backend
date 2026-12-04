using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class ComisionConfiguracion : IEntityTypeConfiguration<Comision>
{
    public void Configure(EntityTypeBuilder<Comision> builder)
    {
        builder.ToTable("comisiones", "configuracion");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasConversion(id => id.Valor, valor => new ComisionId(valor))
            .ValueGeneratedNever();

        builder.Property(c => c.Periodo).HasColumnName("periodo").HasMaxLength(20).IsRequired();
        builder.Property(c => c.Vigente).HasColumnName("vigente");

        builder.OwnsMany(c => c.Integrantes, integrantes =>
        {
            integrantes.ToTable("integrantes_comision", "configuracion");
            integrantes.WithOwner().HasForeignKey("comision_id");
            integrantes.Property<Guid>("id").ValueGeneratedOnAdd();
            integrantes.HasKey("id");

            integrantes.Property(i => i.UsuarioId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("usuario_id");
            integrantes.Property(i => i.EsPresidente).HasColumnName("es_presidente");
        });
    }
}
