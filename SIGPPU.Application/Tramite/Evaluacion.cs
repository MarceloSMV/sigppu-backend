using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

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
        var expediente = await expedientes.BuscarPorIdAsync(expedienteId, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");

        if (expediente.DocenteAsignadoId != usuarioActual.Id)
        {
            throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
        }

        var resultados = peticion.Resultados.Select(r => ResultadoPunto.Crear(
            new PuntoEstructuraId(r.PuntoEstructuraId),
            r.Resultado,
            r.Justificacion,
            r.AsistidoPorIA)).ToList();

        // Con todos los puntos correctos, el docente firma su informe de aprobacion: primero se exige su codigo y
        // recien despues se guarda el archivo (cambio #45). Con observaciones no se adjunta nada.
        ArchivoInformeDocente? archivo = null;
        var conforme = resultados.Count > 0 && resultados.All(r => r.Resultado == ResultadoPuntoValor.Correcto);
        if (conforme && informe is not null)
        {
            await firma.ExigirCodigoAsync(usuarioActual.Id, expedienteId.Valor, codigoFirma, cancelacion);
            archivo = await GuardarInformeAsync(expediente, informe, cancelacion);
        }
        else if (!conforme && informe is not null)
        {
            throw new ExcepcionDominio("El informe de aprobación solo se adjunta cuando todos los puntos están correctos.");
        }

        try
        {
            expediente.EmitirInformeEvaluacion(resultados, archivo, usuarioActual.Id, reloj.UtcAhora);

            // El progreso guardado ya no hace falta: se borra en la misma transaccion que emite el informe (cambio #42).
            if (await borradores.BuscarAsync(expedienteId, usuarioActual.Id, cancelacion) is { } borrador)
            {
                borradores.Eliminar(borrador);
            }

            await expedientes.GuardarCambiosAsync(cancelacion);
        }
        catch
        {
            if (archivo is not null)
            {
                await almacen.EliminarAsync(archivo.ClaveArchivo, CancellationToken.None);
            }

            throw;
        }
    }

    private async Task<ArchivoInformeDocente> GuardarInformeAsync(Expediente expediente, InformeDocenteSubido informe, CancellationToken cancelacion)
    {
        var bytes = await ArchivoSubido.LeerAsync(informe.Contenido, configuracion, cancelacion);
        FormatoArchivo.ExigirPdfOWord(bytes, informe.NombreOriginal);

        var extension = Path.GetExtension(informe.NombreOriginal).ToLowerInvariant();
        var clave = $"expedientes/{expediente.Id.Valor}/informe-docente/{Guid.NewGuid():N}{extension}";
        using (var memoria = new MemoryStream(bytes))
        {
            await almacen.GuardarAsync(clave, memoria, cancelacion);
        }

        return ArchivoInformeDocente.Crear(clave, Path.GetFileName(informe.NombreOriginal), HuellaArchivo.CalcularDesde(bytes), bytes.LongLength);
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

        // Aprobar una evaluacion conforme es firmar el informe de aprobacion en nombre de la comision (cambio #45).
        if (peticion.Conforme && expediente.InformeEvaluacionVigente?.Resultado == ResultadoEvaluacion.Conforme)
        {
            await firma.ExigirCodigoAsync(usuarioActual.Id, expedienteId.Valor, peticion.CodigoFirma, cancelacion);
        }

        expediente.VerificarInformeEvaluacion(peticion.Conforme, peticion.Motivo, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}
