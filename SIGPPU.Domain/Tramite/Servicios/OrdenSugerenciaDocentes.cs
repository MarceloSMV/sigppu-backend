using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Servicios;

public sealed record CandidatoDocente(UsuarioId DocenteId, string Nombre, IReadOnlyList<string> Areas, int ExpedientesActivos);

public enum CoincidenciaArea
{
    SinClasificar,
    Ninguna,
    Secundaria,
    Principal,
}

public static class OrdenSugerenciaDocentes
{
    public static IReadOnlyList<(CandidatoDocente Candidato, CoincidenciaArea Coincidencia)> Ordenar(
        IEnumerable<CandidatoDocente> candidatos, string? areaPrincipal, string? areaSecundaria)
    {
        CoincidenciaArea Evaluar(CandidatoDocente c) =>
            areaPrincipal is null ? CoincidenciaArea.SinClasificar
            : c.Areas.Contains(areaPrincipal) ? CoincidenciaArea.Principal
            : areaSecundaria is not null && c.Areas.Contains(areaSecundaria) ? CoincidenciaArea.Secundaria
            : CoincidenciaArea.Ninguna;

        static int Puntaje(CoincidenciaArea coincidencia) => coincidencia switch
        {
            CoincidenciaArea.Principal => 2,
            CoincidenciaArea.Secundaria => 1,
            _ => 0,
        };

        return candidatos
            .Select(c => (Candidato: c, Coincidencia: Evaluar(c)))
            .OrderByDescending(x => Puntaje(x.Coincidencia))
            .ThenBy(x => x.Candidato.ExpedientesActivos)
            .ThenBy(x => x.Candidato.Nombre, StringComparer.CurrentCulture)
            .ToList();
    }
}
