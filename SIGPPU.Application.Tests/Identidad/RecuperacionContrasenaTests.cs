using SIGPPU.Application.Identidad;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using Xunit;

namespace SIGPPU.Application.Tests.Identidad;

public class RecuperacionContrasenaTests
{
    private readonly EstudianteRepositorioFalso _estudiantes = new();
    private readonly DocenteRepositorioFalso _docentes = new();
    private readonly SecretariaRepositorioFalso _secretarias = new();
    private readonly TokenRecuperacionRepositorioFalso _tokens = new();
    private readonly HashContrasenasFalso _hash = new();
    private readonly RelojSistemaFalso _reloj = new();
    private readonly ServicioNotificacionesFalso _notificaciones = new();

    private Estudiante CrearEstudianteActivo()
    {
        var estudiante = Estudiante.Registrar("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(_hash.Hash("Clave123"));
        estudiante.ActivarDirectamente();
        return estudiante;
    }

    private SolicitarRecuperacionCasoUso CrearSolicitarCasoUso() =>
        new(_estudiantes, _docentes, _secretarias, _tokens, _hash, _reloj, _notificaciones);

    private ConfirmarRecuperacionCasoUso CrearConfirmarCasoUso() =>
        new(_tokens, _estudiantes, _docentes, _secretarias, _hash, _reloj);

    [Fact]
    public async Task RF01_solicitar_recuperacion_envia_un_token_al_correo()
    {
        var estudiante = CrearEstudianteActivo();
        _estudiantes.Agregar(estudiante);
        var casoUso = CrearSolicitarCasoUso();

        await casoUso.EjecutarAsync(new SolicitarRecuperacionPeticion("2223010001@untels.edu.pe"));

        Assert.Single(_notificaciones.Enviados);
        Assert.Equal("2223010001@untels.edu.pe", _notificaciones.Enviados[0].Destinatario);
    }

    [Fact]
    public async Task RF01_solicitar_recuperacion_con_correo_inexistente_no_lanza_ni_envia()
    {
        var casoUso = CrearSolicitarCasoUso();

        await casoUso.EjecutarAsync(new SolicitarRecuperacionPeticion("nadie@untels.edu.pe"));

        Assert.Empty(_notificaciones.Enviados);
    }

    [Fact]
    public async Task RF01_confirmar_recuperacion_cambia_la_contrasena()
    {
        var estudiante = CrearEstudianteActivo();
        _estudiantes.Agregar(estudiante);
        var solicitar = CrearSolicitarCasoUso();
        await solicitar.EjecutarAsync(new SolicitarRecuperacionPeticion("2223010001@untels.edu.pe"));

        var cuerpo = _notificaciones.Enviados[0].Cuerpo;
        var tokenCompuesto = cuerpo.Split(": ")[1];

        var confirmar = CrearConfirmarCasoUso();
        await confirmar.EjecutarAsync(new ConfirmarRecuperacionPeticion(tokenCompuesto, "NuevaClave456"));

        var estudianteActualizado = await _estudiantes.BuscarPorCorreoAsync("2223010001@untels.edu.pe");
        Assert.True(_hash.Verificar(estudianteActualizado!.HashContrasena!, "NuevaClave456"));
    }

    [Fact]
    public async Task RF01_confirmar_recuperacion_con_token_invalido_lanza_excepcion()
    {
        var confirmar = CrearConfirmarCasoUso();

        await Assert.ThrowsAsync<ExcepcionDominio>(() =>
            confirmar.EjecutarAsync(new ConfirmarRecuperacionPeticion("no-es-un-token-valido", "NuevaClave456")));
    }

    [Fact]
    public async Task RF01_confirmar_recuperacion_vencido_lanza_excepcion()
    {
        var estudiante = CrearEstudianteActivo();
        _estudiantes.Agregar(estudiante);
        var solicitar = CrearSolicitarCasoUso();
        await solicitar.EjecutarAsync(new SolicitarRecuperacionPeticion("2223010001@untels.edu.pe"));
        var tokenCompuesto = _notificaciones.Enviados[0].Cuerpo.Split(": ")[1];

        _reloj.UtcAhora = _reloj.UtcAhora.AddHours(2);
        var confirmar = CrearConfirmarCasoUso();

        await Assert.ThrowsAsync<ExcepcionDominio>(() =>
            confirmar.EjecutarAsync(new ConfirmarRecuperacionPeticion(tokenCompuesto, "NuevaClave456")));
    }
}
