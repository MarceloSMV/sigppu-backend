using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class TokenConfirmacionAccesoConfiguracion : IEntityTypeConfiguration<TokenConfirmacionAcceso>
{
    public void Configure(EntityTypeBuilder<TokenConfirmacionAcceso> builder)
    {
        builder.ToTable("tokens_confirmacion_acceso", "identidad");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .HasConversion(id => id.Valor, valor => new TokenConfirmacionAccesoId(valor))
            .ValueGeneratedNever();

        builder.Property(t => t.EstudianteId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("estudiante_id");

        builder.Property(t => t.TokenHash).HasColumnName("token_hash").IsRequired();
        builder.Property(t => t.Usado).HasColumnName("usado");
    }
}
