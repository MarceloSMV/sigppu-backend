using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IParametrosTramiteRepositorio
{
    Task<ParametrosTramite?> BuscarUnicoAsync(CancellationToken cancelacion = default);
}
