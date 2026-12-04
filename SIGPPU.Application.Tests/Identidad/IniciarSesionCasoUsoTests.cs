using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Identidad;
using SIGPPU.Domain.Identidad;
using Xunit;

namespace SIGPPU.Application.Tests.Identidad;

public class IniciarSesionCasoUsoTests
{
    private readonly EstudianteRepositorioFalso _estudiantes = new();
    private readonly DocenteRepositorioFalso _docentes = new();
    private readonly SecretariaRepositorioFalso _secretarias = new();
    private readonly HashContrasenasFalso _hash = new();
    private readonly IniciarSesionCasoUso _casoUso;

    public IniciarSesionCasoUsoTests()
    {
        _casoUso = new IniciarSesionCasoUso(
            _estudiantes, _docentes, _secretarias, new ConsultaConfiguracionFalsa(), _hash, new GeneradorTokenAccesoFalso());
    }

    private Estudiante CrearEstudianteActivo()
    {
        var estudiante = Estudiante.Registrar("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(_hash.Hash("Clave123"));
        estudiante.ActivarDirectamente();
        return estudiante;
    }

    [Fact]
    public async Task RF01_estudiante_con_credenciales_correctas_devuelve_token()
    {
        var estudiante = CrearEstudianteActivo();
        _estudiantes.Agregar(estudiante);

        var respuesta = await _casoUso.EjecutarAsync(new IniciarSesionPeticion("2223010001", "Clave123"));

        Assert.Equal(Rol.Estudiante, respuesta.Rol);
    }

    [Fact]
    public async Task RF01_contrasena_incorrecta_lanza_credenciales_invalidas()
    {
        var estudiante = CrearEstudianteActivo();
        _estudiantes.Agregar(estudiante);

        await Assert.ThrowsAsync<ExcepcionCredencialesInvalidas>(() =>
            _casoUso.EjecutarAsync(new IniciarSesionPeticion("2223010001", "otra-clave")));
    }

    [Fact]
    public async Task RF01_correo_inexistente_lanza_credenciales_invalidas()
    {
        await Assert.ThrowsAsync<ExcepcionCredencialesInvalidas>(() =>
            _casoUso.EjecutarAsync(new IniciarSesionPeticion("nadie", "Clave123")));
    }

    [Fact]
    public async Task RF01_estudiante_pendiente_de_verificacion_lanza_credenciales_invalidas()
    {
        var estudiante = Estudiante.Registrar("2223010002", "Luis", "Garcia", "Diaz", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(_hash.Hash("Clave123"));
        _estudiantes.Agregar(estudiante);

        await Assert.ThrowsAsync<ExcepcionCredencialesInvalidas>(() =>
            _casoUso.EjecutarAsync(new IniciarSesionPeticion("2223010002", "Clave123")));
    }

    [Fact]
    public async Task RF01_docente_que_preside_la_comision_vigente_inicia_sesion_como_presidente()
    {
        var docente = Docente.Registrar("jperez", _hash.Hash("Clave123"), "Juan", "Perez", "Rios");
        _docentes.Agregar(docente);

        var comision = new SIGPPU.Application.Configuracion.Contratos.ComisionVigenteDto(
            new SIGPPU.Domain.Configuracion.ComisionId(Guid.NewGuid()), docente.Id, [docente.Id]);
        var casoUso = new IniciarSesionCasoUso(
            _estudiantes, _docentes, _secretarias, new ConsultaConfiguracionFalsa(comision), _hash, new GeneradorTokenAccesoFalso());

        var respuesta = await casoUso.EjecutarAsync(new IniciarSesionPeticion("jperez", "Clave123"));

        Assert.Equal(Rol.Presidente, respuesta.Rol);
    }

    [Fact]
    public async Task RF01_docente_que_no_preside_inicia_sesion_como_docente()
    {
        var docente = Docente.Registrar("mquispe", _hash.Hash("Clave123"), "Maria", "Quispe", "Vega");
        _docentes.Agregar(docente);

        var respuesta = await _casoUso.EjecutarAsync(new IniciarSesionPeticion("mquispe", "Clave123"));

        Assert.Equal(Rol.Docente, respuesta.Rol);
    }
}
