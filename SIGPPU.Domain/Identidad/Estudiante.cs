using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public sealed class Estudiante : RaizAgregado<UsuarioId>
{
    private readonly List<CodigoVerificacion> _codigosVerificacion = [];

    public string CodigoEstudiante { get; private set; } = string.Empty;
    public Correo Correo { get; private set; } = null!;
    public string? HashContrasena { get; private set; }
    public string Nombres { get; private set; } = string.Empty;
    public string ApellidoPaterno { get; private set; } = string.Empty;
    public string ApellidoMaterno { get; private set; } = string.Empty;
    public string Carrera { get; private set; } = string.Empty;
    public int CicloActual { get; private set; }
    public int CreditosAprobados { get; private set; }
    public EstadoCuenta EstadoCuenta { get; private set; }
    public bool Activo { get; private set; } = true;
    public IReadOnlyList<CodigoVerificacion> CodigosVerificacion => _codigosVerificacion;

    public string NombreCompleto => $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}".Trim();

    private Estudiante()
    {
    }

    public static Estudiante Registrar(
        string codigoEstudiante,
        string nombres,
        string apellidoPaterno,
        string apellidoMaterno,
        string carrera,
        int cicloActual,
        int creditosAprobados,
        string? correo = null)
    {
        if (string.IsNullOrWhiteSpace(codigoEstudiante))
        {
            throw new ExcepcionDominio("El codigo de estudiante es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidoPaterno))
        {
            throw new ExcepcionDominio("El nombre y el apellido paterno son obligatorios.");
        }

        return new Estudiante
        {
            Id = UsuarioId.Nuevo(),
            CodigoEstudiante = codigoEstudiante,
            Correo = new Correo(correo ?? $"{codigoEstudiante}@untels.edu.pe"),
            HashContrasena = null,
            Nombres = nombres,
            ApellidoPaterno = apellidoPaterno,
            ApellidoMaterno = apellidoMaterno,
            Carrera = carrera,
            CicloActual = cicloActual,
            CreditosAprobados = creditosAprobados,
            EstadoCuenta = EstadoCuenta.PendienteVerificacion,
            Activo = true,
        };
    }

    public void CrearContrasena(string hash)
    {
        if (HashContrasena is not null)
        {
            throw new ExcepcionDominio("La cuenta ya tiene una contrasena; usa la recuperacion.");
        }

        if (string.IsNullOrWhiteSpace(hash))
        {
            throw new ExcepcionDominio("La contrasena es obligatoria.");
        }

        HashContrasena = hash;
    }

    public void CambiarContrasena(string nuevoHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoHash))
        {
            throw new ExcepcionDominio("La contrasena es obligatoria.");
        }

        HashContrasena = nuevoHash;
    }

    public CodigoVerificacion GenerarCodigoVerificacion(string codigoHash, DateTime ahoraUtc, TimeSpan vigencia)
    {
        var generacion = _codigosVerificacion.Count + 1;
        var codigo = CodigoVerificacion.Crear(codigoHash, ahoraUtc, vigencia, generacion);
        _codigosVerificacion.Add(codigo);
        return codigo;
    }

    public ResultadoVerificacionCodigo VerificarCodigo(string codigoIngresado, Func<string, string, bool> comparador, DateTime ahoraUtc)
    {
        var actual = _codigosVerificacion.LastOrDefault();
        if (actual is null || !actual.Vigente)
        {
            return ResultadoVerificacionCodigo.CodigoAgotado;
        }

        if (actual.EstaVencidoPorTiempo(ahoraUtc))
        {
            actual.Agotar();
            return ResultadoVerificacionCodigo.CodigoVencido;
        }

        if (comparador(actual.CodigoHash, codigoIngresado))
        {
            EstadoCuenta = EstadoCuenta.Activa;
            return ResultadoVerificacionCodigo.Correcto;
        }

        actual.RegistrarFallo();
        return actual.Vigente ? ResultadoVerificacionCodigo.Incorrecto : ResultadoVerificacionCodigo.CodigoAgotado;
    }

    public int GeneracionActual() => _codigosVerificacion.Count;

    public void Bloquear() => EstadoCuenta = EstadoCuenta.Bloqueada;

    public void Reactivar() => EstadoCuenta = EstadoCuenta.PendienteVerificacion;

    public void ActivarDirectamente() => EstadoCuenta = EstadoCuenta.Activa;
}
