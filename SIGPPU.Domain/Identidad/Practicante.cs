using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

// Cuenta de un estudiante en SIGPPU (rol de acceso: Estudiante).
public sealed class Practicante : RaizAgregado<UsuarioId>
{
    private readonly List<CodigoVerificacion> _codigosVerificacion = [];

    public string CodigoEstudiante { get; private set; } = string.Empty;
    public Correo Correo { get; private set; } = null!;
    public string? HashContrasena { get; private set; }
    public int CicloAlRegistrarse { get; private set; }
    public int CreditosAlRegistrarse { get; private set; }
    public DateTime FechaRegistro { get; private set; }
    public EstadoCuenta EstadoCuenta { get; private set; }
    public bool Activo { get; private set; } = true;
    // Habilitacion del tramite por la Secretaria (cambio #46). Nulas en cuentas anteriores a ese cambio.
    public DateTime? FechaHabilitacion { get; private set; }
    public UsuarioId? HabilitadoPorId { get; private set; }
    // Ya creo su contrasena (completo el registro).
    public bool EstaRegistrado => HashContrasena is not null;
    public IReadOnlyList<CodigoVerificacion> CodigosVerificacion => _codigosVerificacion;

    private Practicante()
    {
    }

    // Cambio #46: la Secretaria de la Escuela recibe el FUTD del estudiante y lo habilita. Se crea su registro en SIGPPU
    // (relacion 1:1 por codigo con el padron de la universidad, cambio #37) sin contrasena: recien con esto puede
    // registrarse. Los datos academicos viven en el padron; aqui queda la evidencia de elegibilidad del momento de la
    // habilitacion (RN-17) y el correo al que SIGPPU notifica.
    public static Practicante Habilitar(
        string codigoEstudiante, string correo, int ciclo, int creditos, UsuarioId habilitadoPorId, DateTime ahoraUtc)
    {
        var practicante = Registrar(codigoEstudiante, correo, ciclo, creditos, ahoraUtc);
        practicante.EstadoCuenta = EstadoCuenta.Habilitada;
        practicante.FechaHabilitacion = ahoraUtc;
        practicante.HabilitadoPorId = habilitadoPorId;
        return practicante;
    }

    // Cuenta ya activa (datos semilla de desarrollo).
    public static Practicante Registrar(string codigoEstudiante, string correo, int cicloAlRegistrarse, int creditosAlRegistrarse, DateTime ahoraUtc)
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

    public void CambiarContrasena(string nuevoHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoHash))
        {
            throw new ExcepcionDominio("La contrasena es obligatoria.");
        }

        HashContrasena = nuevoHash;
    }

    // El estudiante habilitado empieza su registro: se actualiza el correo con el del padron (por si cambio desde la
    // habilitacion) y la cuenta pasa a esperar la verificacion del codigo.
    public void IniciarRegistro(string correoActual)
    {
        if (EstadoCuenta != EstadoCuenta.Habilitada)
        {
            throw new ExcepcionDominio("El registro ya fue iniciado.");
        }

        Correo = new Correo(correoActual);
        EstadoCuenta = EstadoCuenta.PendienteVerificacion;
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
            // La cuenta se activa al crear la contrasena (CompletarRegistro), no al verificar el codigo.
            actual.MarcarVerificado(ahoraUtc);
            return ResultadoVerificacionCodigo.Correcto;
        }

        actual.RegistrarFallo();
        return actual.Vigente ? ResultadoVerificacionCodigo.Incorrecto : ResultadoVerificacionCodigo.CodigoAgotado;
    }

    public void CompletarRegistro(string hashContrasena, DateTime ahoraUtc, TimeSpan plazoTrasVerificar)
    {
        if (EstadoCuenta != EstadoCuenta.PendienteVerificacion)
        {
            throw new ExcepcionDominio("La cuenta ya fue activada o no esta pendiente de registro.");
        }

        var actual = _codigosVerificacion.MaxBy(c => c.Expira);
        if (actual is null || !actual.PermiteCompletarRegistro(ahoraUtc, plazoTrasVerificar))
        {
            throw new ExcepcionDominio("Primero verifica el codigo que te enviamos por correo (o vuelve a verificarlo si paso mucho tiempo).");
        }

        CrearContrasena(hashContrasena);
        actual.Agotar();
        EstadoCuenta = EstadoCuenta.Activa;
    }

    public int GeneracionActual() => _codigosVerificacion.Count;

    public void Bloquear() => EstadoCuenta = EstadoCuenta.Bloqueada;

    public void Reactivar() => EstadoCuenta = EstadoCuenta.PendienteVerificacion;

    public void ActivarDirectamente() => EstadoCuenta = EstadoCuenta.Activa;
}
