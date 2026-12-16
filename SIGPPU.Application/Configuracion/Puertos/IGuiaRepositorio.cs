using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IGuiaRepositorio
{
    Task<GuiaInforme?> BuscarVigenteAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<GuiaInforme>> ListarAsync(CancellationToken cancelacion = default);
}
