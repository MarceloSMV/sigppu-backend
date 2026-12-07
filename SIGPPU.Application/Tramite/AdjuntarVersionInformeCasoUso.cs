using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record AdjuntarInformePeticion(ExpedienteId ExpedienteId, Stream Contenido, string NombreOriginal);

public class AdjuntarVersionInformeCasoUso(
    IExpedienteRepositorio expedientes,
    IAlmacenArchivos almacen,
    IConsultaConfiguracion configuracion,
    IServicioPrerrevision prerrevision,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(AdjuntarInformePeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, peticion.ExpedienteId, cancelacion);

        var bytes = await ArchivoSubido.LeerAsync(peticion.Contenido, configuracion, cancelacion);
        FormatoArchivo.ExigirDocx(bytes, peticion.NombreOriginal);
        var huella = HuellaArchivo.CalcularDesde(bytes);

        var clave = $"expedientes/{expediente.Id.Valor}/informe/{Guid.NewGuid():N}.docx";
        using var memoria = new MemoryStream(bytes);
        await almacen.GuardarAsync(clave, memoria, cancelacion);

        var reemplazado = expediente.AdjuntarVersionInforme(clave, huella, bytes.LongLength, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);

        await ArchivosReemplazados.EliminarInformeAsync(almacen, prerrevision, reemplazado, cancelacion);
    }
}
