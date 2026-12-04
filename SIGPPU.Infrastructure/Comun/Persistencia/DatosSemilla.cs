using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Comun.Persistencia;

public static class DatosSemilla
{
    public const string ClaveDesarrollo = "Desarrollo123";

    public static async Task SembrarAsync(SigppuDbContext contexto, IHashContrasenas hashContrasenas)
    {
        var hash = hashContrasenas.Hash(ClaveDesarrollo);

        await ObtenerOCrearEstudianteAsync(contexto, hash, "2223010001", "Ana", "Torres", "Lopez", "Ingenieria de Sistemas", 8, 160);
        await ObtenerOCrearEstudianteAsync(contexto, hash, "2223010002", "Luis", "Garcia", "Diaz", "Ingenieria de Sistemas", 7, 150);

        await ObtenerOCrearSecretariaAsync(contexto, hash, "mmendoza", "Maria Mendoza");
        var docente1 = await ObtenerOCrearDocenteAsync(contexto, hash, "jperez", "Juan", "Perez", "Rios");
        var docente2 = await ObtenerOCrearDocenteAsync(contexto, hash, "mquispe", "Maria", "Quispe", "Vega");
        var docente3 = await ObtenerOCrearDocenteAsync(contexto, hash, "ccastro", "Carlos", "Castro", "Mamani");
        await contexto.SaveChangesAsync();

        if (!await contexto.Comisiones.AnyAsync(c => c.Vigente))
        {
            contexto.Comisiones.Add(Comision.Registrar("2026-II", docente1.Id, [docente1.Id, docente2.Id, docente3.Id]));
        }

        if (!await contexto.GuiasInforme.AnyAsync())
        {
            contexto.GuiasInforme.Add(GuiaInforme.Registrar("01G-2026-UNTELS-R-D-FISC-EPIS", PuntosDeLaGuia(), ReglasDeLaGuia()));
        }

        if (!await contexto.BancosObservaciones.AnyAsync())
        {
            contexto.BancosObservaciones.Add(BancoObservaciones.Registrar(ItemsDelBanco().Select(i => ItemObservacion.Crear(i))));
        }

        if (!await contexto.ParametrosTramite.AnyAsync())
        {
            contexto.ParametrosTramite.Add(ParametrosTramite.Registrar(
                3, 7, 20,
                [TipoDocumento.CartaPresentacion, TipoDocumento.ConstanciaTrabajo, TipoDocumento.ComprobantePago],
                cicloMinimo: 6, creditosMinimos: 141));
        }

        await contexto.SaveChangesAsync();
    }

    private static async Task<Estudiante> ObtenerOCrearEstudianteAsync(
        SigppuDbContext contexto, string hash, string codigo, string nombres, string apellidoPaterno, string apellidoMaterno,
        string carrera, int cicloActual, int creditosAprobados)
    {
        var existente = await contexto.Estudiantes.FirstOrDefaultAsync(e => e.CodigoEstudiante == codigo);
        if (existente is not null)
        {
            return existente;
        }

        var estudiante = Estudiante.Registrar(codigo, nombres, apellidoPaterno, apellidoMaterno, carrera, cicloActual, creditosAprobados);
        estudiante.CrearContrasena(hash);
        estudiante.ActivarDirectamente();
        contexto.Estudiantes.Add(estudiante);
        return estudiante;
    }

    private static async Task<Docente> ObtenerOCrearDocenteAsync(
        SigppuDbContext contexto, string hash, string codigo, string nombres, string apellidoPaterno, string apellidoMaterno)
    {
        var existente = await contexto.Docentes.FirstOrDefaultAsync(d => d.CodigoDocente == codigo);
        if (existente is not null)
        {
            return existente;
        }

        var docente = Docente.Registrar(codigo, hash, nombres, apellidoPaterno, apellidoMaterno);
        contexto.Docentes.Add(docente);
        return docente;
    }

    private static async Task<Secretaria> ObtenerOCrearSecretariaAsync(SigppuDbContext contexto, string hash, string codigo, string nombres)
    {
        var existente = await contexto.Secretarias.FirstOrDefaultAsync(s => s.CodigoSecretaria == codigo);
        if (existente is not null)
        {
            return existente;
        }

        var secretaria = Secretaria.Registrar(codigo, hash, nombres);
        contexto.Secretarias.Add(secretaria);
        return secretaria;
    }

    private static IEnumerable<PuntoEstructura> PuntosDeLaGuia() =>
    [
        PuntoEstructura.Crear("Indices", "Indice, indice de tablas, indice de figuras", 1, true),
        PuntoEstructura.Crear("Introduccion", "Introduccion", 2, true),
        PuntoEstructura.Crear("1", "Capitulo I: Generalidades de la practica", 3, true),
        PuntoEstructura.Crear("2", "Capitulo II: Trabajo desarrollado", 4, true),
        PuntoEstructura.Crear("2.1", "Descripcion del trabajo desarrollado", 5, true),
        PuntoEstructura.Crear("Conclusiones", "Conclusiones", 6, true),
        PuntoEstructura.Crear("Recomendaciones", "Recomendaciones", 7, true),
        PuntoEstructura.Crear("Referencias", "Referencias bibliograficas", 8, true),
        PuntoEstructura.Crear("Evidencias", "Evidencias", 9, true),
        PuntoEstructura.Crear("Anexos", "Anexos", 10, true),
    ];

    private static IEnumerable<ReglaPrerrevision> ReglasDeLaGuia() =>
    [
        ReglaPrerrevision.Crear("PR-01", "Fuente", "{\"nombre\":\"Arial\"}", true),
        ReglaPrerrevision.Crear("PR-02", "TamanoFuente", "{\"puntos\":11}", true),
        ReglaPrerrevision.Crear("PR-03", "Interlineado", "{\"valor\":1.5}", true),
        ReglaPrerrevision.Crear("PR-04", "Alineacion", "{\"valor\":\"Justificado\"}", true),
        ReglaPrerrevision.Crear("PR-05", "ColorFuente", "{\"valor\":\"000000\"}", true),
        ReglaPrerrevision.Crear("PR-06", "Margenes", "{\"cm\":2.54}", true),
        ReglaPrerrevision.Crear("PR-07", "SeccionObligatoria", "{\"seccion\":\"Indices\"}", true),
        ReglaPrerrevision.Crear("PR-08", "SeccionObligatoria", "{\"seccion\":\"Introduccion\"}", true),
        ReglaPrerrevision.Crear("PR-09", "SeccionObligatoria", "{\"seccion\":\"CapituloI\"}", true),
        ReglaPrerrevision.Crear("PR-10", "SeccionObligatoria", "{\"seccion\":\"CapituloII\"}", true),
        ReglaPrerrevision.Crear("PR-11", "SeccionObligatoria", "{\"seccion\":\"ConclusionesRecomendacionesReferenciasEvidenciasAnexos\"}", true),
        ReglaPrerrevision.Crear("PR-12", "OrdenSecciones", "{}", true),
        ReglaPrerrevision.Crear("PR-13", "TituloFigurasArriba", "{}", true),
        ReglaPrerrevision.Crear("PR-14", "SugerenciaIA", "{}", true),
    ];

    private static IEnumerable<string> ItemsDelBanco() =>
    [
        "Formato de fuente incorrecto",
        "Interlineado incorrecto",
        "Margenes incorrectos",
        "Objetivos no medibles",
        "Conclusiones no corresponden a los objetivos",
        "Referencias sin formato APA 7",
        "Falta indice de tablas o figuras",
        "Estructura del capitulo incompleta",
        "Evidencias insuficientes",
        "Introduccion no redactada en tercera persona",
    ];
}
