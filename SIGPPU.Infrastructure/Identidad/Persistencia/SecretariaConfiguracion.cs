using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class SecretariaConfiguracion : IEntityTypeConfiguration<Secretaria>
{
    public void Configure(EntityTypeBuilder<Secretaria> builder)
    {
        builder.ToTable("secretarias", "identidad");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .ValueGeneratedNever();

        builder.Property(s => s.CodigoSecretaria).HasColumnName("codigo_secretaria").HasMaxLength(50).IsRequired();
        builder.HasIndex(s => s.CodigoSecretaria).IsUnique();

        builder.Property(s => s.Correo)
            .HasConversion(correo => correo.Valor, valor => new Correo(valor))
            .HasColumnName("correo")
            .HasMaxLength(200)
            .IsRequired();
        builder.HasIndex(s => s.Correo).IsUnique();

        builder.Property(s => s.HashContrasena).HasColumnName("hash_contrasena").IsRequired();
        builder.Property(s => s.Nombres).HasColumnName("nombres").HasMaxLength(200).IsRequired();
        builder.Property(s => s.Activo).HasColumnName("activo");
    }
}
