using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Application.Comun.Eventos;
using SIGPPU.Application.Configuracion;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad;
using SIGPPU.Application.Tramite;

namespace SIGPPU.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<SIGPPU.Application.Identidad.Cuentas.CadenaCuentas>();
        services.AddScoped<IniciarSesionCasoUso>();
        services.AddScoped<SolicitarRecuperacionCasoUso>();
        services.AddScoped<ConfirmarRecuperacionCasoUso>();
        services.AddScoped<IniciarAutorregistroEstudianteCasoUso>();
        services.AddScoped<HabilitacionEstudiantesCasosUso>();
        services.AddScoped<CompletarAutorregistroEstudianteCasoUso>();
        services.AddScoped<VerificarCodigoCasoUso>();
        services.AddScoped<ConfirmarAccesoCasoUso>();
        services.AddScoped<DesbloquearCuentaCasoUso>();
        services.AddScoped<SIGPPU.Application.Identidad.Contratos.IConsultaUsuarios, SIGPPU.Application.Identidad.ConsultaUsuariosServicio>();

        services.AddScoped<RegistrarComisionCasoUso>();
        services.AddScoped<ConfigurarGuiaCasoUso>();
        services.AddScoped<ConfigurarParametrosCasoUso>();
        services.AddScoped<IConsultaConfiguracion, ConsultaConfiguracionServicio>();

        services.AddScoped<ConsultarRequisitosCasoUso>();
        services.AddScoped<RegistrarExpedienteCasoUso>();
        services.AddScoped<ConsultarExpedientesCasoUso>();
        services.AddScoped<AdjuntarDocumentoCasoUso>();
        services.AddScoped<RetirarDocumentoCasoUso>();
        services.AddScoped<AdjuntarVersionInformeCasoUso>();
        services.AddScoped<EnviarExpedienteCasoUso>();
        services.AddScoped<RecibirExpedienteCasoUso>();
        services.AddScoped<DevolverPorIncompletoCasoUso>();
        services.AddScoped<DerivarExpedienteCasoUso>();
        services.AddScoped<AceptarExpedienteCasoUso>();
        services.AddScoped<AsignarExpedienteCasoUso>();
        services.AddScoped<ReasignarDocenteCasoUso>();
        services.AddScoped<ConsultarCargaDocenteCasoUso>();
        services.AddScoped<ProponerAsignacionCasoUso>();
        services.AddScoped<EmitirInformeEvaluacionCasoUso>();
        services.AddScoped<VerificarInformeEvaluacionCasoUso>();
        services.AddScoped<NotificarRecojoConstanciaCasoUso>();
        services.AddScoped<SolicitarCodigoFirmaCasoUso>();
        services.AddScoped<SIGPPU.Application.Identidad.Contratos.IFirmaConCodigo, SIGPPU.Application.Identidad.FirmaConCodigoServicio>();
        services.AddScoped<RegistrarDevolucionCasoUso>();
        services.AddScoped<PresentarVersionCorregidaCasoUso>();
        services.AddScoped<ConsultarHistorialCasoUso>();
        services.AddScoped<ConsultarReportesCasoUso>();
        services.AddScoped<PanelMonitoreoCasoUso>();
        services.AddScoped<ConsultarPrerrevisionCasoUso>();
        services.AddScoped<PrerrevisarInformeCasoUso>();
        services.AddScoped<DescargarInformeAnotadoCasoUso>();
        services.AddScoped<SugerirEvaluacionPuntoCasoUso>();
        services.AddScoped<SIGPPU.Application.Prerrevision.OrientacionRequisitosCasoUso>();
        services.AddScoped<ConsultarEvaluacionesCasoUso>();
        services.AddScoped<BorradorEvaluacionCasosUso>();
        services.AddScoped<InformeConObservacionesCasoUso>();
        services.AddScoped<VerArchivoExpedienteCasoUso>();
        services.AddScoped<ClasificarInformeCasoUso>();
        services.AddScoped<CorregirClasificacionCasoUso>();
        services.AddScoped<CrearAreaYClasificarInformeCasoUso>();
        services.AddScoped<SugerirDocentesCasoUso>();
        services.AddScoped<ConsultarDocentesComisionCasoUso>();
        services.AddScoped<DefinirAreasDocenteCasoUso>();
        services.AddScoped<ListarCatalogoAreasCasoUso>();
        services.AddScoped<CrearAreaEspecializacionCasoUso>();
        services.AddScoped<EditarAreaEspecializacionCasoUso>();
        services.AddScoped<CambiarEstadoAreaEspecializacionCasoUso>();
        services.AddScoped<IGestionAreasEspecializacion, GestionAreasEspecializacionServicio>();
        services.AddScoped<SIGPPU.Application.Notificaciones.Contratos.IBandejaSalida, SIGPPU.Application.Notificaciones.BandejaSalidaServicio>();
        services.AddScoped<SIGPPU.Application.Notificaciones.EnviarMensajesPendientesCasoUso>();

        RegistrarObservadores(services);

        return services;
    }

    // Observer: cada clase de este ensamblado que implementa IObservadorAntesDeConfirmar<T> o
    // IObservadorDespuesDeConfirmar<T> queda suscrita a T. Un observador nuevo solo necesita existir.
    private static void RegistrarObservadores(IServiceCollection services)
    {
        Type[] interfacesObservador = [typeof(IObservadorAntesDeConfirmar<>), typeof(IObservadorDespuesDeConfirmar<>)];
        var observadores = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(tipo => tipo is { IsClass: true, IsAbstract: false });

        foreach (var observador in observadores)
        {
            foreach (var interfaz in observador.GetInterfaces()
                         .Where(i => i.IsGenericType && interfacesObservador.Contains(i.GetGenericTypeDefinition())))
            {
                services.AddScoped(interfaz, observador);
            }
        }
    }
}
