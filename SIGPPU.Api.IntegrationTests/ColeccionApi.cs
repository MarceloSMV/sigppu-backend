using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[CollectionDefinition(Nombre)]
public class ColeccionApi : ICollectionFixture<FabricaPruebas>
{
    public const string Nombre = "Api";
}
