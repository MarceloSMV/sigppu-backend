using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class ConsultarExpedientesCasoUso(IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, IConsultaUsuarios usuarios)
{
    public async Task<IReadOnlyList<ExpedienteResumenDto>> ListarVisiblesAsync(CancellationToken cancelacion = default)
    {
        var visibles = usuarioActual.Rol switch
        {
            Rol.Estudiante => await expedientes.ListarDelEstudianteAsync(usuarioActual.Id, cancelacion),
            Rol.Docente => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.EsDocenteEvaluador(usuarioActual.Id))
                .ToList(),
            // Secretaria ve tambien los devueltos por incompletos (Borrador que ya se presento alguna vez), para su
            // vista "Todos"; un Borrador que nunca se envio no le concierne.
            Rol.Secretaria => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.Estado != EstadoExpediente.Borrador || e.FechaPresentacion is not null)
                .ToList(),
            // Un expediente en Borrador aun no esta en manos de la comision: no se lista.
            _ => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.Estado != EstadoExpediente.Borrador)
                .ToList(),
        };

        // Codigo y nombre del estudiante para buscar en las bandejas (contrato publicado de Identidad, una consulta por estudiante).
        var estudiantes = new Dictionary<UsuarioId, UsuarioResumenDto?>();
        foreach (var estudianteId in visibles.Select(e => e.EstudianteId).Distinct())
        {
            estudiantes[estudianteId] = await usuarios.ObtenerAsync(estudianteId, cancelacion);
        }

        return visibles
            .Select(e => new ExpedienteResumenDto(
                e.Id.Valor, e.EstadoVisiblePara(usuarioActual.Rol), e.EsReiterativo, e.FechaRegistro, e.FechaPresentacion,
                estudiantes[e.EstudianteId]?.Codigo, estudiantes[e.EstudianteId]?.Nombres, e.DevolucionPorNotificar))
            .ToList();
    }

    public async Task<ExpedienteDetalleDto> ConsultarAsync(ExpedienteId id, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, id, cancelacion);

        var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
        var docenteVisible = expediente.DocenteEvaluadorVisiblePara(usuarioActual.Rol);
        var docente = docenteVisible is { } docenteId ? await usuarios.ObtenerAsync(docenteId, cancelacion) : null;
        var memorandum = expediente.MemorandumVisiblePara(usuarioActual.Rol);
        return new ExpedienteDetalleDto(
            expediente.Id.Valor,
            expediente.EstadoVisiblePara(usuarioActual.Rol),
            expediente.EsReiterativo,
            expediente.FechaRegistro,
            expediente.FechaPresentacion,
            expediente.Documentos.Select(d => new DocumentoExpedienteDto(d.Id.Valor, d.Tipo, d.NombreOriginal, d.TamanoBytes, d.FechaCarga)).ToList(),
            expediente.Informe?.Numero ?? 0,
            estudiante?.Codigo,
            estudiante?.Nombres,
            expediente.DevolucionPorNotificar,
            usuarioActual.Rol == Rol.Estudiante ? null : docenteVisible?.Valor,
            docente?.Nombres,
            memorandum?.NombreOriginal,
            memorandum?.TamanoBytes);
    }
}
