using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion;

public record ConfigurarParametrosPeticion(
    int DuracionMinimaMeses,
    int PlazoSubsanacionDiasHabiles,
    int TamanoMaximoMb,
    IReadOnlyList<TipoDocumento> RequisitosObligatorios,
    int CicloMinimo = 6,
    int CreditosMinimos = 141,
    int HorasMinimas = 300);

public class ConfigurarParametrosCasoUso(IParametrosTramiteRepositorio parametros)
{
    public async Task EjecutarAsync(ConfigurarParametrosPeticion peticion, CancellationToken cancelacion = default)
    {
        var nuevos = ParametrosTramite.Registrar(
            peticion.DuracionMinimaMeses,
            peticion.PlazoSubsanacionDiasHabiles,
            peticion.TamanoMaximoMb,
            peticion.RequisitosObligatorios,
            peticion.CicloMinimo,
            peticion.CreditosMinimos,
            peticion.HorasMinimas);

        await parametros.AgregarAsync(nuevos, cancelacion);
        await parametros.GuardarCambiosAsync(cancelacion);
    }
}
