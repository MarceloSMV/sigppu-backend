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

// Servicio de dominio (cambio #29): regla determinista del ranking. 2 puntos si el docente tiene el area principal,
// 1 si solo la secundaria, 0 si ninguna; a igual puntaje gana el de menor carga y luego el orden alfabetico. Un docente
// con ambas areas no suma 3: lo que importa es la principal, asi la carga sigue repartiendose. Sin clasificacion, el
// orden es solo por carga. La IA solo clasifica; el presidente decide (RN-07, regla de oro 7).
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
