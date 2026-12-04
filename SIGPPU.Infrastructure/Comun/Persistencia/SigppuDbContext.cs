using Microsoft.EntityFrameworkCore;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Domain.Tramite.Eventos;

namespace SIGPPU.Infrastructure.Comun.Persistencia;

public class SigppuDbContext(DbContextOptions<SigppuDbContext> opciones) : DbContext(opciones)
{
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();

    public DbSet<Docente> Docentes => Set<Docente>();

    public DbSet<Secretaria> Secretarias => Set<Secretaria>();

    public DbSet<TokenRecuperacion> TokensRecuperacion => Set<TokenRecuperacion>();

    public DbSet<TokenConfirmacionAcceso> TokensConfirmacionAcceso => Set<TokenConfirmacionAcceso>();

    public DbSet<TokenDesbloqueoCuenta> TokensDesbloqueoCuenta => Set<TokenDesbloqueoCuenta>();

    public DbSet<Expediente> Expedientes => Set<Expediente>();

    public DbSet<RegistroTrazabilidad> RegistrosTrazabilidad => Set<RegistroTrazabilidad>();

    public DbSet<Comision> Comisiones => Set<Comision>();

    public DbSet<GuiaInforme> GuiasInforme => Set<GuiaInforme>();

    public DbSet<BancoObservaciones> BancosObservaciones => Set<BancoObservaciones>();

    public DbSet<ParametrosTramite> ParametrosTramite => Set<ParametrosTramite>();

    public DbSet<SIGPPU.Domain.Prerrevision.Prerrevision> Prerrevisiones => Set<SIGPPU.Domain.Prerrevision.Prerrevision>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<EventoDominio>();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SigppuDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        DespacharEventosDominio();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void DespacharEventosDominio()
    {
        var expedientesConEventos = ChangeTracker.Entries<Expediente>()
            .Select(entrada => entrada.Entity)
            .Where(expediente => expediente.EventosDominio.Count > 0)
            .ToList();

        foreach (var expediente in expedientesConEventos)
        {
            foreach (var evento in expediente.EventosDominio)
            {
                RegistrosTrazabilidad.Add(TraducirATrazabilidad(evento));
            }

            expediente.LimpiarEventos();
        }
    }

    private static RegistroTrazabilidad TraducirATrazabilidad(EventoDominio evento) => evento switch
    {
        ExpedienteRegistradoEvento e => RegistroTrazabilidad.Crear(
            e.ExpedienteId, e.EstudianteId, "Registro", null, nameof(EstadoExpediente.Borrador), e.FechaUtc, null),
        CambioEstadoExpedienteEvento e => RegistroTrazabilidad.Crear(
            e.ExpedienteId, e.UsuarioId, "CambioEstado", e.EstadoAnterior.ToString(), e.EstadoNuevo.ToString(), e.FechaUtc, e.Motivo),
        _ => throw new ArgumentOutOfRangeException(nameof(evento), evento, "Evento de dominio sin traduccion a trazabilidad."),
    };
}
