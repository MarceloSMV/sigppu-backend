namespace SIGPPU.Application.Tramite.Puertos;

public enum UbicacionObservacion
{
    Seccion,
    General,
    Caratula,
}

public record ObservacionEnInforme(
    IReadOnlyList<string> Encabezados, string Punto, IReadOnlyList<string> Lineas,
    UbicacionObservacion Ubicacion = UbicacionObservacion.Seccion);

public interface IAnotadorObservaciones
{
    byte[] Anotar(Stream contenidoDocx, string encabezadoGeneral, IReadOnlyList<ObservacionEnInforme> observaciones);
}
