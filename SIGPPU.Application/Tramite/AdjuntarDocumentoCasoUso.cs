using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

using SIGPPU.Application.Tramite.Cargas;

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
        var expediente = await AccesoExpediente.ObtenerDelEstudianteAsync(expedientes, usuarioActual, peticion.ExpedienteId, cancelacion);

        var reemplazado = await new CargaDocumentoPdf(almacen, configuracion, peticion.Tipo).CargarAsync(
            expediente.Id, peticion.Contenido, peticion.NombreOriginal,
            async archivo =>
            {
                var anterior = expediente.AdjuntarDocumento(
                    peticion.Tipo, archivo.Clave, archivo.Huella, archivo.NombreOriginal, archivo.TamanoBytes, reloj.UtcAhora);
                await expedientes.GuardarCambiosAsync(cancelacion);
                return anterior;
            },
            cancelacion);

        await ArchivosReemplazados.EliminarAsync(almacen, reemplazado?.ClaveArchivo, cancelacion);
    }
}
