using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class EstudianteConfiguracion : IEntityTypeConfiguration<Estudiante>
{
    public void Configure(EntityTypeBuilder<Estudiante> builder)
    {
        builder.ToTable("estudiantes", "identidad");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .ValueGeneratedNever();

        builder.Property(e => e.CodigoEstudiante).HasColumnName("codigo_estudiante").HasMaxLength(20).IsRequired();
        builder.HasIndex(e => e.CodigoEstudiante).IsUnique();

        builder.Property(e => e.Correo)
            .HasConversion(correo => correo.Valor, valor => new Correo(valor))
            .HasColumnName("correo")
            .HasMaxLength(200)
            .IsRequired();
        builder.HasIndex(e => e.Correo).IsUnique();

        builder.Property(e => e.HashContrasena).HasColumnName("hash_contrasena");
        builder.Property(e => e.Nombres).HasColumnName("nombres").HasMaxLength(200).IsRequired();
        builder.Property(e => e.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(200).IsRequired();
        builder.Property(e => e.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(200);
        builder.Property(e => e.Carrera).HasColumnName("carrera").HasMaxLength(200).IsRequired();
        builder.Property(e => e.CicloActual).HasColumnName("ciclo_actual");
        builder.Property(e => e.CreditosAprobados).HasColumnName("creditos_aprobados");
        builder.Property(e => e.EstadoCuenta).HasColumnName("estado_cuenta").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(e => e.Activo).HasColumnName("activo");

        builder.OwnsMany(e => e.CodigosVerificacion, codigos =>
        {
            codigos.ToTable("codigos_verificacion", "identidad");
            codigos.WithOwner().HasForeignKey("estudiante_id");

            codigos.Property(c => c.Id)
                .HasConversion(id => id.Valor, valor => new CodigoVerificacionId(valor))
                .ValueGeneratedNever();
            codigos.HasKey(c => c.Id);

            codigos.Property(c => c.CodigoHash).HasColumnName("codigo_hash").IsRequired();
            codigos.Property(c => c.Expira).HasColumnName("expira");
            codigos.Property(c => c.IntentosFallidos).HasColumnName("intentos_fallidos");
            codigos.Property(c => c.Generacion).HasColumnName("generacion");
            codigos.Property(c => c.Vigente).HasColumnName("vigente");
        });

        builder.Ignore(e => e.NombreCompleto);
    }
}
