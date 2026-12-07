using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class PracticanteConfiguracion : IEntityTypeConfiguration<Practicante>
{
    public void Configure(EntityTypeBuilder<Practicante> builder)
    {
        // Cuenta del estudiante en SIGPPU; se vincula 1:1 por codigo con universidad.estudiantes (sin FK: es otra base, cambio #37).
        builder.ToTable("practicantes", "identidad");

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

        builder.Property(e => e.HashContrasena).HasColumnName("hash_contrasena");
        builder.Property(e => e.CicloAlRegistrarse).HasColumnName("ciclo_al_registrarse");
        builder.Property(e => e.CreditosAlRegistrarse).HasColumnName("creditos_al_registrarse");
        builder.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
        builder.Property(e => e.EstadoCuenta).HasColumnName("estado_cuenta").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(e => e.Activo).HasColumnName("activo");
        builder.Property(e => e.FechaHabilitacion).HasColumnName("fecha_habilitacion");
        builder.Property(e => e.HabilitadoPorId)
            .HasConversion(id => id.HasValue ? id.Value.Valor : (Guid?)null, valor => valor.HasValue ? new UsuarioId(valor.Value) : null)
            .HasColumnName("habilitado_por_id");
        builder.Ignore(e => e.EstaRegistrado);

        builder.OwnsMany(e => e.CodigosVerificacion, codigos =>
        {
            codigos.ToTable("codigos_verificacion", "identidad");
            codigos.WithOwner().HasForeignKey("practicante_id");

            codigos.Property(c => c.Id)
                .HasConversion(id => id.Valor, valor => new CodigoVerificacionId(valor))
                .ValueGeneratedNever();
            codigos.HasKey(c => c.Id);

            codigos.Property(c => c.CodigoHash).HasColumnName("codigo_hash").IsRequired();
            codigos.Property(c => c.Expira).HasColumnName("expira");
            codigos.Property(c => c.IntentosFallidos).HasColumnName("intentos_fallidos");
            codigos.Property(c => c.Generacion).HasColumnName("generacion");
            codigos.Property(c => c.Vigente).HasColumnName("vigente");
            codigos.Property(c => c.VerificadoEn).HasColumnName("verificado_en");
        });
    }
}
