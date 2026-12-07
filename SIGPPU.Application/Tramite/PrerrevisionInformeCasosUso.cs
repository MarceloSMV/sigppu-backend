using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// D-29: el estudiante pide la prerrevision de su informe cuando quiere (en Borrador); el resultado queda guardado
// y es la condicion para poder enviar el expediente a Secretaria.
public class PrerrevisarInformeCasoUso(IExpedienteRepositorio expedientes, IServicioPrerrevision prerrevision, IUsuarioActual usuarioActual)
{
    public async Task<PrerrevisionResumenDto> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var informe = expediente.InformeParaPrerrevision();
        return await prerrevision.PrerrevisarAsync(informe.Id, informe.ClaveArchivo, cancelacion);
    }
}

public class ConsultarPrerrevisionCasoUso(IExpedienteRepositorio expedientes, IServicioPrerrevision prerrevision, IUsuarioActual usuarioActual)
{
    public async Task<PrerrevisionResumenDto?> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var informe = await ObtenerInformeVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        return informe is null ? null : await prerrevision.ConsultarAsync(informe.Id, cancelacion);
    }

    internal static async Task<VersionInforme?> ObtenerInformeVisibleAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId expedienteId, CancellationToken cancelacion) =>
        (await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion)).Informe;
}

public record InformeAnotadoDto(byte[] Contenido, string NombreArchivo);

public class DescargarInformeAnotadoCasoUso(IExpedienteRepositorio expedientes, IServicioPrerrevision prerrevision, IUsuarioActual usuarioActual)
{
    public async Task<InformeAnotadoDto> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var informe = await ConsultarPrerrevisionCasoUso.ObtenerInformeVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente aun no tiene informe.");

        var contenido = await prerrevision.AnotarInformeAsync(informe.Id, informe.ClaveArchivo, cancelacion);
        return new InformeAnotadoDto(contenido, $"informe-entrega-{informe.Numero}-con-comentarios.docx");
    }
}
