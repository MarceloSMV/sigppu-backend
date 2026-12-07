using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Application.Notificaciones.Puertos;
using SIGPPU.Domain.Notificaciones;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Notificaciones.Persistencia;

public class MensajeSalidaConfiguracion : IEntityTypeConfiguration<MensajeSalida>
{
    public void Configure(EntityTypeBuilder<MensajeSalida> builder)
    {
        builder.ToTable("mensajes_salida", "notificaciones");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
            .HasConversion(id => id.Valor, valor => new MensajeSalidaId(valor))
            .ValueGeneratedNever();
        builder.Property(m => m.Destinatario).HasColumnName("destinatario").HasMaxLength(254).IsRequired();
        builder.Property(m => m.Asunto).HasColumnName("asunto").HasMaxLength(200).IsRequired();
        builder.Property(m => m.Cuerpo).HasColumnName("cuerpo");
        builder.Property(m => m.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.Intentos).HasColumnName("intentos");
        builder.Property(m => m.FechaCreacion).HasColumnName("fecha_creacion");
        builder.Property(m => m.ProximoIntento).HasColumnName("proximo_intento");
        builder.Property(m => m.FechaEnvio).HasColumnName("fecha_envio");
        builder.Property(m => m.UltimoError).HasColumnName("ultimo_error").HasMaxLength(100);

        // La tarea de envio busca pendientes cuyo proximo intento ya llego.
        builder.HasIndex(m => new { m.Estado, m.ProximoIntento });
    }
}

public class MensajeSalidaRepositorio(SigppuDbContext contexto) : IMensajeSalidaRepositorio
{
    public void Agregar(MensajeSalida mensaje) => contexto.MensajesSalida.Add(mensaje);

    public async Task<IReadOnlyList<MensajeSalida>> ListarListosParaEnviarAsync(
        DateTime ahoraUtc, int maximo, CancellationToken cancelacion = default) =>
        await contexto.MensajesSalida
            .Where(m => m.Estado == EstadoMensajeSalida.Pendiente && m.ProximoIntento <= ahoraUtc)
            .OrderBy(m => m.FechaCreacion)
            .Take(maximo)
            .ToListAsync(cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => contexto.SaveChangesAsync(cancelacion);
}
