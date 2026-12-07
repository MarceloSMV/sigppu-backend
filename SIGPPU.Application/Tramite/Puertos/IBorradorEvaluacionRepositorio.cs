using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite.Puertos;

public interface IBorradorEvaluacionRepositorio
{
    Task<BorradorEvaluacion?> BuscarAsync(ExpedienteId expedienteId, UsuarioId docenteId, CancellationToken cancelacion = default);

    void Agregar(BorradorEvaluacion borrador);

    void Eliminar(BorradorEvaluacion borrador);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
