using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

internal static class ArchivosReemplazados
{
    public static async Task EliminarAsync(IAlmacenArchivos almacen, string? claveArchivo, CancellationToken cancelacion)
    {
        if (string.IsNullOrWhiteSpace(claveArchivo))
        {
            return;
        }

        try
        {
            await almacen.EliminarAsync(claveArchivo, cancelacion);
        }
        catch (Exception)
        {
        }
    }

    public static async Task EliminarInformeAsync(
        IAlmacenArchivos almacen, IServicioPrerrevision prerrevision, VersionInforme? reemplazado, CancellationToken cancelacion)
    {
        if (reemplazado is null)
        {
            return;
        }

        await EliminarAsync(almacen, reemplazado.ClaveArchivo, cancelacion);

        try
        {
            await prerrevision.DescartarAsync(reemplazado.Id, cancelacion);
        }
        catch (Exception)
        {
        }
    }
}
