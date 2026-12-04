using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Tests.Identidad;

public class ConsultaConfiguracionFalsa(ComisionVigenteDto? comision = null, ParametrosTramiteDto? parametros = null) : IConsultaConfiguracion
{
    public Task<ComisionVigenteDto?> ObtenerComisionVigenteAsync(CancellationToken cancelacion = default) =>
        Task.FromResult(comision);

    public Task<ParametrosTramiteDto?> ObtenerParametrosAsync(CancellationToken cancelacion = default) =>
        Task.FromResult(parametros);

    public Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraVigentesAsync(CancellationToken cancelacion = default) =>
        Task.FromResult<IReadOnlyList<PuntoEstructuraDto>>([]);

    public Task<IReadOnlyList<ItemObservacionDto>> ObtenerItemsBancoVigentesAsync(CancellationToken cancelacion = default) =>
        Task.FromResult<IReadOnlyList<ItemObservacionDto>>([]);

    public Task<IReadOnlyList<ReglaPrerrevisionDto>> ObtenerReglasActivasAsync(CancellationToken cancelacion = default) =>
        Task.FromResult<IReadOnlyList<ReglaPrerrevisionDto>>([]);
}

public class HashContrasenasFalso : IHashContrasenas
{
    public string Hash(string contrasena) => $"hash:{contrasena}";

    public bool Verificar(string hash, string contrasena) => hash == Hash(contrasena);
}

public class GeneradorTokenAccesoFalso : IGeneradorTokenAcceso
{
    public string Generar(UsuarioId id, Rol rol, string nombres, out DateTime expiraUtc)
    {
        expiraUtc = DateTime.UtcNow.AddHours(1);
        return $"token-de-{nombres}";
    }
}

public class RelojSistemaFalso : IRelojSistema
{
    public DateTime UtcAhora { get; set; } = DateTime.UtcNow;
}

public class ServicioNotificacionesFalso : IServicioNotificaciones
{
    public List<(string Destinatario, string Asunto, string Cuerpo)> Enviados { get; } = [];

    public Task EnviarAsync(string destinatario, string asunto, string cuerpo, CancellationToken cancelacion = default)
    {
        Enviados.Add((destinatario, asunto, cuerpo));
        return Task.CompletedTask;
    }
}

public class EstudianteRepositorioFalso : IEstudianteRepositorio
{
    private readonly Dictionary<UsuarioId, Estudiante> _estudiantes = [];

    public void Agregar(Estudiante estudiante) => _estudiantes[estudiante.Id] = estudiante;

    public Task<Estudiante?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default) =>
        Task.FromResult(_estudiantes.Values.FirstOrDefault(e => e.Correo.Valor == correo.Trim().ToLowerInvariant()));

    public Task<Estudiante?> BuscarPorCodigoAsync(string codigoEstudiante, CancellationToken cancelacion = default) =>
        Task.FromResult(_estudiantes.Values.FirstOrDefault(e => e.CodigoEstudiante == codigoEstudiante));

    public Task<Estudiante?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        Task.FromResult(_estudiantes.GetValueOrDefault(id));

    public Task AgregarAsync(Estudiante estudiante, CancellationToken cancelacion = default)
    {
        _estudiantes[estudiante.Id] = estudiante;
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class DocenteRepositorioFalso : IDocenteRepositorio
{
    private readonly Dictionary<UsuarioId, Docente> _docentes = [];

    public void Agregar(Docente docente) => _docentes[docente.Id] = docente;

    public Task<Docente?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default) =>
        Task.FromResult(_docentes.Values.FirstOrDefault(d => d.Correo.Valor == correo.Trim().ToLowerInvariant()));

    public Task<Docente?> BuscarPorCodigoAsync(string codigoDocente, CancellationToken cancelacion = default) =>
        Task.FromResult(_docentes.Values.FirstOrDefault(d => d.CodigoDocente == codigoDocente));

    public Task<Docente?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        Task.FromResult(_docentes.GetValueOrDefault(id));

    public Task AgregarAsync(Docente docente, CancellationToken cancelacion = default)
    {
        _docentes[docente.Id] = docente;
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class SecretariaRepositorioFalso : ISecretariaRepositorio
{
    private readonly Dictionary<UsuarioId, Secretaria> _secretarias = [];

    public void Agregar(Secretaria secretaria) => _secretarias[secretaria.Id] = secretaria;

    public Task<Secretaria?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default) =>
        Task.FromResult(_secretarias.Values.FirstOrDefault(s => s.Correo.Valor == correo.Trim().ToLowerInvariant()));

    public Task<Secretaria?> BuscarPorCodigoAsync(string codigoSecretaria, CancellationToken cancelacion = default) =>
        Task.FromResult(_secretarias.Values.FirstOrDefault(s => s.CodigoSecretaria == codigoSecretaria));

    public Task<Secretaria?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        Task.FromResult(_secretarias.GetValueOrDefault(id));

    public Task AgregarAsync(Secretaria secretaria, CancellationToken cancelacion = default)
    {
        _secretarias[secretaria.Id] = secretaria;
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class TokenRecuperacionRepositorioFalso : ITokenRecuperacionRepositorio
{
    private readonly Dictionary<TokenRecuperacionId, TokenRecuperacion> _tokens = [];

    public Task<TokenRecuperacion?> BuscarPorIdAsync(TokenRecuperacionId id, CancellationToken cancelacion = default) =>
        Task.FromResult(_tokens.GetValueOrDefault(id));

    public Task AgregarAsync(TokenRecuperacion token, CancellationToken cancelacion = default)
    {
        _tokens[token.Id] = token;
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class TokenConfirmacionAccesoRepositorioFalso : ITokenConfirmacionAccesoRepositorio
{
    private readonly Dictionary<TokenConfirmacionAccesoId, TokenConfirmacionAcceso> _tokens = [];

    public Task<TokenConfirmacionAcceso?> BuscarPorIdAsync(TokenConfirmacionAccesoId id, CancellationToken cancelacion = default) =>
        Task.FromResult(_tokens.GetValueOrDefault(id));

    public Task AgregarAsync(TokenConfirmacionAcceso token, CancellationToken cancelacion = default)
    {
        _tokens[token.Id] = token;
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class TokenDesbloqueoCuentaRepositorioFalso : ITokenDesbloqueoCuentaRepositorio
{
    private readonly Dictionary<TokenDesbloqueoCuentaId, TokenDesbloqueoCuenta> _tokens = [];

    public Task<TokenDesbloqueoCuenta?> BuscarPorIdAsync(TokenDesbloqueoCuentaId id, CancellationToken cancelacion = default) =>
        Task.FromResult(_tokens.GetValueOrDefault(id));

    public Task AgregarAsync(TokenDesbloqueoCuenta token, CancellationToken cancelacion = default)
    {
        _tokens[token.Id] = token;
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class RepositorioEstudiantesUniversidadFalso(IReadOnlyList<EstudianteUniversidadDto> datos) : IRepositorioEstudiantesUniversidad
{
    public Task<EstudianteUniversidadDto?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default) =>
        Task.FromResult(datos.FirstOrDefault(d => d.Codigo == codigo));
}
