using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite.ValidacionArchivos;

namespace SIGPPU.Domain.Tramite;

// Reglas de formato de los archivos del expediente: los documentos (solicitud, constancia, DNI, voucher) van en PDF (pueden
// ser escaneos) y el informe en Word .docx. Se revisa el contenido, no solo la extension. Fachada sobre las cadenas
// de validacion (Chain of Responsibility, cambio #36); el tamano maximo se controla antes, al leer el archivo.
public static class FormatoArchivo
{
    public static void ExigirPdf(byte[] contenido, string nombreOriginal) =>
        CadenasValidacionArchivo.Pdf.Validar(new ArchivoRecibido(contenido, nombreOriginal));

    public static void ExigirDocx(byte[] contenido, string nombreOriginal) =>
        CadenasValidacionArchivo.Docx.Validar(new ArchivoRecibido(contenido, nombreOriginal));

    // Informe de aprobacion del docente (cambio #45): PDF o Word .docx, segun su extension.
    public static void ExigirPdfOWord(byte[] contenido, string nombreOriginal)
    {
        if (nombreOriginal.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            ExigirPdf(contenido, nombreOriginal);
        }
        else if (nombreOriginal.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
        {
            ExigirDocx(contenido, nombreOriginal);
        }
        else
        {
            throw new ExcepcionDominio("El informe del docente debe estar en PDF o en Word .docx.");
        }
    }
}
