using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Infrastructure.Tramite.Persistencia;

public class RegistroTrazabilidadConfiguracion : IEntityTypeConfiguration<RegistroTrazabilidad>
{
    public const string Secuencia = "Secuencia";

    public void Configure(EntityTypeBuilder<RegistroTrazabilidad> builder)
    {
        builder.ToTable("registros_trazabilidad", "tramite");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .HasConversion(id => id.Valor, valor => new RegistroTrazabilidadId(valor))
            .ValueGeneratedNever();

        builder.Property(r => r.ExpedienteId)
            .HasConversion(id => id.Valor, valor => new ExpedienteId(valor))
            .HasColumnName("expediente_id");

        builder.Property(r => r.UsuarioId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("usuario_id");

        builder.Property(r => r.Accion).HasColumnName("accion").HasMaxLength(100).IsRequired();
        builder.Property(r => r.EstadoAnterior).HasColumnName("estado_anterior").HasMaxLength(30);
        builder.Property(r => r.EstadoNuevo).HasColumnName("estado_nuevo").HasMaxLength(30).IsRequired();
        builder.Property(r => r.FechaHora).HasColumnName("fecha_hora");
        builder.Property(r => r.Detalle).HasColumnName("detalle");

        // Orden del evento dentro de un mismo guardado: desempata transiciones con el mismo instante (p. ej. Aceptar =
        // Recibido + Derivado). No es identidad: EF ordena los INSERT por clave, no por orden de los eventos.
        // Es un detalle de persistencia, por eso es una propiedad oculta y no forma parte del dominio.
        builder.Property<int>(Secuencia).HasColumnName("secuencia").HasDefaultValue(0);
    }
}
