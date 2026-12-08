using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Infrastructure.Prerrevision.IA;

// Falso local: no llama a ningun modelo. En la prerrevision responde "sin hallazgos"; al clasificar el informe responde
// OTRO con un area nueva sugerida, para poder probar el flujo de crear areas sin IA real (cambio #38).
public class ProveedorIASimulado : IProveedorIA
{
    public const string NombreProveedor = "Simulado";

    public string Nombre => NombreProveedor;

    public Task<string> GenerarJsonAsync(string instrucciones, string contenido, CancellationToken cancelacion = default) =>
        Task.FromResult(instrucciones.Contains("{\"respuesta\"", StringComparison.Ordinal)
            ? "{\"respuesta\":\"Respuesta simulada (sin IA real): revisa las preguntas frecuentes o consulta en la Secretaria de la Escuela.\"}"
            : instrucciones.Contains("areaPrincipal", StringComparison.Ordinal)
            ? "{\"justificacion\":\"Clasificacion simulada (sin IA real).\",\"areaPrincipal\":\"OTRO\",\"areaSecundaria\":null," +
              "\"areaNuevaNombre\":\"Inteligencia artificial\",\"areaNuevaDescripcion\":\"Modelos de aprendizaje automatico, " +
              "procesamiento de lenguaje natural y automatizacion con IA.\"}"
            : "{\"hallazgos\":[]}");
}
