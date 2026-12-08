using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IComisionRepositorio
{
    Task<Comision?> BuscarVigenteAsync(CancellationToken cancelacion = default);
}
