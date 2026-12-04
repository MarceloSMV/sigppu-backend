using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IGuiaRepositorio
{
    Task<GuiaInforme?> BuscarVigenteAsync(CancellationToken cancelacion = default);

    Task AgregarAsync(GuiaInforme guia, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
