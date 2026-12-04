using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace SIGPPU.ArchitectureTests;

public class AislamientoContextosTests
{
    private static readonly Dictionary<string, string[]> EntidadesPorContexto = new()
    {
        ["Identidad"] =
        [
            "SIGPPU.Domain.Identidad.Estudiante", "SIGPPU.Domain.Identidad.Docente", "SIGPPU.Domain.Identidad.Secretaria",
            "SIGPPU.Domain.Identidad.TokenRecuperacion",
        ],
        ["Configuracion"] =
        [
            "SIGPPU.Domain.Configuracion.Comision", "SIGPPU.Domain.Configuracion.GuiaInforme",
            "SIGPPU.Domain.Configuracion.BancoObservaciones", "SIGPPU.Domain.Configuracion.ParametrosTramite",
            "SIGPPU.Domain.Configuracion.PuntoEstructura", "SIGPPU.Domain.Configuracion.ReglaPrerrevision",
            "SIGPPU.Domain.Configuracion.ItemObservacion",
        ],
        ["Tramite"] =
        [
            "SIGPPU.Domain.Tramite.Expediente", "SIGPPU.Domain.Tramite.DocumentoExpediente",
            "SIGPPU.Domain.Tramite.VersionInforme", "SIGPPU.Domain.Tramite.RegistroTrazabilidad",
        ],
        ["Prerrevision"] = ["SIGPPU.Domain.Prerrevision.Prerrevision", "SIGPPU.Domain.Prerrevision.Incumplimiento"],
    };

    private static readonly string[] Ensamblados = ["SIGPPU.Domain", "SIGPPU.Application"];

    public static IEnumerable<object[]> ParesDeContextos() =>
        from ensamblado in Ensamblados
        from origen in EntidadesPorContexto.Keys
        from destino in EntidadesPorContexto.Keys
        where origen != destino
        select new object[] { ensamblado, origen, destino };

    [Theory]
    [MemberData(nameof(ParesDeContextos))]
    public void Un_contexto_no_depende_de_las_entidades_de_otro(string ensamblado, string origen, string destino)
    {
        var resultado = Types.InAssembly(Assembly.Load(ensamblado))
            .That().ResideInNamespaceStartingWith($"{ensamblado}.{origen}")
            .And().DoNotResideInNamespace($"{ensamblado}.{origen}.Contratos")
            .And().DoNotResideInNamespace($"{ensamblado}.{origen}.Eventos")
            .Should()
            .NotHaveDependencyOnAny(EntidadesPorContexto[destino])
            .GetResult();

        Assert.True(resultado.IsSuccessful, DescribirFallas(resultado));
    }

    private static string DescribirFallas(TestResult resultado)
        => resultado.FailingTypeNames is null
            ? string.Empty
            : string.Join(", ", resultado.FailingTypeNames);
}
