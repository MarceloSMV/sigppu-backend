using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace SIGPPU.Api.IntegrationTests;

public class FabricaPruebas : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuracion) =>
        {
            var configuracionPrevia = configuracion.Build();
            var cadenaBase = configuracionPrevia.GetConnectionString("Sigppu") ?? string.Empty;
            var cadenaPrueba = Regex.Replace(cadenaBase, "Database=[^;]+", "Database=sigppu_test");

            configuracion.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Sigppu"] = cadenaPrueba,
            });
        });
    }
}
