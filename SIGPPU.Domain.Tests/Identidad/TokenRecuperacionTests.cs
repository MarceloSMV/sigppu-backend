using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using Xunit;

namespace SIGPPU.Domain.Tests.Identidad;

public class TokenRecuperacionTests
{
    [Fact]
    public void Marcar_usado_despues_del_vencimiento_lanza_excepcion()
    {
        var token = TokenRecuperacion.Generar(UsuarioId.Nuevo(), "hash-token", DateTime.UtcNow.AddMinutes(-1));

        Assert.Throws<ExcepcionDominio>(() => token.MarcarUsado(DateTime.UtcNow));
    }

    [Fact]
    public void Marcar_usado_dos_veces_lanza_excepcion()
    {
        var token = TokenRecuperacion.Generar(UsuarioId.Nuevo(), "hash-token", DateTime.UtcNow.AddMinutes(30));
        token.MarcarUsado(DateTime.UtcNow);

        Assert.Throws<ExcepcionDominio>(() => token.MarcarUsado(DateTime.UtcNow));
    }
}
