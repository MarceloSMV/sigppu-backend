using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IParametrosTramiteRepositorio
{
    Task<ParametrosTramite?> BuscarUnicoAsync(CancellationToken cancelacion = default);

    Task AgregarAsync(ParametrosTramite parametros, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
