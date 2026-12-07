using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Tramite.Persistencia;

public class BorradorEvaluacionConfiguracion : IEntityTypeConfiguration<BorradorEvaluacion>
{
    public void Configure(EntityTypeBuilder<BorradorEvaluacion> builder)
    {
        builder.ToTable("borradores_evaluacion", "tramite");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasConversion(id => id.Valor, valor => new BorradorEvaluacionId(valor)).ValueGeneratedNever();
        builder.Property(b => b.ExpedienteId)
            .HasConversion(id => id.Valor, valor => new ExpedienteId(valor))
            .HasColumnName("expediente_id");
        builder.Property(b => b.DocenteId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("docente_id");
        builder.Property(b => b.FechaActualizacion).HasColumnName("fecha_actualizacion");
        builder.HasIndex(b => new { b.ExpedienteId, b.DocenteId }).IsUnique();
        builder.Ignore(b => b.EventosDominio);

        builder.OwnsMany(b => b.Puntos, puntos =>
        {
            puntos.ToTable("puntos_borrador_evaluacion", "tramite");
            puntos.WithOwner().HasForeignKey("borrador_evaluacion_id");
            puntos.Property(p => p.Id).HasConversion(id => id.Valor, valor => new PuntoBorradorId(valor)).ValueGeneratedNever();
            puntos.HasKey(p => p.Id);
            puntos.Property(p => p.PuntoEstructuraId)
                .HasConversion(id => id.Valor, valor => new PuntoEstructuraId(valor))
                .HasColumnName("punto_estructura_id");
            puntos.Property(p => p.Resultado).HasColumnName("resultado").HasConversion<string>().HasMaxLength(20);
            puntos.Property(p => p.Justificacion).HasColumnName("justificacion");
            puntos.Property(p => p.AsistidoPorIA).HasColumnName("asistido_por_ia");
        });
    }
}

public class BorradorEvaluacionRepositorio(SigppuDbContext contexto) : IBorradorEvaluacionRepositorio
{
    public Task<BorradorEvaluacion?> BuscarAsync(ExpedienteId expedienteId, UsuarioId docenteId, CancellationToken cancelacion = default) =>
        contexto.BorradoresEvaluacion.FirstOrDefaultAsync(b => b.ExpedienteId == expedienteId && b.DocenteId == docenteId, cancelacion);

    public void Agregar(BorradorEvaluacion borrador) => contexto.BorradoresEvaluacion.Add(borrador);

    public void Eliminar(BorradorEvaluacion borrador) => contexto.BorradoresEvaluacion.Remove(borrador);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => contexto.SaveChangesAsync(cancelacion);
}
