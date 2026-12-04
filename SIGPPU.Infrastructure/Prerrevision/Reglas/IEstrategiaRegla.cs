using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Infrastructure.Prerrevision.Reglas;

internal interface IEstrategiaRegla
{
    string Tipo { get; }

    IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla);
}

internal static class TextoParrafo
{
    public static string Normalizar(Paragraph parrafo) =>
        Quitar(parrafo.InnerText.Trim());

    public static string Quitar(string texto) => texto
        .Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u")
        .Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U")
        .ToLowerInvariant();
}
