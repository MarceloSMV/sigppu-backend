using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SIGPPU.Api.Middleware;
using SIGPPU.Api.Seguridad;
using SIGPPU.Application;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Infrastructure;
using SIGPPU.Infrastructure.Comun.Persistencia;
using SIGPPU.Infrastructure.Comun.Seguridad;
using SIGPPU.SimuladorUniversidad;

const string PoliticaAngular = "AngularDev";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        opciones.JsonSerializerOptions.Converters.Add(new SIGPPU.Api.Comun.IdentificadorJsonConverterFactory());
    });
builder.Services.AddProblemDetails(opciones =>
{
    opciones.CustomizeProblemDetails = contexto =>
    {
        if (contexto.HttpContext.Items.TryGetValue(CorrelacionMiddleware.ClaveContexto, out var id))
        {
            contexto.ProblemDetails.Extensions["correlationId"] = id;
        }
    };
});
builder.Services.AddExceptionHandler<ManejadorExcepciones>();
builder.Services.AddOpenApi();

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy(PoliticaAngular, politica =>
    {
        var origenes = builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? [];
        politica.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod();
    });
});

var jwtOpciones = builder.Configuration.GetSection(JwtOpciones.Seccion).Get<JwtOpciones>() ?? new JwtOpciones();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOpciones.Emisor,
            ValidateAudience = true,
            ValidAudience = jwtOpciones.Audiencia,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOpciones.Clave)),
            ValidateLifetime = true,
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActualHttp>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<CorrelacionMiddleware>();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var ambito = app.Services.CreateScope();
    var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();
    await contexto.Database.MigrateAsync();

    // /agregarestudiantes: herramienta (no parte del proyecto), pagina de libre acceso que simula la base de la universidad. Solo en desarrollo.
    app.MapSimuladorUniversidad(
        builder.Configuration.GetConnectionString("Universidad") ?? builder.Configuration.GetConnectionString("Sigppu")!);
}

// En desarrollo la API corre solo en HTTP (dotnet run --urls http://localhost:5181); redirigir a HTTPS no aplica.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors(PoliticaAngular);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
