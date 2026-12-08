namespace SIGPPU.Application.Tramite.Puertos;

// Donde va el comentario de una observacion (cambio #56): en el titulo de su seccion, en el comentario general del
// inicio (aspectos generales) o en la caratula (primer parrafo del documento).
public enum UbicacionObservacion
{
    Seccion,
    General,
    Caratula,
}

// Una observacion de la comision para el informe. En una seccion se comenta en el primer titulo que empiece con alguno
// de los encabezados (sin tildes, mayusculas ni numeracion); si la seccion no existe, en el primer titulo del informe.
public record ObservacionEnInforme(
    IReadOnlyList<string> Encabezados, string Punto, IReadOnlyList<string> Lineas,
    UbicacionObservacion Ubicacion = UbicacionObservacion.Seccion);

// Devuelve una copia del informe .docx con cada observacion como comentario de Word. El original no cambia.
public interface IAnotadorObservaciones
{
    byte[] Anotar(Stream contenidoDocx, string encabezadoGeneral, IReadOnlyList<ObservacionEnInforme> observaciones);
}
