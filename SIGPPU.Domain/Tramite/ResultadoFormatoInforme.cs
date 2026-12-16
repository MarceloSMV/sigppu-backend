namespace SIGPPU.Domain.Tramite;

public sealed record ResultadoFormatoInforme(bool FormatoAprobado, int PuntosPendientes)
{
    public static ResultadoFormatoInforme Aprobado { get; } = new(true, 0);
}
