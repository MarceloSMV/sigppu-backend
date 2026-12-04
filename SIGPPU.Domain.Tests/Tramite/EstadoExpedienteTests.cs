using SIGPPU.Domain.Tramite;
using SIGPPU.Domain.Tramite.Estados;
using Xunit;

namespace SIGPPU.Domain.Tests.Tramite;

public class EstadoExpedienteTests
{
    private static readonly Dictionary<EstadoExpediente, EstadoExpediente[]> Permitidas = new()
    {
        [EstadoExpediente.Borrador] = [EstadoExpediente.Presentado],
        [EstadoExpediente.Presentado] = [EstadoExpediente.Recibido, EstadoExpediente.Borrador],
        [EstadoExpediente.Recibido] = [EstadoExpediente.Derivado],
        [EstadoExpediente.Derivado] = [EstadoExpediente.Asignado],
        [EstadoExpediente.Asignado] = [EstadoExpediente.EnVerificacionPresidente],
        [EstadoExpediente.EnVerificacionPresidente] =
            [EstadoExpediente.Asignado, EstadoExpediente.Observado, EstadoExpediente.Aprobado],
        [EstadoExpediente.Observado] = [EstadoExpediente.Asignado],
        [EstadoExpediente.Aprobado] = [EstadoExpediente.Concluido],
        [EstadoExpediente.Concluido] = [],
    };

    public static IEnumerable<object[]> TransicionesValidas() =>
        Permitidas.SelectMany(par => par.Value.Select(destino => new object[] { par.Key, destino }));

    [Theory]
    [MemberData(nameof(TransicionesValidas))]
    public void RN13_las_transiciones_de_la_figura_3_son_validas(EstadoExpediente desde, EstadoExpediente hacia)
    {
        EstadoExpedienteFabrica.Obtener(desde).ExigirTransicionValida(hacia);
    }

    public static IEnumerable<object[]> TodosLosEstados() =>
        Enum.GetValues<EstadoExpediente>().Select(e => new object[] { e });

    [Theory]
    [MemberData(nameof(TodosLosEstados))]
    public void RN13_cualquier_transicion_fuera_de_la_figura_3_lanza_excepcion(EstadoExpediente desde)
    {
        var estado = EstadoExpedienteFabrica.Obtener(desde);
        var noPermitidas = Enum.GetValues<EstadoExpediente>().Except(Permitidas[desde]);

        foreach (var destino in noPermitidas)
        {
            Assert.Throws<TransicionNoPermitidaExcepcion>(() => estado.ExigirTransicionValida(destino));
        }
    }
}
