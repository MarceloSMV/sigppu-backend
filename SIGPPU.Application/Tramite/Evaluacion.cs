using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

using SIGPPU.Application.Tramite.Cargas;

namespace SIGPPU.Application.Tramite;

// AsistidoPorIA: el docente partio de la sugerencia de la IA (dato para medir el uso del asistente; la decision es suya).
public record ResultadoPuntoPeticion(Guid PuntoEstructuraId, ResultadoPuntoValor Resultado, string? Justificacion, bool AsistidoPorIA = false);

public record EmitirEvaluacionPeticion(IReadOnlyList<ResultadoPuntoPeticion> Resultados);

// Informe de aprobacion del docente (PDF o Word), solo cuando todos los puntos estan correctos (cambio #45).
public record InformeDocenteSubido(Stream Contenido, string NombreOriginal);

// CodigoFirma: obligatorio solo al aprobar una evaluacion conforme (firma del presidente, cambio #45).
public record VerificarEvaluacionPeticion(bool Conforme, string? Motivo, string? CodigoFirma = null);

public class EmitirInformeEvaluacionCasoUso(
    IExpedienteRepositorio expedientes,
    IBorradorEvaluacionRepositorio borradores,
    IFirmaConCodigo firma,
    IConsultaConfiguracion configuracion,
    IAlmacenArchivos almacen,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(
        ExpedienteId expedienteId, EmitirEvaluacionPeticion peticion, InformeDocenteSubido? informe = null, string? codigoFirma = null,
        CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerDelDocenteEvaluadorAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var resultados = peticion.Resultados.Select(r => ResultadoPunto.Crear(
            new PuntoEstructuraId(r.PuntoEstructuraId),
            r.Resultado,
            r.Justificacion,
            r.AsistidoPorIA)).ToList();

        // El docente siempre adjunta y firma su informe: de aprobacion (cambio #45) o de observaciones (cambio #55).
        // Primero se exige su codigo y recien despues se guarda el archivo. La calificacion y la obligacion del
        // adjunto las decide el dominio; se verifican antes de guardar nada.
        var resultado = InformeEvaluacion.Calificar(resultados);
        InformeEvaluacion.ExigirInformeDocente(resultado, informe is not null);

        await firma.ExigirCodigoAsync(usuarioActual.Id, expedienteId.Valor, codigoFirma, cancelacion);
        await new CargaInformeDocente(almacen, configuracion).CargarAsync(
            expediente.Id, informe!.Contenido, informe.NombreOriginal,
            async archivo =>
            {
                await EmitirAsync(
                    expediente, resultados,
                    ArchivoInformeDocente.Crear(archivo.Clave, archivo.NombreOriginal, archivo.Huella, archivo.TamanoBytes),
                    cancelacion);
                return true;
            },
            cancelacion);
    }

    private async Task EmitirAsync(
        Expediente expediente, IReadOnlyList<ResultadoPunto> resultados, ArchivoInformeDocente archivo, CancellationToken cancelacion)
    {
        expediente.EmitirInformeEvaluacion(resultados, archivo, usuarioActual.Id, reloj.UtcAhora);

        // El progreso guardado ya no hace falta: se borra en la misma transaccion que emite el informe (cambio #42).
        if (await borradores.BuscarAsync(expediente.Id, usuarioActual.Id, cancelacion) is { } borrador)
        {
            borradores.Eliminar(borrador);
        }

        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

public class VerificarInformeEvaluacionCasoUso(
    IExpedienteRepositorio expedientes,
    IFirmaConCodigo firma,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, VerificarEvaluacionPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);

        // Aceptar la evaluacion es firmar, en nombre de la comision, el informe del docente: de aprobacion (cambio #45)
        // o de observaciones (cambio #55). Devolverla al docente no se firma.
        if (peticion.Conforme)
        {
            await firma.ExigirCodigoAsync(usuarioActual.Id, expedienteId.Valor, peticion.CodigoFirma, cancelacion);
        }

        expediente.VerificarInformeEvaluacion(peticion.Conforme, peticion.Motivo, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}
