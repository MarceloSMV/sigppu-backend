using SIGPPU.Domain.Comun;
using System.Diagnostics;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision;

public class PrerrevisionServicio(
    IPrerrevisionRepositorio prerrevisiones,
    IConsultaConfiguracion configuracion,
    IAlmacenArchivos almacen,
    IEvaluadorReglasDeterministas evaluador,
    IAnotadorInforme anotador,
    IExtractorTextoAnonimo extractor,
    IAsistenteIA asistenteIA,
    IClasificacionInformeRepositorio clasificaciones,
    IRelojSistema reloj) : IServicioPrerrevision
{
    private const string TipoReglaIA = "SugerenciaIA";
    private const int EjemplosPorRegla = 5;

    public async Task<PrerrevisionResumenDto> PrerrevisarAsync(
        VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default)
    {
        var cronometro = Stopwatch.StartNew();
        var inicio = reloj.UtcAhora;
        var (reglasFormato, usarIA) = await ObtenerReglasAsync(cancelacion);

        IReadOnlyList<ReglaEvaluadaDto> evaluadas;
        await using (var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion))
        {
            evaluadas = evaluador.Evaluar(contenido, reglasFormato);
        }

        var incumplimientos = evaluadas.SelectMany(e => e.Incumplimientos).ToList();
        var modalidad = ModalidadPrerrevision.Automatica;
        string? motivoManual = null;

        if (usarIA)
        {
            try
            {
                string texto;
                await using (var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion))
                {
                    texto = extractor.ExtraerDespuesDeCaratula(contenido);
                }

                // Sin un titulo de nivel 1 no se sabe donde termina la caratula: por RN-16 no se envia nada a la IA.
                if (string.IsNullOrWhiteSpace(texto))
                {
                    throw new CaratulaNoUbicadaException();
                }

                // Los items de la guia vigente que revisa la IA (la caratula nunca, RN-16; cambio #56).
                var items = (await configuracion.ObtenerPuntosEstructuraVigentesAsync(cancelacion))
                    .Where(p => p.RevisionIA != RevisionIAPunto.Caratula)
                    .Select(p => p.Titulo)
                    .ToList();
                var hallazgos = await asistenteIA.RevisarContenidoAsync(texto, items, cancelacion);
                incumplimientos.AddRange(hallazgos.Select(h => Incumplimiento.DeIA(
                    Recortar(h.Ubicacion), h.Descripcion, Enum.TryParse<Severidad>(h.Severidad, out var s) ? s : Severidad.Sugerencia)));
            }
            catch (CaratulaNoUbicadaException)
            {
                modalidad = ModalidadPrerrevision.Manual;
                motivoManual = "No se encontró dónde termina la carátula (el informe no tiene títulos de nivel 1); para no " +
                    "enviar datos personales, el informe no se envió a la inteligencia artificial (RN-16). Se evaluaron solo las reglas de formato.";
            }
            catch (Exception)
            {
                modalidad = ModalidadPrerrevision.Manual;
                motivoManual = "El servicio de inteligencia artificial no respondio; se evaluaron solo las reglas de formato (RN-06).";
            }
        }

        // Sin historial (D-28): la nueva prerrevision reemplaza a la anterior del mismo informe.
        await prerrevisiones.EliminarPorVersionAsync(versionId, cancelacion);
        var prerrevision = Domain.Prerrevision.Prerrevision.Crear(
            versionId, modalidad, motivoManual, incumplimientos, inicio, cronometro.ElapsedMilliseconds);
        await prerrevisiones.AgregarAsync(prerrevision, cancelacion);
        await prerrevisiones.GuardarCambiosAsync(cancelacion);

        return Resumir(prerrevision, evaluadas);
    }

    public async Task<PrerrevisionResumenDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default)
    {
        var prerrevision = await prerrevisiones.BuscarPorVersionAsync(versionId, cancelacion);
        if (prerrevision is null)
        {
            return null;
        }

        var (reglasFormato, _) = await ObtenerReglasAsync(cancelacion);
        return Resumir(prerrevision, evaluador.Describir(reglasFormato));
    }

    public async Task<byte[]> AnotarInformeAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default)
    {
        var (reglasFormato, _) = await ObtenerReglasAsync(cancelacion);
        var prerrevision = await prerrevisiones.BuscarPorVersionAsync(versionId, cancelacion);
        var sugerencias = prerrevision?.Incumplimientos
            .Where(i => i.Origen == OrigenIncumplimiento.IA)
            .Select(i => new HallazgoIADto(i.Ubicacion, i.Descripcion, i.Severidad.ToString()))
            .ToList() ?? [];

        await using var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion);
        return anotador.Anotar(contenido, reglasFormato, sugerencias);
    }

    public async Task<string> ExtraerSeccionAsync(
        string claveArchivo, IReadOnlyList<string> inicios, IReadOnlyList<string> limites, int maximoCaracteres,
        CancellationToken cancelacion = default)
    {
        await using var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion);
        return extractor.ExtraerSeccion(contenido, inicios, limites, maximoCaracteres);
    }

    public async Task<string> ExtraerTextoCompletoAsync(string claveArchivo, int maximoCaracteres, CancellationToken cancelacion = default)
    {
        await using var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion);
        var texto = extractor.ExtraerDespuesDeCaratula(contenido);
        return texto.Length <= maximoCaracteres ? texto : texto[..maximoCaracteres];
    }

    public async Task DescartarAsync(VersionInformeId versionId, CancellationToken cancelacion = default)
    {
        // El informe reemplazado se descarta con todo lo que se dedujo de el (prerrevision y clasificacion de area).
        await prerrevisiones.EliminarPorVersionAsync(versionId, cancelacion);
        await clasificaciones.EliminarPorVersionAsync(versionId, cancelacion);
        await prerrevisiones.GuardarCambiosAsync(cancelacion);
    }

    private async Task<(IReadOnlyList<ReglaPrerrevisionDto> Formato, bool UsarIA)> ObtenerReglasAsync(CancellationToken cancelacion)
    {
        var reglas = await configuracion.ObtenerReglasActivasAsync(cancelacion);
        return (reglas.Where(r => r.Tipo != TipoReglaIA).OrderBy(r => r.Codigo).ToList(), reglas.Any(r => r.Tipo == TipoReglaIA));
    }

    private static PrerrevisionResumenDto Resumir(Domain.Prerrevision.Prerrevision prerrevision, IReadOnlyList<ReglaEvaluadaDto> reglas)
    {
        var filas = reglas.Select(regla =>
        {
            var propios = prerrevision.Incumplimientos.Where(i => i.ReglaId == regla.Regla.Id).ToList();
            return new ReglaResultadoDto(
                regla.Regla.Codigo,
                regla.Descripcion,
                regla.Evaluable,
                regla.Evaluable && propios.Count == 0,
                propios.Count == 0 ? null : propios.Min(i => i.Severidad),
                propios.Count,
                propios.Take(EjemplosPorRegla).Select(i => $"{i.Ubicacion}: {i.Descripcion}").ToList());
        }).ToList();

        var evaluables = filas.Where(f => f.Evaluable).ToList();
        var sugerencias = prerrevision.Incumplimientos
            .Where(i => i.Origen == OrigenIncumplimiento.IA)
            .Select(i => new IncumplimientoDto(i.Origen.ToString(), i.Ubicacion, i.Descripcion, i.Severidad))
            .ToList();

        return new PrerrevisionResumenDto(
            prerrevision.Modalidad,
            prerrevision.MotivoManual,
            prerrevision.FechaInicio,
            evaluables.All(f => f.Cumple),
            evaluables.Count(f => f.Cumple),
            evaluables.Count,
            filas,
            sugerencias);
    }

    private static string Recortar(string texto) => texto.Length <= 200 ? texto : texto[..197] + "...";
}

// El informe no permite separar la caratula del resto (RN-16, cambio #57).
internal sealed class CaratulaNoUbicadaException() : Exception("No se encontro el fin de la caratula.");
