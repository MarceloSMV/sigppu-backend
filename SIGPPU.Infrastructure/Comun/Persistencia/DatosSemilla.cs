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

        // Cuentas de prueba listas para usar. Los practicantes deben existir en el padron simulado de la universidad
        // (SimuladorBaseUniversidad); ciclo y creditos son los de ese padron. Todos los correos de prueba son el correo
        // personal del autor, para que ningun aviso llegue a una persona real (cambio #37).
        await ObtenerOCrearPracticanteAsync(contexto, hash, "1111111111", "marcelo.molinavera2004@gmail.com", 8, 160);
        await ObtenerOCrearPracticanteAsync(contexto, hash, "2222222222", "marcelo.molinavera2004@gmail.com", 7, 150);

        await ObtenerOCrearSecretariaAsync(contexto, hash, "mmendoza", "marcelo.molinavera2004@gmail.com", "Maria Mendoza");
        var docente1 = await ObtenerOCrearDocenteAsync(contexto, hash, "jperez", "marcelo.molinavera2004@gmail.com", "Juan", "Perez", "Rios");
        var docente2 = await ObtenerOCrearDocenteAsync(contexto, hash, "mquispe", "marcelo.molinavera2004@gmail.com", "Maria", "Quispe", "Vega");
        var docente3 = await ObtenerOCrearDocenteAsync(contexto, hash, "ccastro", "marcelo.molinavera2004@gmail.com", "Carlos", "Castro", "Mamani");
        await contexto.SaveChangesAsync();

        if (!await contexto.Comisiones.AnyAsync(c => c.Vigente))
        {
            contexto.Comisiones.Add(Comision.Registrar("2026-II", docente1.Id, [docente1.Id, docente2.Id, docente3.Id]));
        }

        if (!await contexto.AreasEspecializacion.AnyAsync())
        {
            contexto.AreasEspecializacion.AddRange(AreasDeEspecializacion());
        }

        // Areas de ejemplo de los docentes de la comision, para poder probar la sugerencia de docente de inmediato.
        if (!await contexto.PerfilesDocente.AnyAsync())
        {
            contexto.PerfilesDocente.AddRange(
                PerfilConAreas(docente1, "SISTEMAS_INFO", "DESARROLLO"),
                PerfilConAreas(docente2, "DESARROLLO", "DATOS"),
                PerfilConAreas(docente3, "REDES", "INFRAESTRUCTURA"));
        }

        await SembrarDocentesAdicionalesAsync(contexto, hash);

        if (!await contexto.GuiasInforme.AnyAsync())
        {
            contexto.GuiasInforme.Add(GuiaInforme.Registrar("01G-2026-UNTELS-R-D-FISC-EPIS", PuntosDeLaGuia(), ReglasDeLaGuia()));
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

    // Ocho docentes mas de la comision, con sus areas, para probar la sugerencia y el reparto de carga con mas
    // opciones. Se agregan tambien a una base ya sembrada: el docente que falte se crea, se suma a la comision vigente
    // y, si no tiene perfil, recibe sus areas. Mismo correo personal del autor que las demas cuentas de prueba.
    private static readonly (string Codigo, string Nombres, string Paterno, string Materno, string[] Areas)[] DocentesAdicionales =
    [
        ("lflores", "Luis", "Flores", "Huamán", ["SEGURIDAD", "REDES"]),
        ("rtorres", "Rosa", "Torres", "Salazar", ["DATOS", "SISTEMAS_INFO"]),
        ("arojas", "Andrés", "Rojas", "Paredes", ["DESARROLLO"]),
        ("pchavez", "Patricia", "Chávez", "Ramos", ["SISTEMAS_INFO"]),
        ("jgutierrez", "Jorge", "Gutiérrez", "Soto", ["INFRAESTRUCTURA", "SEGURIDAD"]),
        ("evargas", "Elena", "Vargas", "Cárdenas", ["DATOS"]),
        ("dsanchez", "Diego", "Sánchez", "Lozano", ["DESARROLLO", "DATOS"]),
        ("crivera", "Carmen", "Rivera", "Espinoza", ["REDES"]),
    ];

    private static async Task SembrarDocentesAdicionalesAsync(SigppuDbContext contexto, string hash)
    {
        var docentes = new List<(Docente Docente, string[] Areas)>();
        foreach (var (codigo, nombres, paterno, materno, areas) in DocentesAdicionales)
        {
            docentes.Add((await ObtenerOCrearDocenteAsync(contexto, hash, codigo, "marcelo.molinavera2004@gmail.com", nombres, paterno, materno), areas));
        }

        await contexto.SaveChangesAsync();

        var comision = await contexto.Comisiones.Include(c => c.Integrantes).FirstOrDefaultAsync(c => c.Vigente);
        foreach (var (docente, areas) in docentes)
        {
            comision?.AgregarIntegrante(docente.Id);
            if (!await contexto.PerfilesDocente.AnyAsync(p => p.DocenteId == docente.Id))
            {
                contexto.PerfilesDocente.Add(PerfilConAreas(docente, areas));
            }
        }
    }

    private static async Task<Practicante> ObtenerOCrearPracticanteAsync(
        SigppuDbContext contexto, string hash, string codigo, string correo, int ciclo, int creditos)
    {
        var existente = await contexto.Practicantes.FirstOrDefaultAsync(e => e.CodigoEstudiante == codigo);
        if (existente is not null)
        {
            return existente;
        }

        var estudiante = Practicante.Registrar(codigo, correo, ciclo, creditos, DateTime.UtcNow);
        estudiante.CrearContrasena(hash);
        estudiante.ActivarDirectamente();
        contexto.Practicantes.Add(estudiante);
        return estudiante;
    }

    private static async Task<Docente> ObtenerOCrearDocenteAsync(
        SigppuDbContext contexto, string hash, string codigo, string correo, string nombres, string apellidoPaterno, string apellidoMaterno)
    {
        var existente = await contexto.Docentes.FirstOrDefaultAsync(d => d.CodigoDocente == codigo);
        if (existente is not null)
        {
            return existente;
        }

        var docente = Docente.Registrar(codigo, correo, hash, nombres, apellidoPaterno, apellidoMaterno);
        contexto.Docentes.Add(docente);
        return docente;
    }

    private static async Task<Secretaria> ObtenerOCrearSecretariaAsync(SigppuDbContext contexto, string hash, string codigo, string correo, string nombres)
    {
        var existente = await contexto.Secretarias.FirstOrDefaultAsync(s => s.CodigoSecretaria == codigo);
        if (existente is not null)
        {
            return existente;
        }

        var secretaria = Secretaria.Registrar(codigo, correo, hash, nombres);
        contexto.Secretarias.Add(secretaria);
        return secretaria;
    }

    private static PerfilDocente PerfilConAreas(Docente docente, params string[] areas)
    {
        var perfil = PerfilDocente.Crear(docente.Id);
        perfil.DefinirAreas(areas);
        return perfil;
    }

    // Catalogo inicial de areas (editable en la base de datos, sin redeploy).
    private static IEnumerable<AreaEspecializacion> AreasDeEspecializacion() =>
    [
        AreaEspecializacion.Registrar("DESARROLLO", "Desarrollo de software",
            "Analisis, diseno, programacion y pruebas de aplicaciones web, moviles o de escritorio; APIs, integraciones, control de versiones.", 1),
        AreaEspecializacion.Registrar("REDES", "Redes y telecomunicaciones",
            "Diseno, configuracion y administracion de redes LAN/WAN, cableado estructurado, enrutamiento, conmutacion, VLAN, wifi, telefonia IP.", 2),
        AreaEspecializacion.Registrar("INFRAESTRUCTURA", "Infraestructura y soporte TI",
            "Servidores, virtualizacion, nube, sistemas operativos, mantenimiento de equipos, mesa de ayuda y soporte a usuarios.", 3),
        AreaEspecializacion.Registrar("DATOS", "Datos e inteligencia de negocio",
            "Bases de datos, consultas SQL, ETL, reportes, dashboards (Power BI u otros), analisis y ciencia de datos.", 4),
        AreaEspecializacion.Registrar("SEGURIDAD", "Seguridad informatica",
            "Ciberseguridad, gestion de accesos, auditoria de sistemas, politicas de seguridad, respaldo y recuperacion.", 5),
        AreaEspecializacion.Registrar("SISTEMAS_INFO", "Sistemas de informacion / ERP",
            "Implantacion o administracion de ERP y CRM, procesos de negocio, gestion de proyectos de TI.", 6),
        AreaEspecializacion.Registrar(AreaEspecializacion.CodigoOtro, "Otro",
            "Practicas que no encajan en ninguna de las areas anteriores.", 7),
    ];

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
        ReglaPrerrevision.Crear("PR-07", "SeccionObligatoria", "{\"seccion\":\"Indices\",\"nombre\":\"Indices\",\"subtitulos\":[\"indice\",\"indice de tablas\",\"indice de figuras\"]}", true),
        ReglaPrerrevision.Crear("PR-08", "SeccionObligatoria", "{\"seccion\":\"Introduccion\",\"nombre\":\"Introduccion\",\"subtitulos\":[\"introduccion\"]}", true),
        ReglaPrerrevision.Crear("PR-09", "SeccionObligatoria", "{\"seccion\":\"CapituloI\",\"nombre\":\"Capitulo I\",\"subtitulos\":[\"capitulo i\",\"1.1\",\"1.2\",\"1.3\",\"1.4\",\"1.5\"]}", true),
        ReglaPrerrevision.Crear("PR-10", "SeccionObligatoria", "{\"seccion\":\"CapituloII\",\"nombre\":\"Capitulo II\",\"subtitulos\":[\"capitulo ii\",\"2.1\",\"2.1.1\",\"2.1.2\",\"2.1.3\",\"2.1.4\",\"2.1.5\"]}", true),
        ReglaPrerrevision.Crear("PR-11", "SeccionObligatoria", "{\"seccion\":\"ConclusionesRecomendacionesReferenciasEvidenciasAnexos\",\"nombre\":\"Secciones finales\",\"subtitulos\":[\"conclusiones\",\"recomendaciones\",\"referencias\",\"evidencias\",\"anexos\"]}", true),
        ReglaPrerrevision.Crear("PR-12", "OrdenSecciones", "{\"orden\":[\"indice\",\"introduccion\",\"capitulo i\",\"capitulo ii\",\"conclusiones\",\"recomendaciones\",\"referencias\",\"evidencias\",\"anexos\"]}", true),
        ReglaPrerrevision.Crear("PR-13", "TituloFigurasArriba", "{}", true),
        ReglaPrerrevision.Crear("PR-14", "SugerenciaIA", "{}", true),
    ];

}
