namespace SIGPPU.Application.Tramite.Puertos;

// Una observacion de la comision para el informe: se comenta en el primer titulo que empiece con alguno de los
// encabezados (sin tildes ni mayusculas); si la seccion no existe, en el primer titulo del informe.
public record ObservacionEnInforme(IReadOnlyList<string> Encabezados, string Punto, IReadOnlyList<string> Lineas);

// Devuelve una copia del informe .docx con cada observacion como comentario de Word. El original no cambia.
public interface IAnotadorObservaciones
{
    byte[] Anotar(Stream contenidoDocx, string encabezadoGeneral, IReadOnlyList<ObservacionEnInforme> observaciones);
}
