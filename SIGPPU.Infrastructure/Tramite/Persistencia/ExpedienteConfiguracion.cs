using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Infrastructure.Tramite.Persistencia;

public class ExpedienteConfiguracion : IEntityTypeConfiguration<Expediente>
{
    public void Configure(EntityTypeBuilder<Expediente> builder)
    {
        builder.ToTable("expedientes", "tramite");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasConversion(id => id.Valor, valor => new ExpedienteId(valor))
            .ValueGeneratedNever();

        builder.Property(e => e.EstudianteId)
            .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
            .HasColumnName("estudiante_id");


        builder.Property(e => e.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(e => e.EsReiterativo).HasColumnName("es_reiterativo");
        builder.Property(e => e.DevolucionPorNotificar).HasColumnName("devolucion_por_notificar");
        builder.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
        builder.Property(e => e.FechaPresentacion).HasColumnName("fecha_presentacion");

        // Memorandum de derivacion (cambio #59): columnas nulas en la tabla del expediente.
        builder.OwnsOne(e => e.Memorandum, archivo =>
        {
            archivo.Property(a => a.ClaveArchivo).HasColumnName("memorandum_clave").HasMaxLength(300);
            archivo.Property(a => a.NombreOriginal).HasColumnName("memorandum_nombre").HasMaxLength(255);
            archivo.Property(a => a.Huella)
                .HasConversion(h => h.ValorHex, valor => new HuellaArchivo(valor))
                .HasColumnName("memorandum_huella")
                .HasMaxLength(64);
            archivo.Property(a => a.TamanoBytes).HasColumnName("memorandum_tamano_bytes");
        });

        builder.OwnsMany(e => e.Documentos, documentos =>
        {
            documentos.ToTable("documentos_expediente", "tramite");
            documentos.WithOwner().HasForeignKey("expediente_id");

            documentos.Property(d => d.Id)
                .HasConversion(id => id.Valor, valor => new DocumentoExpedienteId(valor))
                .ValueGeneratedNever();
            documentos.HasKey(d => d.Id);

            documentos.Property(d => d.Tipo).HasColumnName("tipo").HasConversion<string>().HasMaxLength(30).IsRequired();
            documentos.Property(d => d.ClaveArchivo).HasColumnName("clave_archivo").HasMaxLength(500).IsRequired();
            documentos.Property(d => d.Huella)
                .HasConversion(h => h.ValorHex, valor => new HuellaArchivo(valor))
                .HasColumnName("huella")
                .HasMaxLength(64)
                .IsRequired();
            documentos.Property(d => d.NombreOriginal).HasColumnName("nombre_original").HasMaxLength(300).IsRequired();
            documentos.Property(d => d.TamanoBytes).HasColumnName("tamano_bytes");
            documentos.Property(d => d.FechaCarga).HasColumnName("fecha_carga");
        });

        builder.OwnsMany(e => e.Versiones, versiones =>
        {
            versiones.ToTable("versiones_informe", "tramite");
            versiones.WithOwner().HasForeignKey("expediente_id");

            versiones.Property(v => v.Id)
                .HasConversion(id => id.Valor, valor => new VersionInformeId(valor))
                .ValueGeneratedNever();
            versiones.HasKey(v => v.Id);

            versiones.Property(v => v.Numero).HasColumnName("numero");
            versiones.Property(v => v.ClaveArchivo).HasColumnName("clave_archivo").HasMaxLength(500).IsRequired();
            versiones.Property(v => v.Huella)
                .HasConversion(h => h.ValorHex, valor => new HuellaArchivo(valor))
                .HasColumnName("huella")
                .HasMaxLength(64)
                .IsRequired();
            versiones.Property(v => v.TamanoBytes).HasColumnName("tamano_bytes");
            versiones.Property(v => v.FechaPresentacion).HasColumnName("fecha_presentacion");
        });

        builder.OwnsMany(e => e.Asignaciones, asignaciones =>
        {
            asignaciones.ToTable("asignaciones", "tramite");
            asignaciones.WithOwner().HasForeignKey("expediente_id");

            asignaciones.Property(a => a.Id)
                .HasConversion(id => id.Valor, valor => new AsignacionId(valor))
                .ValueGeneratedNever();
            asignaciones.HasKey(a => a.Id);

            asignaciones.Property(a => a.DocenteId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("docente_id");
            asignaciones.Property(a => a.AsignadoPorId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("asignado_por_id");
            asignaciones.Property(a => a.Fecha).HasColumnName("fecha");
            asignaciones.Property(a => a.Activa).HasColumnName("activa");
            asignaciones.Property(a => a.FuePropuesta).HasColumnName("fue_propuesta");
            asignaciones.Property(a => a.Motivo).HasColumnName("motivo");
        });

        builder.OwnsMany(e => e.InformesEvaluacion, informes =>
        {
            informes.ToTable("informes_evaluacion", "tramite");
            informes.WithOwner().HasForeignKey("expediente_id");

            informes.Property(i => i.Id)
                .HasConversion(id => id.Valor, valor => new InformeEvaluacionId(valor))
                .ValueGeneratedNever();
            informes.HasKey(i => i.Id);

            informes.Property(i => i.DocenteId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("docente_id");
            informes.Property(i => i.Resultado).HasColumnName("resultado").HasConversion<string>().HasMaxLength(20);
            informes.Property(i => i.FechaEmision).HasColumnName("fecha_emision");
            informes.Property(i => i.EstadoVerificacion).HasColumnName("estado_verificacion").HasConversion<string>().HasMaxLength(20);
            informes.Property(i => i.MotivoDevolucion).HasColumnName("motivo_devolucion");
            informes.Property(i => i.FechaVerificacion).HasColumnName("fecha_verificacion");

            // Informe de aprobacion del docente (cambio #45): columnas nulas en la misma tabla.
            informes.OwnsOne(i => i.InformeDocente, archivo =>
            {
                archivo.Property(a => a.ClaveArchivo).HasColumnName("informe_docente_clave").HasMaxLength(300);
                archivo.Property(a => a.NombreOriginal).HasColumnName("informe_docente_nombre").HasMaxLength(255);
                archivo.Property(a => a.Huella)
                    .HasConversion(h => h.ValorHex, valor => new HuellaArchivo(valor))
                    .HasColumnName("informe_docente_huella")
                    .HasMaxLength(64);
                archivo.Property(a => a.TamanoBytes).HasColumnName("informe_docente_tamano_bytes");
                archivo.Ignore(a => a.EsPdf);
            });

            informes.OwnsMany(i => i.Resultados, resultados =>
            {
                resultados.ToTable("resultados_punto", "tramite");
                resultados.WithOwner().HasForeignKey("informe_evaluacion_id");

                resultados.Property(r => r.Id)
                    .HasConversion(id => id.Valor, valor => new ResultadoPuntoId(valor))
                    .ValueGeneratedNever();
                resultados.HasKey(r => r.Id);

                resultados.Property(r => r.PuntoEstructuraId)
                    .HasConversion(id => id.Valor, valor => new PuntoEstructuraId(valor))
                    .HasColumnName("punto_estructura_id");
                resultados.Property(r => r.Resultado).HasColumnName("resultado").HasConversion<string>().HasMaxLength(20);
                resultados.Property(r => r.Justificacion).HasColumnName("justificacion");
                resultados.Property(r => r.AsistidoPorIA).HasColumnName("asistido_por_ia").HasDefaultValue(false);
            });
        });

        builder.OwnsMany(e => e.Devoluciones, devoluciones =>
        {
            devoluciones.ToTable("devoluciones", "tramite");
            devoluciones.WithOwner().HasForeignKey("expediente_id");

            devoluciones.Ignore(d => d.Id);
            devoluciones.Property<Guid>("id").ValueGeneratedOnAdd();
            devoluciones.HasKey("id");

            devoluciones.Property(d => d.FechaNotificacion).HasColumnName("fecha_notificacion");
            devoluciones.Property(d => d.NotificadaPorId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("notificada_por_id");
        });

        builder.OwnsOne(e => e.InformeAprobacion, aprobacion =>
        {
            aprobacion.ToTable("informes_aprobacion", "tramite");
            aprobacion.Ignore(a => a.Id);

            aprobacion.Property(a => a.PresidenteId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("presidente_id");
            aprobacion.Property(a => a.FechaFirmaPresidente).HasColumnName("fecha_firma_presidente");
            aprobacion.Property(a => a.DocenteEvaluadorId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("docente_evaluador_id");
            aprobacion.Property(a => a.FechaFirmaDocente).HasColumnName("fecha_firma_docente");
        });

        builder.OwnsOne(e => e.Constancia, constancia =>
        {
            constancia.ToTable("constancias", "tramite");
            constancia.Ignore(c => c.Id);

            constancia.Property(c => c.FechaAvisoRecojo).HasColumnName("fecha_aviso_recojo");
            constancia.Property(c => c.AvisadaPorId)
                .HasConversion(id => id.Valor, valor => new UsuarioId(valor))
                .HasColumnName("avisada_por_id");
        });

        builder.Ignore(e => e.DocenteAsignadoId);
        builder.Ignore(e => e.InformeEvaluacionVigente);
    }
}
