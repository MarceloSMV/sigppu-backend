using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Cuentas;

// Cuenta encontrada por la cadena, con el eslabon que la conoce (para su nombre, rol y para guardar sus cambios).
public sealed class CuentaEncontrada(CuentaUsuario cuenta, EslabonCuentas origen)
{
    public CuentaUsuario Cuenta { get; } = cuenta;

    public string? Codigo => origen.CodigoVisible(Cuenta);

    public Task<string> NombreAsync(CancellationToken cancelacion) => origen.NombreAsync(Cuenta, cancelacion);

    public Task<Rol> RolAsync(CancellationToken cancelacion) => origen.RolAsync(Cuenta, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion) => origen.GuardarCambiosAsync(cancelacion);
}

// Chain of Responsibility (cambio #53): practicantes -> docentes -> Secretaria. Cada eslabon busca en su repositorio
// y, si no encuentra la cuenta, pasa la busqueda al siguiente. Reemplaza los tres "if" repetidos en el inicio de
// sesion, la recuperacion de contrasena y la consulta de usuarios; un tipo de cuenta nuevo es solo un eslabon nuevo.
public abstract class EslabonCuentas
{
    private EslabonCuentas? siguiente;

    public EslabonCuentas Enlazar(EslabonCuentas eslabon)
    {
        siguiente = eslabon;
        return eslabon;
    }

    public async Task<CuentaEncontrada?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion) =>
        await BuscarAquiPorCodigoAsync(codigo, cancelacion) is { } cuenta
            ? new CuentaEncontrada(cuenta, this)
            : siguiente is null ? null : await siguiente.BuscarPorCodigoAsync(codigo, cancelacion);

    public async Task<CuentaEncontrada?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion) =>
        await BuscarAquiPorIdAsync(id, cancelacion) is { } cuenta
            ? new CuentaEncontrada(cuenta, this)
            : siguiente is null ? null : await siguiente.BuscarPorIdAsync(id, cancelacion);

    protected abstract Task<CuentaUsuario?> BuscarAquiPorCodigoAsync(string codigo, CancellationToken cancelacion);

    protected abstract Task<CuentaUsuario?> BuscarAquiPorIdAsync(UsuarioId id, CancellationToken cancelacion);

    // Codigo que se muestra en bandejas y correos (la Secretaria no muestra el suyo).
    public abstract string? CodigoVisible(CuentaUsuario cuenta);

    public abstract Task<string> NombreAsync(CuentaUsuario cuenta, CancellationToken cancelacion);

    public abstract Task<Rol> RolAsync(CuentaUsuario cuenta, CancellationToken cancelacion);

    public abstract Task GuardarCambiosAsync(CancellationToken cancelacion);
}

// El nombre del practicante se lee del padron de la universidad (fuente de los datos academicos, cambio #37).
public sealed class EslabonPracticantes(IPracticanteRepositorio practicantes, IRepositorioEstudiantesUniversidad universidad) : EslabonCuentas
{
    protected override async Task<CuentaUsuario?> BuscarAquiPorCodigoAsync(string codigo, CancellationToken cancelacion) =>
        await practicantes.BuscarPorCodigoAsync(codigo, cancelacion);

    protected override async Task<CuentaUsuario?> BuscarAquiPorIdAsync(UsuarioId id, CancellationToken cancelacion) =>
        await practicantes.BuscarPorIdAsync(id, cancelacion);

    public override string? CodigoVisible(CuentaUsuario cuenta) => cuenta.CodigoAcceso;

    public override async Task<string> NombreAsync(CuentaUsuario cuenta, CancellationToken cancelacion) =>
        (await universidad.BuscarPorCodigoAsync(cuenta.CodigoAcceso, cancelacion))?.NombreCompleto ?? cuenta.CodigoAcceso;

    public override Task<Rol> RolAsync(CuentaUsuario cuenta, CancellationToken cancelacion) => Task.FromResult(Rol.Estudiante);

    public override Task GuardarCambiosAsync(CancellationToken cancelacion) => practicantes.GuardarCambiosAsync(cancelacion);
}

// El rol Presidente no es fijo: lo tiene el docente que preside la comision vigente (D-22).
public sealed class EslabonDocentes(IDocenteRepositorio docentes, IConsultaConfiguracion configuracion) : EslabonCuentas
{
    protected override async Task<CuentaUsuario?> BuscarAquiPorCodigoAsync(string codigo, CancellationToken cancelacion) =>
        await docentes.BuscarPorCodigoAsync(codigo, cancelacion);

    protected override async Task<CuentaUsuario?> BuscarAquiPorIdAsync(UsuarioId id, CancellationToken cancelacion) =>
        await docentes.BuscarPorIdAsync(id, cancelacion);

    public override string? CodigoVisible(CuentaUsuario cuenta) => cuenta.CodigoAcceso;

    public override Task<string> NombreAsync(CuentaUsuario cuenta, CancellationToken cancelacion) =>
        Task.FromResult(((Docente)cuenta).NombreCompleto);

    public override async Task<Rol> RolAsync(CuentaUsuario cuenta, CancellationToken cancelacion) =>
        (await configuracion.ObtenerComisionVigenteAsync(cancelacion))?.PresidenteId == cuenta.Id ? Rol.Presidente : Rol.Docente;

    public override Task GuardarCambiosAsync(CancellationToken cancelacion) => docentes.GuardarCambiosAsync(cancelacion);
}

public sealed class EslabonSecretarias(ISecretariaRepositorio secretarias) : EslabonCuentas
{
    protected override async Task<CuentaUsuario?> BuscarAquiPorCodigoAsync(string codigo, CancellationToken cancelacion) =>
        await secretarias.BuscarPorCodigoAsync(codigo, cancelacion);

    protected override async Task<CuentaUsuario?> BuscarAquiPorIdAsync(UsuarioId id, CancellationToken cancelacion) =>
        await secretarias.BuscarPorIdAsync(id, cancelacion);

    public override string? CodigoVisible(CuentaUsuario cuenta) => null;

    public override Task<string> NombreAsync(CuentaUsuario cuenta, CancellationToken cancelacion) =>
        Task.FromResult(((Secretaria)cuenta).Nombres);

    public override Task<Rol> RolAsync(CuentaUsuario cuenta, CancellationToken cancelacion) => Task.FromResult(Rol.Secretaria);

    public override Task GuardarCambiosAsync(CancellationToken cancelacion) => secretarias.GuardarCambiosAsync(cancelacion);
}

// Arma la cadena en el orden de siempre (practicante, docente, Secretaria) y es lo unico que ven los casos de uso.
public sealed class CadenaCuentas
{
    private readonly EslabonCuentas primero;

    public CadenaCuentas(
        IPracticanteRepositorio practicantes, IRepositorioEstudiantesUniversidad universidad,
        IDocenteRepositorio docentes, IConsultaConfiguracion configuracion, ISecretariaRepositorio secretarias)
    {
        primero = new EslabonPracticantes(practicantes, universidad);
        primero.Enlazar(new EslabonDocentes(docentes, configuracion)).Enlazar(new EslabonSecretarias(secretarias));
    }

    public Task<CuentaEncontrada?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default) =>
        primero.BuscarPorCodigoAsync(codigo, cancelacion);

    public Task<CuentaEncontrada?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        primero.BuscarPorIdAsync(id, cancelacion);
}
