using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using Xunit;

namespace SIGPPU.Domain.Tests.Identidad;

public class DocenteTests
{
    [Fact]
    public void Registrar_deriva_el_correo_institucional_del_codigo()
    {
        var docente = Docente.Registrar("jperez", "hash", "Juan", "Perez", "Rios");

        Assert.Equal("jperez@untels.edu.pe", docente.Correo.Valor);
        Assert.True(docente.Activo);
    }

    [Fact]
    public void Registrar_sin_codigo_lanza_excepcion()
    {
        Assert.Throws<ExcepcionDominio>(() => Docente.Registrar("", "hash", "Juan", "Perez", "Rios"));
    }

    [Fact]
    public void Cambiar_contrasena_vacia_lanza_excepcion()
    {
        var docente = Docente.Registrar("jperez", "hash", "Juan", "Perez", "Rios");

        Assert.Throws<ExcepcionDominio>(() => docente.CambiarContrasena(" "));
    }
}
