using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class RetirarDocumentoCasoUso(IExpedienteRepositorio expedientes, IAlmacenArchivos almacen, IUsuarioActual usuarioActual)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, DocumentoExpedienteId documentoId, CancellationToken cancelacion = default)
    {
        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var documento = expediente.Documentos.FirstOrDefault(d => d.Id == documentoId);
        expediente.RetirarDocumento(documentoId);
        await expedientes.GuardarCambiosAsync(cancelacion);

        if (documento is not null)
        {
            await almacen.EliminarAsync(documento.ClaveArchivo, cancelacion);
        }
    }
}
