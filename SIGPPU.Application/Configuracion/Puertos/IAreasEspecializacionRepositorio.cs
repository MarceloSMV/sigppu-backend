using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Configuracion.Puertos;

public interface IAreaEspecializacionRepositorio
{
    Task<IReadOnlyList<AreaEspecializacion>> ListarActivasAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<AreaEspecializacion>> ListarTodasAsync(CancellationToken cancelacion = default);

    Task<AreaEspecializacion?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default);

    void Agregar(AreaEspecializacion area);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}

public interface IPerfilDocenteRepositorio
{
    Task<IReadOnlyList<PerfilDocente>> ListarAsync(CancellationToken cancelacion = default);

    Task<PerfilDocente?> BuscarPorDocenteAsync(UsuarioId docenteId, CancellationToken cancelacion = default);

    Task AgregarAsync(PerfilDocente perfil, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
