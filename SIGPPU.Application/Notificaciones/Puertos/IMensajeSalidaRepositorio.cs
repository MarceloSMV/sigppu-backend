using SIGPPU.Domain.Notificaciones;

namespace SIGPPU.Application.Notificaciones.Puertos;

public interface IMensajeSalidaRepositorio
{
    void Agregar(MensajeSalida mensaje);

    Task<IReadOnlyList<MensajeSalida>> ListarListosParaEnviarAsync(DateTime ahoraUtc, int maximo, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
