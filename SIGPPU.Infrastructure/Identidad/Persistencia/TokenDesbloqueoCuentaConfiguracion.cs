using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class TokenDesbloqueoCuentaConfiguracion : IEntityTypeConfiguration<TokenDesbloqueoCuenta>
{
    public void Configure(EntityTypeBuilder<TokenDesbloqueoCuenta> builder)
    {
        builder.ToTable("tokens_desbloqueo_cuenta", "identidad");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .HasConversion(id => id.Valor, valor => new TokenDesbloqueoCuentaId(valor))
            .ValueGeneratedNever();

        builder.Property(t => t.EstudianteId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("estudiante_id");

        builder.Property(t => t.TokenHash).HasColumnName("token_hash").IsRequired();
        builder.Property(t => t.Usado).HasColumnName("usado");
    }
}
