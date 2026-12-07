using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// D-28: al reemplazar un archivo del expediente, el anterior se borra del almacenamiento (R2 o local).
// Se ejecuta despues de confirmar la transaccion; si el borrado falla, el tramite no se revierte
// (el archivo huerfano no es visible para nadie porque ya no esta referenciado en la base de datos).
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
