using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Application.Prerrevision;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Infrastructure.Comun;
using SIGPPU.Infrastructure.Comun.Almacenamiento;
using SIGPPU.Infrastructure.Comun.Notificaciones;
using SIGPPU.Infrastructure.Comun.Persistencia;
using SIGPPU.Infrastructure.Comun.Seguridad;
using SIGPPU.Infrastructure.Configuracion.Persistencia;
using SIGPPU.Infrastructure.Identidad.Persistencia;
using SIGPPU.Infrastructure.Prerrevision;
using SIGPPU.Infrastructure.Prerrevision.Persistencia;
using SIGPPU.Infrastructure.Tramite.Persistencia;

namespace SIGPPU.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SigppuDbContext>(opciones =>
            opciones.UseNpgsql(configuration.GetConnectionString("Sigppu")));

        services.Configure<JwtOpciones>(configuration.GetSection(JwtOpciones.Seccion));
        services.Configure<GeminiOpciones>(configuration.GetSection(GeminiOpciones.Seccion));
        services.Configure<R2Opciones>(configuration.GetSection(R2Opciones.Seccion));
        services.Configure<SmtpOpciones>(configuration.GetSection(SmtpOpciones.Seccion));

        services.AddSingleton<IRelojSistema, RelojSistema>();
        services.AddSingleton<IHashContrasenas, HashContrasenasPbkdf2>();
        services.AddSingleton<IGeneradorTokenAcceso, GeneradorTokenJwt>();

        AgregarAlmacenamiento(services, configuration);
        AgregarNotificaciones(services, configuration);
        AgregarInteligenciaArtificial(services, configuration);

        services.AddScoped<IEstudianteRepositorio, EstudianteRepositorio>();
        services.AddScoped<IDocenteRepositorio, DocenteRepositorio>();
        services.AddScoped<ISecretariaRepositorio, SecretariaRepositorio>();
        services.AddScoped<ITokenRecuperacionRepositorio, TokenRecuperacionRepositorio>();
        services.AddScoped<ITokenConfirmacionAccesoRepositorio, TokenConfirmacionAccesoRepositorio>();
        services.AddScoped<ITokenDesbloqueoCuentaRepositorio, TokenDesbloqueoCuentaRepositorio>();
        services.AddSingleton<IRepositorioEstudiantesUniversidad, SIGPPU.Infrastructure.Identidad.EstudiantesUniversidadProxyLocal>();
        services.AddScoped<IExpedienteRepositorio, ExpedienteRepositorio>();
        services.AddScoped<IRegistroTrazabilidadRepositorio, RegistroTrazabilidadRepositorio>();

        services.AddScoped<IComisionRepositorio, ComisionRepositorio>();
        services.AddScoped<IGuiaRepositorio, GuiaRepositorio>();
        services.AddScoped<IBancoObservacionesRepositorio, BancoObservacionesRepositorio>();
        services.AddScoped<IParametrosTramiteRepositorio, ParametrosTramiteRepositorio>();

        services.AddScoped<IPrerrevisionRepositorio, PrerrevisionRepositorio>();
        services.AddSingleton<IEvaluadorReglasDeterministas, EvaluadorReglasDeterministaOpenXml>();
        services.AddSingleton<IExtractorTextoAnonimo, ExtractorTextoAnonimoOpenXml>();
        services.AddScoped<IServicioPrerrevision, PrerrevisionServicio>();

        services.AddHostedService<SIGPPU.Infrastructure.Tramite.AlertaPlazosVencidosTarea>();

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
        var proveedor = configuration["Correo:Proveedor"] ?? "Archivo";
        if (proveedor == "Smtp")
        {
            services.AddSingleton<IServicioNotificaciones>(
                proveedor => new SmtpNotificador(proveedor.GetRequiredService<IOptions<SmtpOpciones>>().Value));
        }
        else
        {
            services.AddSingleton<IServicioNotificaciones>(
                _ => new CorreoArchivoNotificador(configuration["Correo:CarpetaArchivo"] ?? "storage/correos"));
        }
    }

    private static void AgregarInteligenciaArtificial(IServiceCollection services, IConfiguration configuration)
    {
        var proveedor = configuration["IA:Proveedor"] ?? "Simulada";
        if (proveedor == "Gemini")
        {
            services.AddHttpClient<IServicioIA, GeminiAdaptador>((proveedorServicios, http) =>
            {
                var opciones = proveedorServicios.GetRequiredService<IOptions<GeminiOpciones>>().Value;
                http.BaseAddress = new Uri(
                    $"https://generativelanguage.googleapis.com/v1beta/models/{opciones.Modelo}:generateContent?key={opciones.ApiKey}");
                http.Timeout = TimeSpan.FromSeconds(30);
            }).AddStandardResilienceHandler(resiliencia =>
            {
                resiliencia.Retry.MaxRetryAttempts = 1;
                resiliencia.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(30);
            });
        }
        else
        {
            services.AddSingleton<IServicioIA, IASimulada>();
        }
    }
}
