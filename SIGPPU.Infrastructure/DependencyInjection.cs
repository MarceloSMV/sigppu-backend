using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SIGPPU.Application.Comun.Eventos;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Application.Prerrevision;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Infrastructure.Comun;
using SIGPPU.Infrastructure.Comun.Almacenamiento;
using SIGPPU.Infrastructure.Comun.Eventos;
using SIGPPU.Infrastructure.Comun.Notificaciones;
using SIGPPU.Infrastructure.Comun.Persistencia;
using SIGPPU.Infrastructure.Comun.Seguridad;
using SIGPPU.Infrastructure.Configuracion.Persistencia;
using SIGPPU.Infrastructure.Identidad.Persistencia;
using SIGPPU.Infrastructure.Identidad.Universidad;
using SIGPPU.Infrastructure.Prerrevision;
using SIGPPU.Infrastructure.Prerrevision.IA;
using SIGPPU.Infrastructure.Prerrevision.Persistencia;
using SIGPPU.Infrastructure.Prerrevision.Reglas;
using SIGPPU.Infrastructure.Tramite;
using SIGPPU.Infrastructure.Tramite.Persistencia;

namespace SIGPPU.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDespachadorEventosDominio, DespachadorEventosDominio>();
        services.AddDbContext<SigppuDbContext>(opciones =>
            opciones.UseNpgsql(configuration.GetConnectionString("Sigppu")));

        services.Configure<JwtOpciones>(configuration.GetSection(JwtOpciones.Seccion));
        services.Configure<IAOpciones>(configuration.GetSection(IAOpciones.Seccion));
        services.Configure<OllamaOpciones>(configuration.GetSection(OllamaOpciones.Seccion));
        services.Configure<R2Opciones>(configuration.GetSection(R2Opciones.Seccion));
        services.Configure<SmtpOpciones>(configuration.GetSection(SmtpOpciones.Seccion));

        services.AddSingleton<IRelojSistema, RelojSistema>();
        services.AddSingleton<IHashContrasenas, HashContrasenasPbkdf2>();
        services.AddSingleton<IGeneradorTokenAcceso, GeneradorTokenJwt>();

        AgregarAlmacenamiento(services, configuration);
        AgregarNotificaciones(services, configuration);
        AgregarInteligenciaArtificial(services, configuration);

        services.AddScoped<IPracticanteRepositorio, PracticanteRepositorio>();
        services.AddScoped<IDocenteRepositorio, DocenteRepositorio>();
        services.AddScoped<ISecretariaRepositorio, SecretariaRepositorio>();
        services.AddScoped<ITokenRecuperacionRepositorio, TokenRecuperacionRepositorio>();
        services.AddScoped<ITokenConfirmacionAccesoRepositorio, TokenConfirmacionAccesoRepositorio>();
        services.AddScoped<ITokenDesbloqueoCuentaRepositorio, TokenDesbloqueoCuentaRepositorio>();
        // Base de datos de la universidad (padron de estudiantes, solo lectura). Mientras no haya acceso al sistema real,
        // ConnectionStrings:Universidad puede faltar y se usa la misma base, donde el simulador crea universidad.estudiantes.
        services.AddDbContext<UniversidadDbContext>(opciones =>
            opciones.UseNpgsql(configuration.GetConnectionString("Universidad") ?? configuration.GetConnectionString("Sigppu"))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
        services.AddScoped<IRepositorioEstudiantesUniversidad, EstudiantesUniversidadRepositorio>();
        services.AddScoped<IExpedienteRepositorio, ExpedienteRepositorio>();
        services.AddScoped<IBorradorEvaluacionRepositorio, BorradorEvaluacionRepositorio>();
        services.AddScoped<ICodigoFirmaRepositorio, CodigoFirmaRepositorio>();
        services.AddScoped<IRegistroTrazabilidadRepositorio, RegistroTrazabilidadRepositorio>();
        services.AddScoped<SIGPPU.Application.Notificaciones.Puertos.IMensajeSalidaRepositorio, SIGPPU.Infrastructure.Notificaciones.Persistencia.MensajeSalidaRepositorio>();

        services.AddScoped<IComisionRepositorio, ComisionRepositorio>();
        services.AddScoped<IGuiaRepositorio, GuiaRepositorio>();
        services.AddScoped<IParametrosTramiteRepositorio, ParametrosTramiteRepositorio>();
        services.AddScoped<IAreaEspecializacionRepositorio, AreaEspecializacionRepositorio>();
        services.AddScoped<IPerfilDocenteRepositorio, PerfilDocenteRepositorio>();

        services.AddScoped<IPrerrevisionRepositorio, PrerrevisionRepositorio>();
        services.AddScoped<IClasificacionInformeRepositorio, ClasificacionInformeRepositorio>();
        // Strategy: cada clase que implemente IEstrategiaRegla se registra sola; una regla nueva no toca este archivo.
        foreach (var estrategia in typeof(IEstrategiaRegla).Assembly.GetTypes()
                     .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IEstrategiaRegla).IsAssignableFrom(t)))
        {
            services.AddSingleton(typeof(IEstrategiaRegla), estrategia);
        }

        services.AddSingleton<IEvaluadorReglasDeterministas, EvaluadorReglasDeterministaOpenXml>();
        services.AddSingleton<IAnotadorInforme, AnotadorInformeOpenXml>();
        services.AddSingleton<IAnotadorObservaciones, AnotadorObservacionesOpenXml>();
        services.AddSingleton<IExtractorTextoAnonimo, ExtractorTextoAnonimoOpenXml>();
        services.AddScoped<IServicioPrerrevision, PrerrevisionServicio>();
        services.AddScoped<IServicioClasificacionInforme, ClasificacionInformeServicio>();

        services.AddHostedService<SIGPPU.Infrastructure.Tramite.AlertaPlazosVencidosTarea>();
        services.AddHostedService<SIGPPU.Infrastructure.Notificaciones.EnvioBandejaSalidaTarea>();

        return services;
    }

    private static void AgregarAlmacenamiento(IServiceCollection services, IConfiguration configuration)
    {
        var proveedor = configuration["Almacenamiento:Proveedor"] ?? "Local";
        if (proveedor == "R2")
        {
            services.AddSingleton<IAmazonS3>(proveedor =>
            {
                var opciones = proveedor.GetRequiredService<IOptions<R2Opciones>>().Value;
                var configuracionS3 = new AmazonS3Config
                {
                    ServiceURL = string.IsNullOrWhiteSpace(opciones.Endpoint)
                        ? $"https://{opciones.AccountId}.r2.cloudflarestorage.com"
                        : opciones.Endpoint,
                    ForcePathStyle = true,
                    AuthenticationRegion = "auto",
                    RequestChecksumCalculation = Amazon.Runtime.RequestChecksumCalculation.WHEN_REQUIRED,
                };

                return new AmazonS3Client(opciones.AccessKeyId, opciones.SecretAccessKey, configuracionS3);
            });

            services.AddSingleton<IAlmacenArchivos>(proveedor =>
            {
                var opciones = proveedor.GetRequiredService<IOptions<R2Opciones>>().Value;
                return new R2AlmacenArchivos(proveedor.GetRequiredService<IAmazonS3>(), opciones.Bucket);
            });
        }
        else
        {
            services.AddSingleton<IAlmacenArchivos>(
                _ => new AlmacenLocal(configuration["Almacenamiento:CarpetaLocal"] ?? "storage/archivos"));
        }
    }

    private static void AgregarNotificaciones(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SmtpOpciones>(configuration.GetSection(SmtpOpciones.Seccion));
        services.AddSingleton<IServicioNotificaciones>(sp => new SmtpNotificador(
            sp.GetRequiredService<IOptions<SmtpOpciones>>(),
            sp.GetRequiredService<ILogger<SmtpNotificador>>()));
    }

    private static void AgregarInteligenciaArtificial(IServiceCollection services, IConfiguration configuration)
    {
        // Adapters disponibles, registrados por nombre. El proxy elige cual usar segun IA:Proveedor.
        // Para sumar otro proveedor: crear su Adapter (IProveedorIA) y registrarlo aqui con su nombre.
        services.AddHttpClient(OllamaProveedor.NombreClienteHttp, (proveedorServicios, http) =>
        {
            var opciones = proveedorServicios.GetRequiredService<IOptions<OllamaOpciones>>().Value;
            http.BaseAddress = new Uri(opciones.UrlBase.TrimEnd('/') + "/");
            http.Timeout = Timeout.InfiniteTimeSpan;
        });
        services.AddKeyedSingleton<IProveedorIA, OllamaProveedor>(OllamaProveedor.NombreProveedor);
        services.AddKeyedSingleton<IProveedorIA, ProveedorIASimulado>(ProveedorIASimulado.NombreProveedor);

        services.AddScoped<IProveedorIA, ProveedorIAProxy>();
        services.AddScoped<IAsistenteIA, AsistenteIAFachada>();
    }
}
