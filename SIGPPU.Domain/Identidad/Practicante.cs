using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public sealed class Practicante : CuentaUsuario
{
    private readonly List<CodigoVerificacion> _codigosVerificacion = [];

    public string CodigoEstudiante { get; private set; } = string.Empty;
    public string? HashContrasena { get; private set; }
    public int CicloAlRegistrarse { get; private set; }
    public int CreditosAlRegistrarse { get; private set; }
    public DateTime FechaRegistro { get; private set; }
    public EstadoCuenta EstadoCuenta { get; private set; }
    public bool Activo { get; private set; } = true;
    public DateTime? FechaHabilitacion { get; private set; }
    public UsuarioId? HabilitadoPorId { get; private set; }
    public bool EstaRegistrado => HashContrasena is not null;
    public IReadOnlyList<CodigoVerificacion> CodigosVerificacion => _codigosVerificacion;

    private Practicante()
    {
    }

    public static Practicante Habilitar(
        string codigoEstudiante, DatosAcademicos datos, RequisitosElegibilidad requisitos, UsuarioId habilitadoPorId, DateTime ahoraUtc)
    {
        ElegibilidadPracticante.ExigirElegible(datos, requisitos);
        var practicante = Registrar(codigoEstudiante, datos.Correo!, datos.Ciclo, datos.CreditosAprobados, ahoraUtc);
        practicante.EstadoCuenta = EstadoCuenta.Habilitada;
        practicante.FechaHabilitacion = ahoraUtc;
        practicante.HabilitadoPorId = habilitadoPorId;
        return practicante;
    }

    private static Practicante Registrar(string codigoEstudiante, string correo, int cicloAlRegistrarse, int creditosAlRegistrarse, DateTime ahoraUtc)
    {
        if (string.IsNullOrWhiteSpace(codigoEstudiante))
        {
            throw new ExcepcionDominio("El código de estudiante es obligatorio.");
        }

        return new Practicante
        {
            Id = UsuarioId.Nuevo(),
            CodigoEstudiante = codigoEstudiante,
            Correo = new Correo(correo),
            HashContrasena = null,
            CicloAlRegistrarse = cicloAlRegistrarse,
            CreditosAlRegistrarse = creditosAlRegistrarse,
            FechaRegistro = ahoraUtc,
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

    public override string CodigoAcceso => CodigoEstudiante;

    public override bool PuedeIniciarSesion => EstadoCuenta == EstadoCuenta.Activa;

    protected override string? HashContrasenaVigente => HashContrasena;

    protected override void AsignarHashContrasena(string hash) => HashContrasena = hash;

    // Gancho del Template Method: a la cuenta bloqueada se le explica el motivo.
    protected override void ValidarEstadoParaAcceso()
    {
        if (EstadoCuenta == EstadoCuenta.Bloqueada)
        {
            throw new ExcepcionDominio("Tu cuenta ha sido bloqueada. Revisa tu correo.");
        }
    }

    public void IniciarRegistro(string correoActual)
    {
        if (EstadoCuenta != EstadoCuenta.Habilitada)
        {
            throw new ExcepcionDominio("El registro ya fue iniciado.");
        }

        Correo = new Correo(correoActual);
        EstadoCuenta = EstadoCuenta.PendienteVerificacion;
    }

    public CodigoVerificacion GenerarCodigoVerificacion(string codigoHash, DateTime ahoraUtc)
    {
        var generacion = _codigosVerificacion.Count + 1;
        var codigo = CodigoVerificacion.Crear(codigoHash, ahoraUtc, PoliticaCodigoVerificacion.Vigencia, generacion);
        _codigosVerificacion.Add(codigo);
        return codigo;
    }

    public CodigoVerificacion? SolicitarNuevoCodigo(string codigoHash, DateTime ahoraUtc)
    {
        if (_codigosVerificacion.Count >= PoliticaCodigoVerificacion.LimiteGeneraciones)
        {
            Bloquear();
            return null;
        }

        return GenerarCodigoVerificacion(codigoHash, ahoraUtc);
    }

    public ResultadoVerificacionCodigo VerificarCodigo(string codigoIngresado, Func<string, string, bool> comparador, DateTime ahoraUtc)
    {
        var actual = _codigosVerificacion.MaxBy(c => c.Expira);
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
            actual.MarcarVerificado(ahoraUtc);
            return ResultadoVerificacionCodigo.Correcto;
        }

        actual.RegistrarFallo();
        return actual.Vigente ? ResultadoVerificacionCodigo.Incorrecto : ResultadoVerificacionCodigo.CodigoAgotado;
    }

    public void CompletarRegistro(string hashContrasena, DateTime ahoraUtc)
    {
        if (EstadoCuenta != EstadoCuenta.PendienteVerificacion)
        {
            throw new ExcepcionDominio("La cuenta ya fue activada o no esta pendiente de registro.");
        }

        var actual = _codigosVerificacion.MaxBy(c => c.Expira);
        if (actual is null || !actual.PermiteCompletarRegistro(ahoraUtc, PoliticaCodigoVerificacion.PlazoTrasVerificar))
        {
            throw new ExcepcionDominio("Primero verifica el codigo que te enviamos por correo (o vuelve a verificarlo si paso mucho tiempo).");
        }

        CrearContrasena(hashContrasena);
        actual.Agotar();
        EstadoCuenta = EstadoCuenta.Activa;
    }

    public int GeneracionActual() => _codigosVerificacion.Count;

    public void Bloquear()
    {
        if (EstadoCuenta == EstadoCuenta.Activa)
        {
            throw new ExcepcionDominio("Una cuenta activa no se bloquea por los códigos de verificación.");
        }

        EstadoCuenta = EstadoCuenta.Bloqueada;
    }

    public void Reactivar()
    {
        if (EstadoCuenta != EstadoCuenta.Bloqueada)
        {
            throw new ExcepcionDominio("La cuenta no está bloqueada.");
        }

        EstadoCuenta = EstadoCuenta.PendienteVerificacion;
    }
}
