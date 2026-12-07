using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record AdjuntarDocumentoPeticion(ExpedienteId ExpedienteId, TipoDocumento Tipo, Stream Contenido, string NombreOriginal);

public class AdjuntarDocumentoCasoUso(
    IExpedienteRepositorio expedientes,
    IAlmacenArchivos almacen,
    IConsultaConfiguracion configuracion,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(AdjuntarDocumentoPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedientePropioAsync(expedientes, usuarioActual, peticion.ExpedienteId, cancelacion);

        var bytes = await ArchivoSubido.LeerAsync(peticion.Contenido, configuracion, cancelacion);
        FormatoArchivo.ExigirPdf(bytes, peticion.NombreOriginal);
        var huella = HuellaArchivo.CalcularDesde(bytes);

        var clave = $"expedientes/{expediente.Id.Valor}/documentos/{peticion.Tipo}/{Guid.NewGuid():N}.pdf";
        using var memoria = new MemoryStream(bytes);
        await almacen.GuardarAsync(clave, memoria, cancelacion);

        var reemplazado = expediente.AdjuntarDocumento(peticion.Tipo, clave, huella, peticion.NombreOriginal, bytes.LongLength, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);

        await ArchivosReemplazados.EliminarAsync(almacen, reemplazado?.ClaveArchivo, cancelacion);
    }

    internal static async Task<Expediente> ObtenerExpedientePropioAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId id, CancellationToken cancelacion)
    {
        var expediente = await expedientes.BuscarPorIdAsync(id, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");

        if (expediente.EstudianteId != usuarioActual.Id)
        {
            throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
        }

        return expediente;
    }
}
