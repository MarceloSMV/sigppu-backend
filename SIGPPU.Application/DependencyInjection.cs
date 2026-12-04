using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Application.Configuracion;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad;
using SIGPPU.Application.Tramite;

namespace SIGPPU.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IniciarSesionCasoUso>();
        services.AddScoped<SolicitarRecuperacionCasoUso>();
        services.AddScoped<ConfirmarRecuperacionCasoUso>();
        services.AddScoped<AutorregistrarEstudianteCasoUso>();
        services.AddScoped<VerificarCodigoCasoUso>();
        services.AddScoped<ConfirmarAccesoCasoUso>();
        services.AddScoped<DesbloquearCuentaCasoUso>();
        services.AddScoped<SIGPPU.Application.Identidad.Contratos.IConsultaUsuarios, SIGPPU.Application.Identidad.ConsultaUsuariosServicio>();

        services.AddScoped<RegistrarComisionCasoUso>();
        services.AddScoped<ConfigurarGuiaCasoUso>();
        services.AddScoped<ConfigurarBancoObservacionesCasoUso>();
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
        services.AddScoped<AsignarExpedienteCasoUso>();
        services.AddScoped<ConsultarCargaDocenteCasoUso>();
        services.AddScoped<ProponerAsignacionCasoUso>();
        services.AddScoped<EmitirInformeEvaluacionCasoUso>();
        services.AddScoped<VerificarInformeEvaluacionCasoUso>();
        services.AddScoped<EmitirConstanciaCasoUso>();
        services.AddScoped<RegistrarDevolucionCasoUso>();
        services.AddScoped<PresentarVersionCorregidaCasoUso>();
        services.AddScoped<ConsultarHistorialCasoUso>();
        services.AddScoped<ConsultarReportesCasoUso>();
        services.AddScoped<ConsultarPrerrevisionCasoUso>();
        services.AddScoped<AlertarPlazosVencidosCasoUso>();

        return services;
    }
}
