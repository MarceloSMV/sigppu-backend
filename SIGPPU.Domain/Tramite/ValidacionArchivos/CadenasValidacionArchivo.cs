namespace SIGPPU.Domain.Tramite.ValidacionArchivos;

// Arma las cadenas de validacion por tipo de archivo del expediente. Los eslabones no guardan estado de la validacion,
// asi que cada cadena se construye una vez y se reutiliza.
public static class CadenasValidacionArchivo
{
    // Documentos del expediente (solicitud, constancia, DNI, voucher): PDF, pueden ser escaneos.
    public static EslabonValidacionArchivo Pdf { get; } = Armar(
        new ArchivoNoVacio(),
        new ExtensionEsperada(".pdf", "Los documentos del expediente deben estar en formato PDF."),
        new CabeceraPdf(),
        new PdfCompleto());

    // Informe de practicas: Word .docx sin macros.
    public static EslabonValidacionArchivo Docx { get; } = Armar(
        new ArchivoNoVacio(),
        new ExtensionEsperada(".docx", "El informe debe estar en formato Word .docx."),
        new ContenedorZip(),
        new EstructuraWord(),
        new SinMacros());

    private static EslabonValidacionArchivo Armar(EslabonValidacionArchivo primero, params EslabonValidacionArchivo[] siguientes)
    {
        var actual = primero;
        foreach (var siguiente in siguientes)
        {
            actual = actual.Enlazar(siguiente);
        }

        return primero;
    }
}
