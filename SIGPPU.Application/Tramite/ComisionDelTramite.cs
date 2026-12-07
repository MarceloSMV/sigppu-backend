using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// Traduce contratos publicados de otros contextos a valores del dominio de Tramite (capa anticorrupcion interna).
internal static class ComisionDelTramite
{
    public static async Task<DocentesComision> ObtenerAsync(IConsultaConfiguracion configuracion, CancellationToken cancelacion)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay una comisión vigente configurada.");
        return new DocentesComision(comision.DocentesIds);
    }
}

// Cambio #30: el expediente se identifica por el estudiante (nombre y codigo), ya no por la empresa.
internal static class EstudianteDelExpediente
{
    public static async Task<string> DescribirAsync(IConsultaUsuarios usuarios, Expediente expediente, CancellationToken cancelacion)
    {
        var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
        return Describir(estudiante);
    }

    public static string Describir(UsuarioResumenDto? estudiante) => estudiante switch
    {
        null => "(estudiante no encontrado)",
        { Codigo: { Length: > 0 } codigo } => $"{estudiante.Nombres} ({codigo})",
        _ => estudiante.Nombres,
    };
}
