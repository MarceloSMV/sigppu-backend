using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace SIGPPU.ArchitectureTests;

// Vigila la remediacion DDD (cambios #31, #33 y #34): los casos de uso orquestan; las reglas viven en el dominio,
// el comportamiento por estado en las clases de estado y las reacciones (correo, trazabilidad) en observadores.
public class PatronesDominioTests
{
    private static readonly Assembly Application = Assembly.Load("SIGPPU.Application");
    private static readonly Assembly Domain = Assembly.Load("SIGPPU.Domain");

    [Fact]
    public void Los_casos_de_uso_del_tramite_no_envian_correos_directamente()
    {
        var resultado = Types.InAssembly(Application)
            .That().ResideInNamespace("SIGPPU.Application.Tramite")
            .And().DoNotResideInNamespace("SIGPPU.Application.Tramite.Observadores")
            .And().HaveNameEndingWith("CasoUso")
            .ShouldNot().HaveDependencyOn("SIGPPU.Application.Comun.Puertos.IServicioNotificaciones")
            .GetResult();

        Assert.True(resultado.IsSuccessful, string.Join(", ", resultado.FailingTypeNames ?? []));
    }

    [Fact]
    public void Solo_las_clases_de_estado_implementan_el_patron_State()
    {
        var resultado = Types.InAssembly(Domain)
            .That().ImplementInterface(typeof(SIGPPU.Domain.Tramite.Estados.IEstadoExpediente))
            .Should().ResideInNamespace("SIGPPU.Domain.Tramite.Estados")
            .And().HaveNameStartingWith("Estado")
            .GetResult();

        Assert.True(resultado.IsSuccessful, string.Join(", ", resultado.FailingTypeNames ?? []));
    }

    [Fact]
    public void Cada_estado_del_enum_tiene_su_clase_de_estado()
    {
        foreach (var estado in Enum.GetValues<SIGPPU.Domain.Tramite.EstadoExpediente>())
        {
            var clase = SIGPPU.Domain.Tramite.Estados.EstadoExpedienteFabrica.Obtener(estado);
            Assert.Equal(estado, clase.Nombre);
        }
    }
}
