using System.IO.Compression;
using System.Text;

namespace SIGPPU.Domain.Tramite.ValidacionArchivos;

public sealed class ArchivoNoVacio : EslabonValidacionArchivo
{
    protected override void Verificar(ArchivoRecibido archivo)
    {
        if (archivo.Contenido.Length == 0)
        {
            Rechazar("El archivo está vacío.");
        }
    }
}

// La extension es la primera senal del tipo; el contenido real lo comprueban los eslabones siguientes.
public sealed class ExtensionEsperada(string extension, string mensaje) : EslabonValidacionArchivo
{
    protected override void Verificar(ArchivoRecibido archivo)
    {
        if (!archivo.NombreOriginal.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
        {
            Rechazar(mensaje);
        }
    }
}

// Un PDF declara "%PDF-" al inicio (se tolera basura previa de algunos escaneres).
public sealed class CabeceraPdf : EslabonValidacionArchivo
{
    private const int Ventana = 1024;

    protected override void Verificar(ArchivoRecibido archivo)
    {
        var inicio = Encoding.ASCII.GetString(archivo.Contenido, 0, Math.Min(archivo.Contenido.Length, Ventana));
        if (!inicio.Contains("%PDF-", StringComparison.Ordinal))
        {
            Rechazar("El archivo no es un PDF válido (tiene extensión .pdf pero otro contenido).");
        }
    }
}

// Un PDF completo termina con "%%EOF"; si falta, la descarga o el escaneo quedaron cortados.
public sealed class PdfCompleto : EslabonValidacionArchivo
{
    private const int Ventana = 2048;

    protected override void Verificar(ArchivoRecibido archivo)
    {
        var contenido = archivo.Contenido;
        var desde = Math.Max(0, contenido.Length - Ventana);
        if (!Encoding.ASCII.GetString(contenido, desde, contenido.Length - desde).Contains("%%EOF", StringComparison.Ordinal))
        {
            Rechazar("El PDF está incompleto o dañado; vuelve a generarlo o escanearlo.");
        }
    }
}

// Un .docx es un paquete ZIP; un .doc antiguo renombrado no lo es.
public sealed class ContenedorZip : EslabonValidacionArchivo
{
    protected override void Verificar(ArchivoRecibido archivo)
    {
        var c = archivo.Contenido;
        if (c.Length < 4 || c[0] != 0x50 || c[1] != 0x4B || c[2] != 0x03 || c[3] != 0x04)
        {
            Rechazar("El archivo no es un documento Word .docx válido (si es .doc, guárdalo como .docx).");
        }
    }
}

// Base de los eslabones que leen el paquete Word: un ZIP danado se rechaza con un mensaje claro.
public abstract class EslabonPaqueteWord : EslabonValidacionArchivo
{
    protected const string TipoContenidoDocx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml";

    protected override void Verificar(ArchivoRecibido archivo)
    {
        try
        {
            using var paquete = new ZipArchive(new MemoryStream(archivo.Contenido), ZipArchiveMode.Read);
            VerificarPaquete(paquete);
        }
        catch (InvalidDataException)
        {
            Rechazar("El documento Word está dañado y no se puede abrir.");
        }
    }

    protected abstract void VerificarPaquete(ZipArchive paquete);
}

// El paquete debe tener las partes minimas de un documento de Word.
public sealed class EstructuraWord : EslabonPaqueteWord
{
    protected override void VerificarPaquete(ZipArchive paquete)
    {
        if (paquete.GetEntry("[Content_Types].xml") is null || paquete.GetEntry("word/document.xml") is null)
        {
            Rechazar("El archivo no es un documento Word .docx válido.");
        }
    }
}

// Un documento con macros (.docm renombrado) declara otro tipo de contenido principal.
public sealed class SinMacros : EslabonPaqueteWord
{
    protected override void VerificarPaquete(ZipArchive paquete)
    {
        using var lector = new StreamReader(paquete.GetEntry("[Content_Types].xml")!.Open());
        if (!lector.ReadToEnd().Contains(TipoContenidoDocx, StringComparison.Ordinal))
        {
            Rechazar("El informe no puede contener macros; guárdalo como documento Word .docx.");
        }
    }
}
