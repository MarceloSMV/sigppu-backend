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
    IConsultaUsuarios usuarios,
    IServicioNotificaciones notificaciones,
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

        var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
        await NotificacionesTramite.EnviarSinBloquear(
            notificaciones, estudiante?.Correo, "SIGPPU: devolucion con observaciones",
            $"Tu informe fue devuelto con observaciones. Fecha limite referencial para subsanar: {fechaLimite:dd/MM/yyyy}.",
            cancelacion);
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
        if (!nombreOriginal.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
        {
            throw new ExcepcionDominio("El informe debe estar en formato .docx.");
        }

        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay una comision vigente configurada.");
        var docenteAnterior = expediente.DocenteAsignadoId
            ?? throw new ExcepcionDominio("El expediente no tiene un docente asignado.");

        UsuarioId docenteFinal;
        string? motivo = null;
        if (comision.DocentesIds.Contains(docenteAnterior))
        {
            docenteFinal = docenteAnterior;
        }
        else if (docenteAlternativoId is { } idAlternativo)
        {
            docenteFinal = new UsuarioId(idAlternativo);
            motivo = "El docente anterior ya no integra la comision vigente (RN-08).";
        }
        else
        {
            throw new ExcepcionDominio(
                "El docente anterior ya no integra la comision vigente; el presidente debe asignar otro (RN-08).");
        }

        using var memoria = new MemoryStream();
        await contenido.CopyToAsync(memoria, cancelacion);
        var bytes = memoria.ToArray();
        var huella = HuellaArchivo.CalcularDesde(bytes);

        var numero = expediente.Versiones.Count + 1;
        var clave = $"expedientes/{expediente.Id.Valor}/versiones/{numero}/{Guid.NewGuid():N}.docx";
        memoria.Position = 0;
        await almacen.GuardarAsync(clave, memoria, cancelacion);

        expediente.PresentarVersionCorregida(clave, huella, bytes.LongLength, docenteFinal, usuarioActual.Id, reloj.UtcAhora, motivo);
        await expedientes.GuardarCambiosAsync(cancelacion);

        try
        {
            var ultimaVersion = expediente.Versiones[^1];
            await prerrevision.PrerrevisarAsync(ultimaVersion.Id, ultimaVersion.ClaveArchivo, cancelacion);
        }
        catch (Exception)
        {
            // RN-05: la prerrevision nunca bloquea ni revierte la presentacion de la version corregida.
        }
    }
}
