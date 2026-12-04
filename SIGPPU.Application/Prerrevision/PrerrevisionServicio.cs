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
    IExtractorTextoAnonimo extractor,
    IServicioIA servicioIA,
    IRelojSistema reloj) : IServicioPrerrevision
{
    private const string TipoReglaIA = "SugerenciaIA";

    public async Task<PrerrevisionResumenDto> PrerrevisarAsync(
        VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default)
    {
        var cronometro = Stopwatch.StartNew();
        var reglas = await configuracion.ObtenerReglasActivasAsync(cancelacion);
        var reglasDeterministas = reglas.Where(r => r.Tipo != TipoReglaIA).ToList();
        var reglaIA = reglas.FirstOrDefault(r => r.Tipo == TipoReglaIA);

        var incumplimientos = new List<Domain.Prerrevision.Incumplimiento>();

        using (var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion))
        {
            incumplimientos.AddRange(evaluador.Evaluar(contenido, reglasDeterministas));
        }

        var modalidad = ModalidadPrerrevision.Automatica;
        string? motivoManual = null;

        if (reglaIA is not null)
        {
            try
            {
                string texto;
                using (var contenido = await almacen.AbrirAsync(claveArchivo, cancelacion))
                {
                    texto = extractor.ExtraerDespuesDeCaratula(contenido);
                }

                var hallazgos = await servicioIA.AnalizarAsync(texto, cancelacion);
                incumplimientos.AddRange(hallazgos.Select(h => Domain.Prerrevision.Incumplimiento.DeIA(
                    h.Ubicacion, h.Descripcion, Enum.Parse<Severidad>(h.Severidad))));
            }
            catch (Exception)
            {
                modalidad = ModalidadPrerrevision.Manual;
                motivoManual = "El servicio de inteligencia artificial no respondio; se registraron solo las reglas deterministas (RN-06).";
            }
        }

        cronometro.Stop();

        var existente = await prerrevisiones.BuscarPorVersionAsync(versionId, cancelacion);
        if (existente is null)
        {
            var prerrevision = Domain.Prerrevision.Prerrevision.Crear(
                versionId, modalidad, motivoManual, incumplimientos, reloj.UtcAhora, cronometro.ElapsedMilliseconds);
            await prerrevisiones.AgregarAsync(prerrevision, cancelacion);
        }

        await prerrevisiones.GuardarCambiosAsync(cancelacion);

        return new PrerrevisionResumenDto(
            modalidad,
            motivoManual,
            incumplimientos.Select(i => new IncumplimientoDto(i.Origen.ToString(), i.Ubicacion, i.Descripcion, i.Severidad)).ToList());
    }

    public async Task<PrerrevisionResumenDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default)
    {
        var prerrevision = await prerrevisiones.BuscarPorVersionAsync(versionId, cancelacion);
        if (prerrevision is null)
        {
            return null;
        }

        return new PrerrevisionResumenDto(
            prerrevision.Modalidad,
            prerrevision.MotivoManual,
            prerrevision.Incumplimientos
                .Select(i => new IncumplimientoDto(i.Origen.ToString(), i.Ubicacion, i.Descripcion, i.Severidad))
                .ToList());
    }
}
