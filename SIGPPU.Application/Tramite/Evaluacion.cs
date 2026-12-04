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

public record ResultadoPuntoPeticion(Guid PuntoEstructuraId, ResultadoPuntoValor Resultado, Guid? ItemObservacionId, string? Justificacion);

public record EmitirEvaluacionPeticion(IReadOnlyList<ResultadoPuntoPeticion> Resultados);

public record VerificarEvaluacionPeticion(bool Conforme, Guid? DocenteCofirmanteId, string? Motivo);

public class EmitirInformeEvaluacionCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IConsultaUsuarios usuarios,
    IServicioNotificaciones notificaciones,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, EmitirEvaluacionPeticion peticion, CancellationToken cancelacion = default)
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
            r.ItemObservacionId.HasValue ? new ItemObservacionId(r.ItemObservacionId.Value) : null,
            r.Justificacion));

        expediente.EmitirInformeEvaluacion(resultados, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);

        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is not null)
        {
            var presidente = await usuarios.ObtenerAsync(comision.PresidenteId, cancelacion);
            await NotificacionesTramite.EnviarSinBloquear(
                notificaciones, presidente?.Correo, "SIGPPU: informe de evaluacion listo para verificar",
                $"El docente emitio el informe de evaluacion del expediente de {expediente.EmpresaNombre}.", cancelacion);
        }
    }
}

public class VerificarInformeEvaluacionCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IConsultaUsuarios usuarios,
    IServicioNotificaciones notificaciones,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, VerificarEvaluacionPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);

        UsuarioId? cofirmante = null;
        if (peticion.DocenteCofirmanteId is { } idCofirmante)
        {
            var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion)
                ?? throw new ExcepcionDominio("No hay una comision vigente configurada.");

            cofirmante = new UsuarioId(idCofirmante);
            if (!comision.DocentesIds.Contains(cofirmante.Value))
            {
                throw new ExcepcionDominio("El docente cofirmante debe integrar la comision vigente.");
            }
        }

        var docenteAsignado = expediente.DocenteAsignadoId;
        expediente.VerificarInformeEvaluacion(peticion.Conforme, cofirmante, peticion.Motivo, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);

        if (!peticion.Conforme && docenteAsignado is { } docenteId)
        {
            var docente = await usuarios.ObtenerAsync(docenteId, cancelacion);
            await NotificacionesTramite.EnviarSinBloquear(
                notificaciones, docente?.Correo, "SIGPPU: informe de evaluacion devuelto",
                $"El presidente de comision devolvio el informe. Motivo: {peticion.Motivo}", cancelacion);
        }
        else if (peticion.Conforme && expediente.Estado == EstadoExpediente.Observado)
        {
            var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
            await NotificacionesTramite.EnviarSinBloquear(
                notificaciones, estudiante?.Correo, "SIGPPU: informe observado",
                "Tu informe de practicas fue observado. Revisa el informe de evaluacion adjunto en el sistema.", cancelacion);
        }
    }
}
