using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using Xunit;

namespace SIGPPU.Domain.Tests.Identidad;

public class EstudianteTests
{
    private static Estudiante CrearEstudiante() =>
        Estudiante.Registrar("2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);

    [Fact]
    public void Registrar_deriva_el_correo_institucional_del_codigo()
    {
        var estudiante = CrearEstudiante();

        Assert.Equal("2223010001@untels.edu.pe", estudiante.Correo.Valor);
        Assert.Null(estudiante.HashContrasena);
        Assert.Equal(EstadoCuenta.PendienteVerificacion, estudiante.EstadoCuenta);
    }

    [Fact]
    public void Crear_contrasena_dos_veces_lanza_excepcion()
    {
        var estudiante = CrearEstudiante();
        estudiante.CrearContrasena("hash");

        Assert.Throws<ExcepcionDominio>(() => estudiante.CrearContrasena("otro-hash"));
    }

    [Fact]
    public void Verificar_codigo_correcto_activa_la_cuenta()
    {
        var estudiante = CrearEstudiante();
        estudiante.GenerarCodigoVerificacion("hash-123456", DateTime.UtcNow, TimeSpan.FromMinutes(5));

        var resultado = estudiante.VerificarCodigo("123456", (hash, codigo) => hash == $"hash-{codigo}", DateTime.UtcNow);

        Assert.Equal(ResultadoVerificacionCodigo.Correcto, resultado);
        Assert.Equal(EstadoCuenta.Activa, estudiante.EstadoCuenta);
    }

    [Fact]
    public void RN19_tres_fallos_agotan_el_codigo()
    {
        var estudiante = CrearEstudiante();
        estudiante.GenerarCodigoVerificacion("hash-123456", DateTime.UtcNow, TimeSpan.FromMinutes(5));

        estudiante.VerificarCodigo("000000", (_, _) => false, DateTime.UtcNow);
        estudiante.VerificarCodigo("000000", (_, _) => false, DateTime.UtcNow);
        var resultado = estudiante.VerificarCodigo("000000", (_, _) => false, DateTime.UtcNow);

        Assert.Equal(ResultadoVerificacionCodigo.CodigoAgotado, resultado);
    }

    [Fact]
    public void RN19_codigo_vencido_por_tiempo_se_agota()
    {
        var estudiante = CrearEstudiante();
        estudiante.GenerarCodigoVerificacion("hash-123456", DateTime.UtcNow, TimeSpan.FromMinutes(5));

        var resultado = estudiante.VerificarCodigo("123456", (hash, codigo) => hash == $"hash-{codigo}", DateTime.UtcNow.AddMinutes(6));

        Assert.Equal(ResultadoVerificacionCodigo.CodigoVencido, resultado);
        Assert.NotEqual(EstadoCuenta.Activa, estudiante.EstadoCuenta);
    }

    [Fact]
    public void Generar_codigo_de_verificacion_incrementa_la_generacion()
    {
        var estudiante = CrearEstudiante();

        estudiante.GenerarCodigoVerificacion("hash-1", DateTime.UtcNow, TimeSpan.FromMinutes(5));
        estudiante.GenerarCodigoVerificacion("hash-2", DateTime.UtcNow, TimeSpan.FromMinutes(5));

        Assert.Equal(2, estudiante.GeneracionActual());
    }

    [Fact]
    public void Bloquear_y_reactivar_cambian_el_estado_de_cuenta()
    {
        var estudiante = CrearEstudiante();

        estudiante.Bloquear();
        Assert.Equal(EstadoCuenta.Bloqueada, estudiante.EstadoCuenta);

        estudiante.Reactivar();
        Assert.Equal(EstadoCuenta.PendienteVerificacion, estudiante.EstadoCuenta);
    }
}
