using System.Text.RegularExpressions;
using SIGPPU.Application.Configuracion.Contratos;

namespace SIGPPU.Application.Tramite;

// Textos con los que empieza en el informe el titulo de un punto de la guia: "Capitulo I: Generalidades..." ->
// "Capitulo I"; "Indice, indice de tablas..." -> "Indice"; y el codigo si es numerado ("2.1"), porque los subtitulos
// suelen empezar por su numero. Lo usan la sugerencia de IA por punto y el informe con observaciones.
internal static partial class EncabezadosPunto
{
    public static IReadOnlyList<string> De(string codigo, string titulo)
    {
        var encabezados = new List<string>();
        var principal = titulo.Split(':', ',')[0].Trim();
        if (principal.Length > 0)
        {
            encabezados.Add(principal);
        }

        if (CodigoNumerado().IsMatch(codigo))
        {
            encabezados.Add(codigo);
        }

        return encabezados;
    }

    public static IReadOnlyList<string> De(PuntoEstructuraDto punto) => De(punto.Codigo, punto.Titulo);

    [GeneratedRegex(@"^\d+(\.\d+)+$")]
    private static partial Regex CodigoNumerado();
}
