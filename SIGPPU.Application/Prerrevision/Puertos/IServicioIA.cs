namespace SIGPPU.Application.Prerrevision.Puertos;

public record HallazgoIADto(string Ubicacion, string Descripcion, string Severidad);

public interface IServicioIA
{
    Task<IReadOnlyList<HallazgoIADto>> AnalizarAsync(string textoAnonimo, CancellationToken cancelacion = default);
}
