using Microsoft.EntityFrameworkCore;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Application.Comun.Eventos;
using SIGPPU.Infrastructure.Tramite.Persistencia;

namespace SIGPPU.Infrastructure.Comun.Persistencia;

// Unidad de trabajo. Al guardar recoge los eventos de dominio de los agregados y los despacha a sus observadores:
// antes de confirmar (misma transaccion, p. ej. trazabilidad) y despues de confirmar (p. ej. correos).
public class SigppuDbContext(DbContextOptions<SigppuDbContext> opciones, IDespachadorEventosDominio despachador) : DbContext(opciones)
{
    public DbSet<Practicante> Practicantes => Set<Practicante>();

    public DbSet<Docente> Docentes => Set<Docente>();

    public DbSet<Secretaria> Secretarias => Set<Secretaria>();

    public DbSet<TokenRecuperacion> TokensRecuperacion => Set<TokenRecuperacion>();

    public DbSet<TokenConfirmacionAcceso> TokensConfirmacionAcceso => Set<TokenConfirmacionAcceso>();

    public DbSet<TokenDesbloqueoCuenta> TokensDesbloqueoCuenta => Set<TokenDesbloqueoCuenta>();

    public DbSet<Expediente> Expedientes => Set<Expediente>();

    public DbSet<RegistroTrazabilidad> RegistrosTrazabilidad => Set<RegistroTrazabilidad>();

    public DbSet<BorradorEvaluacion> BorradoresEvaluacion => Set<BorradorEvaluacion>();
    public DbSet<CodigoFirma> CodigosFirma => Set<CodigoFirma>();

    public DbSet<SIGPPU.Domain.Notificaciones.MensajeSalida> MensajesSalida => Set<SIGPPU.Domain.Notificaciones.MensajeSalida>();

    public DbSet<Comision> Comisiones => Set<Comision>();

    public DbSet<AreaEspecializacion> AreasEspecializacion => Set<AreaEspecializacion>();

    public DbSet<PerfilDocente> PerfilesDocente => Set<PerfilDocente>();

    public DbSet<SIGPPU.Domain.Prerrevision.ClasificacionInforme> ClasificacionesInforme => Set<SIGPPU.Domain.Prerrevision.ClasificacionInforme>();

    public DbSet<GuiaInforme> GuiasInforme => Set<GuiaInforme>();


    public DbSet<ParametrosTramite> ParametrosTramite => Set<ParametrosTramite>();

    public DbSet<SIGPPU.Domain.Prerrevision.Prerrevision> Prerrevisiones => Set<SIGPPU.Domain.Prerrevision.Prerrevision>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<EventoDominio>();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SigppuDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var eventos = RecogerEventosDominio();
        if (eventos.Count == 0)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        await despachador.DespacharAntesDeConfirmarAsync(eventos, cancellationToken);
        AsignarSecuenciaTrazabilidad();
        var cambios = await base.SaveChangesAsync(cancellationToken);
        await despachador.DespacharDespuesDeConfirmarAsync(eventos, cancellationToken);
        return cambios;
    }

    private List<EventoDominio> RecogerEventosDominio()
    {
        var agregados = ChangeTracker.Entries<IPublicaEventosDominio>()
            .Select(entrada => entrada.Entity)
            .Where(agregado => agregado.EventosDominio.Count > 0)
            .ToList();

        var eventos = agregados.SelectMany(agregado => agregado.EventosDominio).ToList();
        agregados.ForEach(agregado => agregado.LimpiarEventos());
        return eventos;
    }

    // Orden de los registros de trazabilidad nuevos en este guardado, en el orden en que ocurrieron los eventos.
    private void AsignarSecuenciaTrazabilidad()
    {
        var secuencia = 0;
        foreach (var entrada in ChangeTracker.Entries<RegistroTrazabilidad>().Where(e => e.State == EntityState.Added))
        {
            entrada.Property<int>(RegistroTrazabilidadConfiguracion.Secuencia).CurrentValue = ++secuencia;
        }
    }
}
