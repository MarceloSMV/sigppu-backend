using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class RegistrarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task<ExpedienteId> EjecutarAsync(RegistrarExpedientePeticion peticion, CancellationToken cancelacion = default)
    {
        var activo = await expedientes.BuscarActivoDelEstudianteAsync(usuarioActual.Id, cancelacion);
        if (activo is not null)
        {
            throw new ExcepcionDominio("Ya tiene un expediente en tramite (RN-04).");
        }

        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");

        var periodo = new PeriodoPractica(peticion.PracticaInicio, peticion.PracticaFin);
        var expediente = Expediente.Registrar(
            usuarioActual.Id,
            peticion.EmpresaNombre,
            peticion.EmpresaRuc,
            periodo,
            parametros.DuracionMinimaMeses,
            reloj.UtcAhora);

        await expedientes.AgregarAsync(expediente, cancelacion);
        await expedientes.GuardarCambiosAsync(cancelacion);

        return expediente.Id;
    }
}
