using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision;

public class ClasificacionInformeServicio(
    IClasificacionInformeRepositorio clasificaciones,
    IConsultaConfiguracion configuracion,
    IAlmacenArchivos almacen,
    IExtractorTextoAnonimo extractor,
    IAsistenteIA asistenteIA,
    IRelojSistema reloj) : IServicioClasificacionInforme
{
    // Codigo de reserva del catalogo (Configuracion lo siembra); se repite aqui para no depender de sus entidades.
    private const string CodigoOtro = "OTRO";

    // Lo que se envia a la IA: el inicio del informe sin caratula (introduccion, empresa, actividades), anonimizado (RN-16).
    private const int MaximoCaracteres = 6000;

    public async Task<ClasificacionInformeDto> ClasificarAsync(
        VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default)
    {
        var areas = await configuracion.ObtenerAreasEspecializacionAsync(cancelacion);
        if (areas.Count == 0)
        {
            throw new ExcepcionDominio("No hay areas de especializacion configuradas.");
        }

        string texto;
        await using (var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion))
        {
            texto = extractor.ExtraerDespuesDeCaratula(contenido);
        }

        // Sin titulos de nivel 1 no se separa la caratula: no se envia nada a la IA (RN-16, cambio #57).
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ExcepcionDominio(
                "No se encontró dónde termina la carátula del informe (no tiene títulos de nivel 1): por RN-16 no se envía a la IA. Elige el área manualmente.");
        }

        if (texto.Length > MaximoCaracteres)
        {
            texto = texto[..MaximoCaracteres];
        }

        ClasificacionAreaIADto propuesta;
        try
        {
            propuesta = await asistenteIA.ClasificarAreaAsync(
                texto, areas.Select(a => new AreaCatalogoDto(a.Codigo, a.Nombre, a.Descripcion)).ToList(), cancelacion);
        }
        catch (Exception excepcion) when (excepcion is not OperationCanceledException || !cancelacion.IsCancellationRequested)
        {
            throw new ExcepcionServicioNoDisponible(
                "La clasificacion con IA no esta disponible; elige el area manualmente o asigna segun la carga.", excepcion);
        }

        // Salida estandarizada: un codigo que no este en el catalogo se toma como OTRO; nunca se guarda un valor inventado.
        var codigos = areas.Select(a => a.Codigo).ToHashSet();
        var principal = Validar(propuesta.AreaPrincipal, codigos) ?? CodigoOtro;
        var secundaria = Validar(propuesta.AreaSecundaria, codigos);
        if (secundaria == CodigoOtro)
        {
            secundaria = null;
        }

        await clasificaciones.EliminarPorVersionAsync(versionId, cancelacion);
        // Si la IA no encontro un area del catalogo, su propuesta de area nueva queda como sugerencia para el presidente.
        var clasificacion = ClasificacionInforme.DeIA(
            versionId, principal, secundaria, Recortar(propuesta.Justificacion), reloj.UtcAhora,
            Recortar(propuesta.AreaNuevaNombre, 80), Recortar(propuesta.AreaNuevaDescripcion, 300));
        await clasificaciones.AgregarAsync(clasificacion, cancelacion);
        await clasificaciones.GuardarCambiosAsync(cancelacion);

        return ADto(clasificacion);
    }

    public async Task<ClasificacionInformeDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default)
    {
        var clasificacion = await clasificaciones.BuscarPorVersionAsync(versionId, cancelacion);
        return clasificacion is null ? null : ADto(clasificacion);
    }

    public async Task<ClasificacionInformeDto> CorregirAsync(
        VersionInformeId versionId, string areaPrincipal, string? areaSecundaria, CancellationToken cancelacion = default)
    {
        var codigos = (await configuracion.ObtenerAreasEspecializacionAsync(cancelacion)).Select(a => a.Codigo).ToHashSet();
        var principal = Validar(areaPrincipal, codigos) ?? throw new ExcepcionDominio("El area principal no esta en el catalogo.");
        string? secundaria = null;
        if (!string.IsNullOrWhiteSpace(areaSecundaria))
        {
            secundaria = Validar(areaSecundaria, codigos) ?? throw new ExcepcionDominio("El area secundaria no esta en el catalogo.");
        }

        var clasificacion = await clasificaciones.BuscarPorVersionAsync(versionId, cancelacion);
        if (clasificacion is null)
        {
            // El presidente puede clasificar sin IA (por ejemplo, si el servicio no respondio).
            clasificacion = ClasificacionInforme.DeIA(versionId, principal, secundaria, null, reloj.UtcAhora);
            await clasificaciones.AgregarAsync(clasificacion, cancelacion);
        }

        clasificacion.Corregir(principal, secundaria, reloj.UtcAhora);
        await clasificaciones.GuardarCambiosAsync(cancelacion);
        return ADto(clasificacion);
    }

    private static string? Validar(string? codigo, HashSet<string> catalogo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return null;
        }

        var normalizado = codigo.Trim().ToUpperInvariant();
        return catalogo.Contains(normalizado) ? normalizado : null;
    }

    private static string? Recortar(string? texto, int maximo = 600) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim().Length <= maximo ? texto.Trim() : texto.Trim()[..maximo];

    private static ClasificacionInformeDto ADto(ClasificacionInforme c) =>
        new(c.AreaPrincipal, c.AreaSecundaria, c.Justificacion, c.Origen.ToString(), c.AreaPrincipalIA, c.Fecha,
            c.AreaPrincipal == ClasificacionInforme.CodigoOtro ? c.AreaSugeridaNombre : null,
            c.AreaPrincipal == ClasificacionInforme.CodigoOtro ? c.AreaSugeridaDescripcion : null);
}
