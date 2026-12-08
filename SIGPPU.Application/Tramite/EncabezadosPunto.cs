using SIGPPU.Domain.Comun;
using System.Text.RegularExpressions;
using SIGPPU.Application.Configuracion.Contratos;

namespace SIGPPU.Application.Tramite;

// Textos con los que empieza en el informe el titulo de un punto de la guia: "Capitulo I: Generalidades..." ->
// "Capitulo I"; "Alcance y limitaciones" -> "Alcance y limitaciones" (la numeracion "1.2" del titulo del informe se
// ignora al comparar); el codigo si es numerado ("2.1") o una palabra ("Referencias"), porque el titulo del informe
// suele ser mas corto que el de la guia. Lo usan la sugerencia de IA por punto y el informe con observaciones.
// General y Caratula no son una seccion con titulo (cambio #56): no tienen encabezados.
internal static partial class EncabezadosPunto
{
    public static IReadOnlyList<string> De(string codigo, string titulo, RevisionIAPunto revisionIA = RevisionIAPunto.Seccion)
    {
        if (revisionIA != RevisionIAPunto.Seccion)
        {
            return [];
        }

        var encabezados = new List<string>();
        var principal = titulo.Split(':', ',')[0].Trim();
        if (principal.Length > 0)
        {
            encabezados.Add(principal);
        }

        if (CodigoNumerado().IsMatch(codigo) || (CodigoPalabra().IsMatch(codigo) && !encabezados.Contains(codigo, StringComparer.OrdinalIgnoreCase)))
        {
            encabezados.Add(codigo);
        }

        return encabezados;
    }

    public static IReadOnlyList<string> De(PuntoEstructuraDto punto) => De(punto.Codigo, punto.Titulo, punto.RevisionIA);

    [GeneratedRegex(@"^\d+(\.\d+)+$")]
    private static partial Regex CodigoNumerado();

    [GeneratedRegex(@"^[A-Za-z]+$")]
    private static partial Regex CodigoPalabra();
}
