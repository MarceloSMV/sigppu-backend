using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Domain.Tramite.Servicios;

namespace SIGPPU.Application.Tramite;

public record CorregirClasificacionPeticion(string AreaPrincipal, string? AreaSecundaria);

public record CrearAreaParaInformePeticion(string Nombre, string? Descripcion);

public record DocenteSugeridoDto(
    Guid DocenteId, string Nombre, IReadOnlyList<string> Areas, string Coincidencia, int ExpedientesActivos, bool Sugerido);

public record SugerenciaDocentesDto(ClasificacionInformeDto? Clasificacion, IReadOnlyList<DocenteSugeridoDto> Docentes);

// Innovacion (cambio #29): la IA solo clasifica el informe en un area del catalogo; el orden de los docentes lo da
// el servicio de dominio OrdenSugerenciaDocentes. El presidente decide (RN-07, regla de oro 7).
internal static class ExpedientePorAsignar
{
    public static async Task<VersionInforme> ObtenerInformeAsync(
        IExpedienteRepositorio expedientes, ExpedienteId expedienteId, CancellationToken cancelacion) =>
        (await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion)).InformeParaAsignacion();
}

public class ClasificarInformeCasoUso(IExpedienteRepositorio expedientes, IServicioClasificacionInforme clasificacion)
{
    public async Task<ClasificacionInformeDto> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var informe = await ExpedientePorAsignar.ObtenerInformeAsync(expedientes, expedienteId, cancelacion);
        return await clasificacion.ClasificarAsync(informe.Id, informe.ClaveArchivo, cancelacion);
    }
}

// El presidente acepta crear el area que sugirio la IA (o una con el nombre que el escriba): se agrega al catalogo y el
// informe queda clasificado en ella, conservando el area secundaria si la habia (cambio #38).
public class CrearAreaYClasificarInformeCasoUso(
    IExpedienteRepositorio expedientes, IGestionAreasEspecializacion gestionAreas, IServicioClasificacionInforme clasificacion)
{
    public async Task<ClasificacionInformeDto> EjecutarAsync(
        ExpedienteId expedienteId, CrearAreaParaInformePeticion peticion, CancellationToken cancelacion = default)
    {
        var informe = await ExpedientePorAsignar.ObtenerInformeAsync(expedientes, expedienteId, cancelacion);
        var area = await gestionAreas.ObtenerOCrearAsync(peticion.Nombre, peticion.Descripcion ?? string.Empty, cancelacion);
        var actual = await clasificacion.ConsultarAsync(informe.Id, cancelacion);
        var secundaria = actual?.AreaSecundaria == area.Codigo ? null : actual?.AreaSecundaria;
        return await clasificacion.CorregirAsync(informe.Id, area.Codigo, secundaria, cancelacion);
    }
}

public class CorregirClasificacionCasoUso(IExpedienteRepositorio expedientes, IServicioClasificacionInforme clasificacion)
{
    public async Task<ClasificacionInformeDto> EjecutarAsync(
        ExpedienteId expedienteId, CorregirClasificacionPeticion peticion, CancellationToken cancelacion = default)
    {
        var informe = await ExpedientePorAsignar.ObtenerInformeAsync(expedientes, expedienteId, cancelacion);
        return await clasificacion.CorregirAsync(informe.Id, peticion.AreaPrincipal, peticion.AreaSecundaria, cancelacion);
    }
}

public class SugerirDocentesCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IServicioClasificacionInforme clasificaciones,
    IConsultaUsuarios usuarios)
{
    public async Task<SugerenciaDocentesDto> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        var clasificacion = expediente.Informe is { } informe
            ? await clasificaciones.ConsultarAsync(informe.Id, cancelacion)
            : null;

        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is null)
        {
            return new SugerenciaDocentesDto(clasificacion, []);
        }

        var todos = await expedientes.ListarTodosAsync(cancelacion);
        var areasPorDocente = (await configuracion.ObtenerAreasDocentesAsync(cancelacion)).ToDictionary(a => a.DocenteId, a => a.Areas);

        var candidatos = new List<CandidatoDocente>();
        foreach (var docenteId in comision.DocentesIds)
        {
            var docente = await usuarios.ObtenerAsync(docenteId, cancelacion);
            candidatos.Add(new CandidatoDocente(
                docenteId, docente?.Nombres ?? "(sin nombre)", areasPorDocente.GetValueOrDefault(docenteId) ?? [],
                CargaDocente.Contar(todos, docenteId)));
        }

        var ordenados = OrdenSugerenciaDocentes.Ordenar(candidatos, clasificacion?.AreaPrincipal, clasificacion?.AreaSecundaria);
        return new SugerenciaDocentesDto(
            clasificacion,
            ordenados.Select((c, i) => new DocenteSugeridoDto(
                    c.Candidato.DocenteId.Valor, c.Candidato.Nombre, c.Candidato.Areas, c.Coincidencia.ToString(),
                    c.Candidato.ExpedientesActivos, Sugerido: i == 0))
                .ToList());
    }
}
