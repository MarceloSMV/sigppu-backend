namespace SIGPPU.Application.Prerrevision.Puertos;

public interface IExtractorTextoAnonimo
{
    string ExtraerDespuesDeCaratula(Stream contenidoDocx);

    // Texto (anonimizado) desde el primer parrafo que inicia con alguno de "inicios" hasta el siguiente que inicia
    // con alguno de "limites". Prefiere los titulos (estilo Heading) para no confundirse con el indice. Vacio si no esta.
    string ExtraerSeccion(Stream contenidoDocx, IReadOnlyList<string> inicios, IReadOnlyList<string> limites, int maximoCaracteres);
}
