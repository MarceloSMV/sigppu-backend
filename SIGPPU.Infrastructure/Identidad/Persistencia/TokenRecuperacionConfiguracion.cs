using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class TokenRecuperacionConfiguracion : IEntityTypeConfiguration<TokenRecuperacion>
{
    public void Configure(EntityTypeBuilder<TokenRecuperacion> builder)
    {
        builder.ToTable("tokens_recuperacion", "identidad");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .HasConversion(id => id.Valor, valor => new TokenRecuperacionId(valor))
            .ValueGeneratedNever();

        builder.Property(t => t.UsuarioId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("usuario_id");

        builder.Property(t => t.TokenHash).HasColumnName("token_hash").IsRequired();
        builder.Property(t => t.Expira).HasColumnName("expira");
        builder.Property(t => t.Usado).HasColumnName("usado");
    }
}
