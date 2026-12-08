using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

using SIGPPU.Application.Tramite.Cargas;

namespace SIGPPU.Application.Tramite;

// RF-20: la Secretaria notifica la devolucion con observaciones. Sin plazo de subsanacion (cambio #52).
public class RegistrarDevolucionCasoUso(
    IExpedienteRepositorio expedientes,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        expediente.RegistrarDevolucion(usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

public class PresentarVersionCorregidaCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IAlmacenArchivos almacen,
    IServicioPrerrevision prerrevision,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(
        ExpedienteId expedienteId, Stream contenido, string nombreOriginal, Guid? docenteAlternativoId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerDelEstudianteAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        expediente.ExigirVersionCorregidaAdmitida();

        var comision = await ComisionDelTramite.ObtenerAsync(configuracion, cancelacion);
        UsuarioId? docenteAlternativo = docenteAlternativoId is { } idAlternativo ? new UsuarioId(idAlternativo) : null;

        var reemplazado = await new CargaInformeWord(almacen, configuracion).CargarAsync(
            expediente.Id, contenido, nombreOriginal,
            async archivo =>
            {
                var anterior = expediente.PresentarVersionCorregida(
                    archivo.Clave, archivo.Huella, archivo.TamanoBytes, comision, docenteAlternativo, usuarioActual.Id, reloj.UtcAhora);
                await expedientes.GuardarCambiosAsync(cancelacion);
                return anterior;
            },
            cancelacion);

        await ArchivosReemplazados.EliminarInformeAsync(almacen, prerrevision, reemplazado, cancelacion);

        try
        {
            var ultimaVersion = expediente.Informe!;
            await prerrevision.PrerrevisarAsync(ultimaVersion.Id, ultimaVersion.ClaveArchivo, cancelacion);
        }
        catch (Exception)
        {
            // RN-05: la prerrevision nunca bloquea ni revierte la presentacion de la version corregida.
        }
    }
}
