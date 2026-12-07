using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion;

public record AreaCatalogoDto(string Codigo, string Nombre, string Descripcion, bool Activa, bool EsOtro);

public record GuardarAreaPeticion(string Nombre, string? Descripcion);

public record CambiarEstadoAreaPeticion(bool Activa);

// Catalogo de areas de especializacion administrado por el presidente de la comision (cambio #38).
internal static class CatalogoAreas
{
    // OTRO siempre al final, para que la lista se lea "areas concretas y, si ninguna, Otro".
    public static IEnumerable<AreaEspecializacion> Ordenar(IEnumerable<AreaEspecializacion> areas) =>
        areas.OrderBy(a => a.EsOtro).ThenBy(a => a.Orden).ThenBy(a => a.Nombre);

    public static AreaCatalogoDto ADto(AreaEspecializacion a) => new(a.Codigo, a.Nombre, a.Descripcion, a.Activa, a.EsOtro);

    public static int SiguienteOrden(IReadOnlyList<AreaEspecializacion> todas) =>
        todas.Where(a => !a.EsOtro).Select(a => a.Orden).DefaultIfEmpty(0).Max() + 1;
}

public class ListarCatalogoAreasCasoUso(IAreaEspecializacionRepositorio areas)
{
    public async Task<IReadOnlyList<AreaCatalogoDto>> EjecutarAsync(CancellationToken cancelacion = default) =>
        CatalogoAreas.Ordenar(await areas.ListarTodasAsync(cancelacion)).Select(CatalogoAreas.ADto).ToList();
}

public class CrearAreaEspecializacionCasoUso(IAreaEspecializacionRepositorio areas)
{
    public async Task<AreaCatalogoDto> EjecutarAsync(GuardarAreaPeticion peticion, CancellationToken cancelacion = default)
    {
        var codigo = AreaEspecializacion.CodigoDesdeNombre(peticion.Nombre ?? string.Empty);
        var existente = await areas.BuscarPorCodigoAsync(codigo, cancelacion);
        if (existente is not null)
        {
            throw new ExcepcionDominio(existente.Activa
                ? $"Ya existe el área \"{existente.Nombre}\"."
                : $"Ya existe el área \"{existente.Nombre}\", pero está desactivada; actívala en lugar de crearla de nuevo.");
        }

        var todas = await areas.ListarTodasAsync(cancelacion);
        var area = AreaEspecializacion.Registrar(codigo, peticion.Nombre!, peticion.Descripcion ?? string.Empty, CatalogoAreas.SiguienteOrden(todas));
        areas.Agregar(area);
        await areas.GuardarCambiosAsync(cancelacion);
        return CatalogoAreas.ADto(area);
    }
}

public class EditarAreaEspecializacionCasoUso(IAreaEspecializacionRepositorio areas)
{
    // El codigo no cambia: docentes e informes ya clasificados lo referencian.
    public async Task<AreaCatalogoDto> EjecutarAsync(string codigo, GuardarAreaPeticion peticion, CancellationToken cancelacion = default)
    {
        var area = await areas.BuscarPorCodigoAsync(AreaEspecializacion.NormalizarCodigo(codigo), cancelacion)
            ?? throw new Comun.Excepciones.ExcepcionRecursoNoEncontrado("El área no existe.");
        area.Editar(peticion.Nombre ?? string.Empty, peticion.Descripcion ?? string.Empty);
        await areas.GuardarCambiosAsync(cancelacion);
        return CatalogoAreas.ADto(area);
    }
}

public class CambiarEstadoAreaEspecializacionCasoUso(IAreaEspecializacionRepositorio areas)
{
    // Desactivar la saca del catalogo vigente (la IA ya no la ofrece y no se puede marcar en docentes nuevos); los
    // docentes que ya la tenian la conservan, por si se reactiva.
    public async Task<AreaCatalogoDto> EjecutarAsync(string codigo, CambiarEstadoAreaPeticion peticion, CancellationToken cancelacion = default)
    {
        var area = await areas.BuscarPorCodigoAsync(AreaEspecializacion.NormalizarCodigo(codigo), cancelacion)
            ?? throw new Comun.Excepciones.ExcepcionRecursoNoEncontrado("El área no existe.");
        if (peticion.Activa)
        {
            area.Reactivar();
        }
        else
        {
            area.Desactivar();
        }

        await areas.GuardarCambiosAsync(cancelacion);
        return CatalogoAreas.ADto(area);
    }
}

public class GestionAreasEspecializacionServicio(IAreaEspecializacionRepositorio areas) : IGestionAreasEspecializacion
{
    public async Task<AreaEspecializacionDto> ObtenerOCrearAsync(string nombre, string descripcion, CancellationToken cancelacion = default)
    {
        var codigo = AreaEspecializacion.CodigoDesdeNombre(nombre ?? string.Empty);
        var area = await areas.BuscarPorCodigoAsync(codigo, cancelacion);
        if (area is null)
        {
            area = AreaEspecializacion.Registrar(
                codigo, nombre!, descripcion ?? string.Empty, CatalogoAreas.SiguienteOrden(await areas.ListarTodasAsync(cancelacion)));
            areas.Agregar(area);
        }
        else if (!area.Activa)
        {
            area.Reactivar();
        }

        await areas.GuardarCambiosAsync(cancelacion);
        return new AreaEspecializacionDto(area.Codigo, area.Nombre, area.Descripcion);
    }
}
