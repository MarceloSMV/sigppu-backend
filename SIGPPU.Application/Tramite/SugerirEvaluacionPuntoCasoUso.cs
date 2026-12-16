using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record SugerenciaPuntoDto(string Resultado, string? Justificacion, bool SeccionEncontrada);

public class SugerirEvaluacionPuntoCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IServicioPrerrevision prerrevision,
    IAsistenteIA asistenteIA,
    IUsuarioActual usuarioActual)
{
    private const int MaximoCaracteres = 6000;
    private const int MaximoCaracteresDocumento = 12000;

    public async Task<SugerenciaPuntoDto> EjecutarAsync(ExpedienteId expedienteId, Guid puntoEstructuraId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerDelDocenteEvaluadorAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var informe = expediente.InformeParaEvaluacion();
        var puntos = await configuracion.ObtenerPuntosEstructuraVigentesAsync(cancelacion);
        var punto = puntos.FirstOrDefault(p => p.Id.Valor == puntoEstructuraId)
            ?? throw new ExcepcionRecursoNoEncontrado("El punto de la guia no existe.");

        string texto;
        string puntoGuia;
        switch (punto.RevisionIA)
        {
            case RevisionIAPunto.Caratula:
                throw new ExcepcionDominio(
                    "La carátula tiene datos personales y no se envía a la IA (RN-16): evalúa este punto directamente.");

            case RevisionIAPunto.DocumentoCompleto:
                texto = await prerrevision.ExtraerTextoCompletoAsync(informe.ClaveArchivo, MaximoCaracteresDocumento, cancelacion);
                puntoGuia = $"{punto.Titulo}: aspectos generales del informe completo (redaccion, ortografia, coherencia " +
                    "entre secciones y presentacion)";
                break;

            default:
                var limites = puntos
                    .Where(p => p.Id != punto.Id && !p.Codigo.StartsWith(punto.Codigo + ".", StringComparison.Ordinal))
                    .SelectMany(Encabezados)
                    .ToList();
                texto = await prerrevision.ExtraerSeccionAsync(informe.ClaveArchivo, Encabezados(punto), limites, MaximoCaracteres, cancelacion);
                puntoGuia = $"{punto.Codigo} - {punto.Titulo}";
                break;
        }

        if (string.IsNullOrWhiteSpace(texto) && punto.RevisionIA == RevisionIAPunto.DocumentoCompleto)
        {
            throw new ExcepcionDominio(
                "No se encontró dónde termina la carátula (el informe no tiene títulos de nivel 1): por RN-16 no se envía a la IA. Evalúa este punto directamente.");
        }

        if (string.IsNullOrWhiteSpace(texto))
        {
            return new SugerenciaPuntoDto(
                "Observado", $"No se encontro en el informe la seccion \"{punto.Titulo}\".", SeccionEncontrada: false);
        }

        try
        {
            var sugerencia = await asistenteIA.SugerirEvaluacionPuntoAsync(puntoGuia, texto, cancelacion);
            return new SugerenciaPuntoDto(sugerencia.Resultado, sugerencia.Justificacion, SeccionEncontrada: true);
        }
        catch (Exception excepcion) when (excepcion is not OperationCanceledException || !cancelacion.IsCancellationRequested)
        {
            throw new ExcepcionServicioNoDisponible("La sugerencia de IA no esta disponible; evalua este punto manualmente.", excepcion);
        }
    }

    private static IReadOnlyList<string> Encabezados(PuntoEstructuraDto punto) => EncabezadosPunto.De(punto);
}
