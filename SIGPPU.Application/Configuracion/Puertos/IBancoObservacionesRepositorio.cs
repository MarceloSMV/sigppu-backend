using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IBancoObservacionesRepositorio
{
    Task<BancoObservaciones?> BuscarVigenteAsync(CancellationToken cancelacion = default);

    Task AgregarAsync(BancoObservaciones banco, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
