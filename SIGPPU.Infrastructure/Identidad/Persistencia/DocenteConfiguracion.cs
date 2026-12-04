using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class DocenteConfiguracion : IEntityTypeConfiguration<Docente>
{
    public void Configure(EntityTypeBuilder<Docente> builder)
    {
        builder.ToTable("docentes", "identidad");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .ValueGeneratedNever();

        builder.Property(d => d.CodigoDocente).HasColumnName("codigo_docente").HasMaxLength(50).IsRequired();
        builder.HasIndex(d => d.CodigoDocente).IsUnique();

        builder.Property(d => d.Correo)
            .HasConversion(correo => correo.Valor, valor => new Correo(valor))
            .HasColumnName("correo")
            .HasMaxLength(200)
            .IsRequired();
        builder.HasIndex(d => d.Correo).IsUnique();

        builder.Property(d => d.HashContrasena).HasColumnName("hash_contrasena").IsRequired();
        builder.Property(d => d.Nombres).HasColumnName("nombres").HasMaxLength(200).IsRequired();
        builder.Property(d => d.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(200).IsRequired();
        builder.Property(d => d.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(200);
        builder.Property(d => d.Activo).HasColumnName("activo");

        builder.Ignore(d => d.NombreCompleto);
    }
}
