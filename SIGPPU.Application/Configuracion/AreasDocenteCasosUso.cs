using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Configuracion;

public record DocenteComisionDto(Guid Id, string Nombre, string? Codigo, IReadOnlyList<string> Areas);

public record DefinirAreasDocentePeticion(IReadOnlyList<string> Areas);

// Docentes evaluadores de la comision vigente con sus areas de especializacion (pantalla del presidente, cambio #38).
public class ConsultarDocentesComisionCasoUso(
    IConsultaConfiguracion configuracion, IPerfilDocenteRepositorio perfiles, IConsultaUsuarios usuarios)
{
    public async Task<IReadOnlyList<DocenteComisionDto>> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is null)
        {
            return [];
        }

        var areasPorDocente = (await perfiles.ListarAsync(cancelacion)).ToDictionary(p => p.DocenteId, p => p.Areas);
        var resultado = new List<DocenteComisionDto>();
        foreach (var docenteId in comision.DocentesIds)
        {
            var docente = await usuarios.ObtenerAsync(docenteId, cancelacion);
            resultado.Add(new DocenteComisionDto(
                docenteId.Valor, docente?.Nombres ?? "(sin nombre)", docente?.Codigo,
                areasPorDocente.GetValueOrDefault(docenteId) ?? []));
        }

        return resultado.OrderBy(d => d.Nombre).ToList();
    }
}

// El presidente marca las areas de un docente de la comision; solo se aceptan codigos del catalogo vigente (cambio #38).
public class DefinirAreasDocenteCasoUso(
    IConsultaConfiguracion configuracion, IAreaEspecializacionRepositorio areas, IPerfilDocenteRepositorio perfiles)
{
    public async Task EjecutarAsync(UsuarioId docenteId, DefinirAreasDocentePeticion peticion, CancellationToken cancelacion = default)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is null || !comision.DocentesIds.Contains(docenteId))
        {
            throw new ExcepcionRecursoNoEncontrado("El docente no integra la comision vigente.");
        }

        var catalogo = (await areas.ListarActivasAsync(cancelacion)).Select(a => a.Codigo).ToHashSet();
        var desconocidas = (peticion.Areas ?? [])
            .Select(AreaEspecializacion.NormalizarCodigo)
            .Where(c => !catalogo.Contains(c))
            .ToList();
        if (desconocidas.Count > 0)
        {
            throw new ExcepcionDominio($"Area(s) no reconocida(s): {string.Join(", ", desconocidas)}.");
        }

        var perfil = await perfiles.BuscarPorDocenteAsync(docenteId, cancelacion);
        if (perfil is null)
        {
            perfil = PerfilDocente.Crear(docenteId);
            await perfiles.AgregarAsync(perfil, cancelacion);
        }

        // Las areas desactivadas no se muestran en pantalla; si el docente ya las tenia se conservan (cambio #38).
        var desactivadas = (await areas.ListarTodasAsync(cancelacion)).Where(a => !a.Activa).Select(a => a.Codigo).ToHashSet();
        var conservadas = perfil.Areas.Where(desactivadas.Contains);
        perfil.DefinirAreas((peticion.Areas ?? []).Concat(conservadas).Distinct());
        await perfiles.GuardarCambiosAsync(cancelacion);
    }
}
