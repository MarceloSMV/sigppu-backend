using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Tramite.Cargas;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record DevolverPorIncompletoPeticion(string Motivo);

public record MemorandumSubido(Stream Contenido, string NombreOriginal);

public class RecibirExpedienteCasoUso(IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        expediente.Recibir(usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

public class DevolverPorIncompletoCasoUso(
    IExpedienteRepositorio expedientes,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, DevolverPorIncompletoPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        expediente.DevolverPorIncompleto(peticion.Motivo, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

// Aceptar = verificar completitud (RF-13) y derivar a la comision (RF-14); la regla vive en Expediente.Aceptar.
// Cambio #59: la Secretaria carga el memorandum de derivacion en PDF; sin el, no se acepta (422). Si la aceptacion
// falla, la carga borra el archivo recien guardado.
public class AceptarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IAlmacenArchivos almacen,
    IConsultaConfiguracion configuracion,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, MemorandumSubido? memorandum, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        if (memorandum is null)
        {
            throw new ExcepcionDominio("Adjunta el memorándum de derivación en PDF.");
        }

        await new CargaMemorandum(almacen, configuracion).CargarAsync(
            expediente.Id, memorandum.Contenido, memorandum.NombreOriginal,
            async archivo =>
            {
                expediente.Aceptar(
                    ArchivoMemorandum.Crear(archivo.Clave, archivo.NombreOriginal, archivo.Huella, archivo.TamanoBytes),
                    usuarioActual.Id, reloj.UtcAhora);
                await expedientes.GuardarCambiosAsync(cancelacion);
                return true;
            },
            cancelacion);
    }
}
