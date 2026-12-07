using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite.ValidacionArchivos;

// Archivo subido tal como llega: contenido completo (ya acotado al tamano maximo) y nombre original.
public sealed record ArchivoRecibido(byte[] Contenido, string NombreOriginal);

// Patron Chain of Responsibility (cambio #36): cada eslabon verifica UNA condicion del archivo. Si no se cumple,
// rechaza con un mensaje para el estudiante (ExcepcionDominio, HTTP 422); si se cumple, lo entrega al siguiente.
// Las cadenas de PDF y de Word se arman combinando eslabones (CadenasValidacionArchivo); agregar una verificacion es
// agregar un eslabon, sin tocar los demas.
public abstract class EslabonValidacionArchivo
{
    private EslabonValidacionArchivo? _siguiente;

    // Devuelve el eslabon recibido para poder encadenar: a.Enlazar(b).Enlazar(c).
    public EslabonValidacionArchivo Enlazar(EslabonValidacionArchivo siguiente)
    {
        _siguiente = siguiente;
        return siguiente;
    }

    public void Validar(ArchivoRecibido archivo)
    {
        Verificar(archivo);
        _siguiente?.Validar(archivo);
    }

    protected abstract void Verificar(ArchivoRecibido archivo);

    protected static void Rechazar(string mensaje) => throw new ExcepcionDominio(mensaje);
}
