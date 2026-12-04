using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Middleware;

public class ManejadorExcepciones(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (codigo, titulo) = exception switch
        {
            ExcepcionCredencialesInvalidas => (StatusCodes.Status401Unauthorized, "No autenticado"),
            ExcepcionAccesoNoAutorizado => (StatusCodes.Status403Forbidden, "Sin autorizacion"),
            ExcepcionRecursoNoEncontrado => (StatusCodes.Status404NotFound, "No encontrado"),
            TransicionNoPermitidaExcepcion => (StatusCodes.Status409Conflict, "Transicion no permitida"),
            ExcepcionDominio => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio incumplida"),
            _ => (StatusCodes.Status500InternalServerError, "Error interno"),
        };

        httpContext.Response.StatusCode = codigo;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = codigo,
                Title = titulo,
                Detail = exception.Message,
            },
        });
    }
}
