using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

using SIGPPU.Application.Identidad.Cuentas;

namespace SIGPPU.Application.Identidad;

public class ConsultaUsuariosServicio(CadenaCuentas cuentas, ISecretariaRepositorio secretarias) : IConsultaUsuarios
{
    public async Task<UsuarioResumenDto?> ObtenerAsync(UsuarioId id, CancellationToken cancelacion = default)
    {
        var encontrada = await cuentas.BuscarPorIdAsync(id, cancelacion);
        return encontrada is null
            ? null
            : new UsuarioResumenDto(
                encontrada.Cuenta.Id, encontrada.Cuenta.Correo.Valor, await encontrada.NombreAsync(cancelacion), encontrada.Codigo);
    }

    public async Task<IReadOnlyList<string>> CorreosSecretariaAsync(CancellationToken cancelacion = default) =>
        (await secretarias.ListarActivasAsync(cancelacion))
            .Select(s => s.Correo.Valor)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
