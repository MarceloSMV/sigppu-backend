using System.Reflection;
using Xunit;

namespace SIGPPU.ArchitectureTests;

public class ControladoresDtoTests
{
    [Fact]
    public void Los_controladores_no_exponen_entidades_de_dominio_en_sus_firmas_publicas()
    {
        var ensamblajeApi = Assembly.Load("SIGPPU.Api");
        var ensamblajeDominio = Assembly.Load("SIGPPU.Domain");

        var tiposDominio = ensamblajeDominio.GetTypes()
            .Where(t => t.Namespace is not null && t.Namespace.StartsWith("SIGPPU.Domain"))
            .ToHashSet();

        var controladores = ensamblajeApi.GetTypes()
            .Where(t => t.Namespace is not null && t.Namespace.StartsWith("SIGPPU.Api.Controllers"));

        var infracciones = new List<string>();

        foreach (var controlador in controladores)
        {
            foreach (var metodo in controlador.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                var tipos = metodo.GetParameters().Select(p => p.ParameterType).Append(metodo.ReturnType);

                foreach (var tipo in tipos)
                {
                    foreach (var tipoReal in DesenvolverTipos(tipo))
                    {
                        if (!tipoReal.IsEnum && tiposDominio.Contains(tipoReal))
                        {
                            infracciones.Add($"{controlador.Name}.{metodo.Name} usa {tipoReal.FullName}");
                        }
                    }
                }
            }
        }

        Assert.True(infracciones.Count == 0, string.Join("; ", infracciones));
    }

    private static IEnumerable<Type> DesenvolverTipos(Type tipo)
    {
        if (tipo.IsGenericType)
        {
            foreach (var argumento in tipo.GetGenericArguments())
            {
                foreach (var interno in DesenvolverTipos(argumento))
                {
                    yield return interno;
                }
            }
        }
        else
        {
            yield return tipo;
        }
    }
}
