using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite.Cargas;

// Archivo ya validado y guardado en el almacenamiento, listo para que el agregado lo registre (RN-12: ruta, nombre,
// tamano y huella SHA-256; el contenido nunca va a la base de datos).
public sealed record ArchivoCargado(string Clave, string NombreOriginal, HuellaArchivo Huella, long TamanoBytes);

// Template Method (cambio #53): toda carga de un archivo del expediente sigue los mismos pasos, en este orden:
// leer respetando el tamano maximo (413) -> validar el formato -> calcular la huella -> crear la clave -> guardar ->
// registrarlo en el agregado. Si el registro falla (regla del negocio, transicion no permitida o error al confirmar),
// el archivo recien guardado se borra para no dejar huerfanos. Cada subclase define solo lo que cambia: como valida el
// formato y donde se guarda (Factory Method: CrearClave).
internal abstract class CargaArchivoExpediente(IAlmacenArchivos almacen, IConsultaConfiguracion configuracion)
{
    public async Task<TResultado> CargarAsync<TResultado>(
        ExpedienteId expedienteId, Stream contenido, string nombreOriginal,
        Func<ArchivoCargado, Task<TResultado>> registrar, CancellationToken cancelacion)
    {
        var bytes = await ArchivoSubido.LeerAsync(contenido, configuracion, cancelacion);
        ValidarFormato(bytes, nombreOriginal);

        var archivo = new ArchivoCargado(
            CrearClave(expedienteId, nombreOriginal), Path.GetFileName(nombreOriginal), HuellaArchivo.CalcularDesde(bytes), bytes.LongLength);
        using (var memoria = new MemoryStream(bytes))
        {
            await almacen.GuardarAsync(archivo.Clave, memoria, cancelacion);
        }

        try
        {
            return await registrar(archivo);
        }
        catch
        {
            await ArchivosReemplazados.EliminarAsync(almacen, archivo.Clave, CancellationToken.None);
            throw;
        }
    }

    // Paso variable: cadena de validacion que corresponde (Chain of Responsibility, cambio #36).
    protected abstract void ValidarFormato(byte[] bytes, string nombreOriginal);

    // Factory Method: cada tipo de archivo decide su clave en el almacenamiento.
    protected abstract string CrearClave(ExpedienteId expedienteId, string nombreOriginal);

    protected static string Carpeta(ExpedienteId expedienteId) => $"expedientes/{expedienteId.Valor}";

    protected static string NombreUnico(string extension) => $"{Guid.NewGuid():N}{extension}";
}

// Documento requerido del expediente (solicitud, constancia legalizada, DNI, voucher; cambio #54): solo PDF.
internal sealed class CargaDocumentoPdf(IAlmacenArchivos almacen, IConsultaConfiguracion configuracion, TipoDocumento tipo)
    : CargaArchivoExpediente(almacen, configuracion)
{
    protected override void ValidarFormato(byte[] bytes, string nombreOriginal) => FormatoArchivo.ExigirPdf(bytes, nombreOriginal);

    protected override string CrearClave(ExpedienteId expedienteId, string nombreOriginal) =>
        $"{Carpeta(expedienteId)}/documentos/{tipo}/{NombreUnico(".pdf")}";
}

// Informe del estudiante (inicial o version corregida): solo Word .docx.
internal sealed class CargaInformeWord(IAlmacenArchivos almacen, IConsultaConfiguracion configuracion)
    : CargaArchivoExpediente(almacen, configuracion)
{
    protected override void ValidarFormato(byte[] bytes, string nombreOriginal) => FormatoArchivo.ExigirDocx(bytes, nombreOriginal);

    protected override string CrearClave(ExpedienteId expedienteId, string nombreOriginal) =>
        $"{Carpeta(expedienteId)}/informe/{NombreUnico(".docx")}";
}

// Memorandum de derivacion de la Secretaria (cambio #59): solo PDF.
internal sealed class CargaMemorandum(IAlmacenArchivos almacen, IConsultaConfiguracion configuracion)
    : CargaArchivoExpediente(almacen, configuracion)
{
    protected override void ValidarFormato(byte[] bytes, string nombreOriginal) => FormatoArchivo.ExigirPdf(bytes, nombreOriginal);

    protected override string CrearClave(ExpedienteId expedienteId, string nombreOriginal) =>
        $"{Carpeta(expedienteId)}/memorandum/{NombreUnico(".pdf")}";
}

// Informe de aprobacion del docente evaluador (cambio #45): PDF o Word, conserva su extension.
internal sealed class CargaInformeDocente(IAlmacenArchivos almacen, IConsultaConfiguracion configuracion)
    : CargaArchivoExpediente(almacen, configuracion)
{
    protected override void ValidarFormato(byte[] bytes, string nombreOriginal) => FormatoArchivo.ExigirPdfOWord(bytes, nombreOriginal);

    protected override string CrearClave(ExpedienteId expedienteId, string nombreOriginal) =>
        $"{Carpeta(expedienteId)}/informe-docente/{NombreUnico(Path.GetExtension(nombreOriginal).ToLowerInvariant())}";
}
