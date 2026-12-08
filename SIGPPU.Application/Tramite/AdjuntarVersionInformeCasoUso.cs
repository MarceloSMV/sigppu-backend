using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

using SIGPPU.Application.Tramite.Cargas;

namespace SIGPPU.Application.Tramite;

public record AdjuntarInformePeticion(ExpedienteId ExpedienteId, Stream Contenido, string NombreOriginal);

public class AdjuntarVersionInformeCasoUso(
    IExpedienteRepositorio expedientes,
    IAlmacenArchivos almacen,
    IConsultaConfiguracion configuracion,
    IServicioPrerrevision prerrevision,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(AdjuntarInformePeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerDelEstudianteAsync(expedientes, usuarioActual, peticion.ExpedienteId, cancelacion);

        var reemplazado = await new CargaInformeWord(almacen, configuracion).CargarAsync(
            expediente.Id, peticion.Contenido, peticion.NombreOriginal,
            async archivo =>
            {
                var anterior = expediente.AdjuntarVersionInforme(archivo.Clave, archivo.Huella, archivo.TamanoBytes, reloj.UtcAhora);
                await expedientes.GuardarCambiosAsync(cancelacion);
                return anterior;
            },
            cancelacion);

        await ArchivosReemplazados.EliminarInformeAsync(almacen, prerrevision, reemplazado, cancelacion);
    }
}
