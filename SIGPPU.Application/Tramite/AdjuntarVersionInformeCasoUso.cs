using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record AdjuntarInformePeticion(ExpedienteId ExpedienteId, Stream Contenido, string NombreOriginal);

public class AdjuntarVersionInformeCasoUso(
    IExpedienteRepositorio expedientes,
    IAlmacenArchivos almacen,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(AdjuntarInformePeticion peticion, CancellationToken cancelacion = default)
    {
        if (!peticion.NombreOriginal.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
        {
            throw new ExcepcionDominio("El informe debe estar en formato .docx.");
        }

        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, peticion.ExpedienteId, cancelacion);

        using var memoria = new MemoryStream();
        await peticion.Contenido.CopyToAsync(memoria, cancelacion);
        var bytes = memoria.ToArray();
        var huella = HuellaArchivo.CalcularDesde(bytes);

        var clave = $"expedientes/{expediente.Id.Valor}/versiones/1/{Guid.NewGuid():N}.docx";
        memoria.Position = 0;
        await almacen.GuardarAsync(clave, memoria, cancelacion);

        expediente.AdjuntarVersionInforme(clave, huella, bytes.LongLength, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}
