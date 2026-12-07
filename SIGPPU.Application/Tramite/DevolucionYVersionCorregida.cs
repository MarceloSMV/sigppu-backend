using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record RegistrarDevolucionPeticion(int? PlazoDiasHabiles);

public class RegistrarDevolucionCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, RegistrarDevolucionPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");

        var dias = peticion.PlazoDiasHabiles ?? parametros.PlazoSubsanacionDiasHabiles;
        var fechaLimite = CalculadoraDiasHabiles.Sumar(reloj.UtcAhora, dias);

        expediente.RegistrarDevolucion(fechaLimite, usuarioActual.Id, reloj.UtcAhora);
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
        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var comision = await ComisionDelTramite.ObtenerAsync(configuracion, cancelacion);
        UsuarioId? docenteAlternativo = docenteAlternativoId is { } idAlternativo ? new UsuarioId(idAlternativo) : null;

        var bytes = await ArchivoSubido.LeerAsync(contenido, configuracion, cancelacion);
        FormatoArchivo.ExigirDocx(bytes, nombreOriginal);
        var huella = HuellaArchivo.CalcularDesde(bytes);

        var clave = $"expedientes/{expediente.Id.Valor}/informe/{Guid.NewGuid():N}.docx";
        using var memoria = new MemoryStream(bytes);
        await almacen.GuardarAsync(clave, memoria, cancelacion);

        var reemplazado = expediente.PresentarVersionCorregida(
            clave, huella, bytes.LongLength, comision, docenteAlternativo, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);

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
