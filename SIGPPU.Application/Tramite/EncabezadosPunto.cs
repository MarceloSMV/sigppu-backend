using SIGPPU.Domain.Comun;
using System.Text.RegularExpressions;
using SIGPPU.Application.Configuracion.Contratos;

namespace SIGPPU.Application.Tramite;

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
