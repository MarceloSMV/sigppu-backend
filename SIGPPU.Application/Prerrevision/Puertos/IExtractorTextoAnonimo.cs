namespace SIGPPU.Application.Prerrevision.Puertos;

public interface IExtractorTextoAnonimo
{
    string ExtraerDespuesDeCaratula(Stream contenidoDocx);

    string ExtraerSeccion(Stream contenidoDocx, IReadOnlyList<string> inicios, IReadOnlyList<string> limites, int maximoCaracteres);
}
