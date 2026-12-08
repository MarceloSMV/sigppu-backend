using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IGuiaRepositorio
{
    Task<GuiaInforme?> BuscarVigenteAsync(CancellationToken cancelacion = default);

    // Todas las versiones de la guia: las evaluaciones antiguas citan puntos de guias que ya no estan vigentes.
    Task<IReadOnlyList<GuiaInforme>> ListarAsync(CancellationToken cancelacion = default);

    Task AgregarAsync(GuiaInforme guia, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
