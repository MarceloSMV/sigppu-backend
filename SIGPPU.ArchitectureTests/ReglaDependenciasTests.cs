using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace SIGPPU.ArchitectureTests;

public class ReglaDependenciasTests
{
    private const string Domain = "SIGPPU.Domain";
    private const string Application = "SIGPPU.Application";
    private const string Infrastructure = "SIGPPU.Infrastructure";
    private const string Api = "SIGPPU.Api";

    [Fact]
    public void Domain_no_depende_de_ninguna_otra_capa_del_sistema()
    {
        var resultado = Types.InAssembly(Assembly.Load(Domain))
            .Should()
            .NotHaveDependencyOnAny(Application, Infrastructure, Api)
            .GetResult();

        Assert.True(resultado.IsSuccessful, DescribirFallas(resultado));
    }

    [Fact]
    public void Domain_no_depende_de_tecnologias_de_infraestructura()
    {
        var resultado = Types.InAssembly(Assembly.Load(Domain))
            .Should()
            .NotHaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore",
                "Npgsql",
                "AWSSDK",
                "MailKit")
            .GetResult();

        Assert.True(resultado.IsSuccessful, DescribirFallas(resultado));
    }

    [Fact]
    public void Application_no_depende_de_infraestructura_ni_de_api()
    {
        var resultado = Types.InAssembly(Assembly.Load(Application))
            .Should()
            .NotHaveDependencyOnAny(Infrastructure, Api)
            .GetResult();

        Assert.True(resultado.IsSuccessful, DescribirFallas(resultado));
    }

    [Fact]
    public void Application_no_depende_de_tecnologias_de_infraestructura()
    {
        var resultado = Types.InAssembly(Assembly.Load(Application))
            .Should()
            .NotHaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Npgsql",
                "AWSSDK",
                "MailKit")
            .GetResult();

        Assert.True(resultado.IsSuccessful, DescribirFallas(resultado));
    }

    [Fact]
    public void Infrastructure_no_depende_de_api()
    {
        var resultado = Types.InAssembly(Assembly.Load(Infrastructure))
            .Should()
            .NotHaveDependencyOnAny(Api)
            .GetResult();

        Assert.True(resultado.IsSuccessful, DescribirFallas(resultado));
    }

    private static string DescribirFallas(TestResult resultado)
        => resultado.FailingTypeNames is null
            ? string.Empty
            : string.Join(", ", resultado.FailingTypeNames);
}
