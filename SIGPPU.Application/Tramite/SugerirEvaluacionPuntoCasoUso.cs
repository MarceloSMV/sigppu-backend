using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record SugerenciaPuntoDto(string Resultado, string? Justificacion, bool SeccionEncontrada);

// Innovacion (cambio #21): la IA propone Correcto/Observado y el comentario para un punto de
// la guia. Es solo una propuesta que rellena el formulario: el docente la acepta, edita o descarta (regla de oro 7, RN-09).
// A la IA solo va el texto de esa seccion, sin caratula ni datos personales (RN-16).
public class SugerirEvaluacionPuntoCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IServicioPrerrevision prerrevision,
    IAsistenteIA asistenteIA,
    IUsuarioActual usuarioActual)
{
    private const int MaximoCaracteres = 6000;

    public async Task<SugerenciaPuntoDto> EjecutarAsync(ExpedienteId expedienteId, Guid puntoEstructuraId, CancellationToken cancelacion = default)
    {
        var expediente = await expedientes.BuscarPorIdAsync(expedienteId, cancelacion);
        if (expediente is null || expediente.DocenteAsignadoId != usuarioActual.Id)
        {
            throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
        }

        var informe = expediente.InformeParaEvaluacion();
        var puntos = await configuracion.ObtenerPuntosEstructuraVigentesAsync(cancelacion);
        var punto = puntos.FirstOrDefault(p => p.Id.Valor == puntoEstructuraId)
            ?? throw new ExcepcionRecursoNoEncontrado("El punto de la guia no existe.");

        var limites = puntos
            .Where(p => p.Id != punto.Id && !p.Codigo.StartsWith(punto.Codigo + ".", StringComparison.Ordinal))
            .SelectMany(Encabezados)
            .ToList();

        var seccion = await prerrevision.ExtraerSeccionAsync(informe.ClaveArchivo, Encabezados(punto), limites, MaximoCaracteres, cancelacion);

        if (string.IsNullOrWhiteSpace(seccion))
        {
            return new SugerenciaPuntoDto(
                "Observado", $"No se encontro en el informe la seccion \"{punto.Titulo}\".", SeccionEncontrada: false);
        }

        try
        {
            var sugerencia = await asistenteIA.SugerirEvaluacionPuntoAsync($"{punto.Codigo} - {punto.Titulo}", seccion, cancelacion);
            return new SugerenciaPuntoDto(sugerencia.Resultado, sugerencia.Justificacion, SeccionEncontrada: true);
        }
        catch (Exception excepcion) when (excepcion is not OperationCanceledException || !cancelacion.IsCancellationRequested)
        {
            throw new ExcepcionServicioNoDisponible("La sugerencia de IA no esta disponible; evalua este punto manualmente.", excepcion);
        }
    }

    private static IReadOnlyList<string> Encabezados(PuntoEstructuraDto punto) => EncabezadosPunto.De(punto);
}
