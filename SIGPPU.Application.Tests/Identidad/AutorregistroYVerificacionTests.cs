using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using Xunit;

namespace SIGPPU.Application.Tests.Identidad;

public class AutorregistroYVerificacionTests
{
    private static readonly ParametrosTramiteDto Parametros = new(3, 7, 20, [], CicloMinimo: 6, CreditosMinimos: 141);

    private readonly EstudianteRepositorioFalso _estudiantes = new();
    private readonly HashContrasenasFalso _hash = new();
    private readonly RelojSistemaFalso _reloj = new();
    private readonly ServicioNotificacionesFalso _notificaciones = new();

    private AutorregistrarEstudianteCasoUso CrearCasoUso(IReadOnlyList<EstudianteUniversidadDto> datosUniversidad) => new(
        _estudiantes,
        new RepositorioEstudiantesUniversidadFalso(datosUniversidad),
        new ConsultaConfiguracionFalsa(parametros: Parametros),
        _hash, _reloj, _notificaciones);

    [Fact]
    public async Task RN17_estudiante_elegible_se_autorregistra_y_recibe_un_codigo()
    {
        var datos = new EstudianteUniversidadDto("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160, true);
        var casoUso = CrearCasoUso([datos]);

        await casoUso.EjecutarAsync(new AutorregistroEstudiantePeticion("2223010001", "Clave123"));

        var estudiante = await _estudiantes.BuscarPorCodigoAsync("2223010001");
        Assert.NotNull(estudiante);
        Assert.Equal(EstadoCuenta.PendienteVerificacion, estudiante!.EstadoCuenta);
        Assert.Single(_notificaciones.Enviados);
    }

    [Fact]
    public async Task RN17_estudiante_de_ciclo_insuficiente_no_se_autorregistra()
    {
        var datos = new EstudianteUniversidadDto("2223010003", "Maria", "Rojas", "Vega", "Ingenieria de Sistemas", 4, 90, true);
        var casoUso = CrearCasoUso([datos]);

        await Assert.ThrowsAsync<ExcepcionDominio>(() =>
            casoUso.EjecutarAsync(new AutorregistroEstudiantePeticion("2223010003", "Clave123")));

        Assert.Null(await _estudiantes.BuscarPorCodigoAsync("2223010003"));
    }

    [Fact]
    public async Task Codigo_inexistente_en_la_universidad_no_se_autorregistra()
    {
        var casoUso = CrearCasoUso([]);

        await Assert.ThrowsAsync<ExcepcionDominio>(() =>
            casoUso.EjecutarAsync(new AutorregistroEstudiantePeticion("9999999999", "Clave123")));
    }

    [Fact]
    public async Task RN19_agotar_las_cinco_generaciones_bloquea_la_cuenta_y_envia_alerta()
    {
        var estudiante = Estudiante.Registrar("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(_hash.Hash("Clave123"));
        estudiante.GenerarCodigoVerificacion(_hash.Hash("000001"), _reloj.UtcAhora, TimeSpan.FromMinutes(5));
        _estudiantes.Agregar(estudiante);

        var tokensConfirmacion = new TokenConfirmacionAccesoRepositorioFalso();
        var verificar = new VerificarCodigoCasoUso(_estudiantes, tokensConfirmacion, _hash, _reloj, _notificaciones);

        for (var generacion = 1; generacion <= VerificarCodigoCasoUso.LimiteGeneraciones; generacion++)
        {
            for (var intento = 1; intento <= 3; intento++)
            {
                await verificar.EjecutarAsync(new VerificarCodigoPeticion("2223010001", "codigo-incorrecto"));
            }
        }

        Assert.Equal(EstadoCuenta.Bloqueada, estudiante.EstadoCuenta);
        Assert.Contains(_notificaciones.Enviados, e => e.Asunto.Contains("intentando acceder"));
    }

    [Fact]
    public async Task Confirmar_acceso_con_respuesta_si_reactiva_la_cuenta_y_genera_nuevo_codigo()
    {
        var estudiante = Estudiante.Registrar("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(_hash.Hash("Clave123"));
        estudiante.Bloquear();
        _estudiantes.Agregar(estudiante);

        var tokensConfirmacion = new TokenConfirmacionAccesoRepositorioFalso();
        var tokensDesbloqueo = new TokenDesbloqueoCuentaRepositorioFalso();
        var token = TokenConfirmacionAcceso.Generar(estudiante.Id, _hash.Hash("secreto"));
        await tokensConfirmacion.AgregarAsync(token);

        var confirmarAcceso = new ConfirmarAccesoCasoUso(tokensConfirmacion, tokensDesbloqueo, _estudiantes, _hash, _reloj, _notificaciones);
        await confirmarAcceso.EjecutarAsync(new ConfirmarAccesoPeticion($"{token.Id.Valor}.secreto", FueElUsuario: true));

        Assert.Equal(EstadoCuenta.PendienteVerificacion, estudiante.EstadoCuenta);
        Assert.Equal(1, estudiante.GeneracionActual());
    }

    [Fact]
    public async Task Confirmar_acceso_con_respuesta_no_envia_un_enlace_de_desbloqueo()
    {
        var estudiante = Estudiante.Registrar("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(_hash.Hash("Clave123"));
        estudiante.Bloquear();
        _estudiantes.Agregar(estudiante);

        var tokensConfirmacion = new TokenConfirmacionAccesoRepositorioFalso();
        var tokensDesbloqueo = new TokenDesbloqueoCuentaRepositorioFalso();
        var token = TokenConfirmacionAcceso.Generar(estudiante.Id, _hash.Hash("secreto"));
        await tokensConfirmacion.AgregarAsync(token);

        var confirmarAcceso = new ConfirmarAccesoCasoUso(tokensConfirmacion, tokensDesbloqueo, _estudiantes, _hash, _reloj, _notificaciones);
        await confirmarAcceso.EjecutarAsync(new ConfirmarAccesoPeticion($"{token.Id.Valor}.secreto", FueElUsuario: false));

        Assert.Equal(EstadoCuenta.Bloqueada, estudiante.EstadoCuenta);
        Assert.Contains(_notificaciones.Enviados, e => e.Asunto.Contains("desbloquea"));
    }

    [Fact]
    public async Task Desbloquear_cuenta_con_token_valido_reactiva_la_cuenta()
    {
        var estudiante = Estudiante.Registrar("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(_hash.Hash("Clave123"));
        estudiante.Bloquear();
        _estudiantes.Agregar(estudiante);

        var tokensDesbloqueo = new TokenDesbloqueoCuentaRepositorioFalso();
        var token = TokenDesbloqueoCuenta.Generar(estudiante.Id, _hash.Hash("secreto16"));
        await tokensDesbloqueo.AgregarAsync(token);

        var desbloquear = new DesbloquearCuentaCasoUso(tokensDesbloqueo, _estudiantes, _hash, _reloj, _notificaciones);
        await desbloquear.EjecutarAsync(new DesbloquearCuentaPeticion($"{token.Id.Valor}.secreto16"));

        Assert.Equal(EstadoCuenta.PendienteVerificacion, estudiante.EstadoCuenta);
    }
}
