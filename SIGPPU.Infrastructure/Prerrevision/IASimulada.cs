using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Infrastructure.Prerrevision;

public class IASimulada : IServicioIA
{
    public Task<IReadOnlyList<HallazgoIADto>> AnalizarAsync(string textoAnonimo, CancellationToken cancelacion = default) =>
        Task.FromResult<IReadOnlyList<HallazgoIADto>>([]);
}
