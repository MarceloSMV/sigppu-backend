using System.Text;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Application.Prerrevision;

public record PreguntaFrecuenteDto(string Pregunta, string Respuesta);

public record OrientacionRequisitosDto(IReadOnlyList<PreguntaFrecuenteDto> PreguntasFrecuentes);

public record RespuestaOrientacionDto(string Respuesta);

// Cambio #58: asistente de requisitos en la pantalla de inicio de sesion, sin sesion. Las preguntas frecuentes se
// responden con los datos vigentes de la base (requisitos, duracion, ciclo y creditos, tamano maximo, formato y puntos
// de la guia), sin IA. La pregunta libre va a la IA con esa misma informacion como unica fuente. La pregunta no se
// guarda ni se registra en el log.
public class OrientacionRequisitosCasoUso(
    IConsultaConfiguracion configuracion,
    IEvaluadorReglasDeterministas reglas,
    IAsistenteIA asistenteIA)
{
    public const int MaximoCaracteresPregunta = 500;

    private static readonly IReadOnlyDictionary<TipoDocumento, string> NombresDocumento = new Dictionary<TipoDocumento, string>
    {
        [TipoDocumento.SolicitudSimple] = "Solicitud simple",
        [TipoDocumento.ConstanciaLegalizada] = "Fotocopia de la constancia de trabajo legalizada",
        [TipoDocumento.CopiaDni] = "Fotocopia del DNI",
        [TipoDocumento.VoucherPago] = "Voucher del pago del tributo 08967 (Banco de la Nación o caja de la UNTELS)",
    };

    public async Task<OrientacionRequisitosDto> ObtenerAsync(CancellationToken cancelacion = default) =>
        new(await PreguntasFrecuentesAsync(cancelacion));

    public async Task<RespuestaOrientacionDto> PreguntarAsync(string? pregunta, CancellationToken cancelacion = default)
    {
        pregunta = pregunta?.Trim();
        if (string.IsNullOrEmpty(pregunta))
        {
            throw new ExcepcionDominio("Escribe tu pregunta.");
        }

        if (pregunta.Length > MaximoCaracteresPregunta)
        {
            throw new ExcepcionDominio($"La pregunta puede tener hasta {MaximoCaracteresPregunta} caracteres.");
        }

        var informacion = new StringBuilder();
        foreach (var frecuente in await PreguntasFrecuentesAsync(cancelacion))
        {
            informacion.AppendLine($"- {frecuente.Pregunta} {frecuente.Respuesta}");
        }

        string? respuesta;
        try
        {
            respuesta = await asistenteIA.ResponderConsultaRequisitosAsync(informacion.ToString(), pregunta, cancelacion);
        }
        catch (Exception excepcion) when (excepcion is not OperationCanceledException || !cancelacion.IsCancellationRequested)
        {
            throw new ExcepcionServicioNoDisponible(
                "El asistente con IA no está disponible en este momento. Revisa las preguntas frecuentes o consulta en la Secretaría de la Escuela.",
                excepcion);
        }

        return new RespuestaOrientacionDto(string.IsNullOrWhiteSpace(respuesta)
            ? "No encontré una respuesta para tu pregunta. Revisa las preguntas frecuentes o consulta en la Secretaría de la Escuela."
            : respuesta);
    }

    private async Task<IReadOnlyList<PreguntaFrecuenteDto>> PreguntasFrecuentesAsync(CancellationToken cancelacion)
    {
        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion);
        var puntos = await configuracion.ObtenerPuntosEstructuraVigentesAsync(cancelacion);
        var formato = reglas.Describir((await configuracion.ObtenerReglasActivasAsync(cancelacion))
                .Where(r => r.Tipo != "SugerenciaIA").ToList())
            .Where(r => r.Evaluable)
            .Select(r => r.Descripcion)
            .ToList();

        var frecuentes = new List<PreguntaFrecuenteDto>();
        if (parametros is not null)
        {
            frecuentes.Add(new("¿Quién puede iniciar el trámite?",
                $"Los estudiantes de Ingeniería de Sistemas con ciclo superior al {parametros.CicloMinimo}.° (desde el {parametros.CicloMinimo + 1}.° ciclo) y con al menos " +
                $"{parametros.CreditosMinimos} créditos aprobados. Primero presentas tu FUTD en la Secretaría de la Escuela; " +
                "cuando te habilita, recibes un correo y puedes registrarte en el sistema con tu código."));
            frecuentes.Add(new("¿Cuánto deben durar las prácticas?",
                $"Al menos {parametros.DuracionMinimaMeses} meses o {parametros.HorasMinimas} horas. La Secretaría lo " +
                "verifica con tu constancia de trabajo legalizada."));

            var documentos = parametros.RequisitosObligatorios
                .Select(t => NombresDocumento.TryGetValue(t, out var nombre) ? nombre : t.ToString())
                .Select(nombre => $"{nombre}, en PDF")
                .Append("Informe final de prácticas preprofesionales, en Word (.docx)");
            frecuentes.Add(new("¿Qué documentos debo subir?",
                string.Join("; ", documentos) + $". Cada archivo puede pesar hasta {parametros.TamanoMaximoMb} MB."));
        }

        if (formato.Count > 0)
        {
            frecuentes.Add(new("¿Qué formato debe tener el informe?",
                string.Join("; ", formato) + ". Antes de enviarlo, el sistema revisa el formato (prerrevisión) y te marca " +
                "cada error en el Word; solo puedes enviarlo cuando el formato cumple la guía."));
        }

        if (puntos.Count > 0)
        {
            frecuentes.Add(new("¿Qué revisa la comisión en el informe?",
                "El docente evaluador revisa cada uno de estos puntos de la guía: " +
                string.Join(", ", puntos.OrderBy(p => p.Orden).Select(p => p.Titulo)) + "."));
        }

        frecuentes.Add(new("¿Cómo es el trámite paso a paso?",
            "1) La Secretaría te habilita con tu FUTD. 2) Te registras y subes tus documentos y tu informe. " +
            "3) Pides la prerrevisión del formato y envías el expediente. 4) La Secretaría lo verifica y lo deriva a la comisión. " +
            "5) Un docente evalúa tu informe y el presidente de la comisión lo verifica. " +
            "6) Si hay observaciones, descargas el informe de observaciones, corriges y vuelves a subir tu informe. " +
            "7) Con el informe aprobado, la Escuela elabora tu constancia."));
        frecuentes.Add(new("¿Cómo obtengo mi constancia?",
            "Cuando tu informe es aprobado (firmado por el docente evaluador y el presidente de la comisión), la Escuela " +
            "elabora y firma la constancia en papel. Recibirás un correo para recogerla en la Secretaría de la Escuela."));

        return frecuentes;
    }
}
