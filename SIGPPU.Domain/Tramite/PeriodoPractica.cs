using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite;

public sealed record PeriodoPractica
{
    public DateOnly FechaInicio { get; }
    public DateOnly? FechaFin { get; }

    public PeriodoPractica(DateOnly fechaInicio, DateOnly? fechaFin)
    {
        if (fechaFin.HasValue && fechaFin.Value < fechaInicio)
        {
            throw new ExcepcionDominio("La fecha de termino no puede ser anterior a la fecha de inicio.");
        }

        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }

    public bool CumpleDuracionMinima(int mesesMinimos, DateOnly fechaReferencia)
    {
        var fechaFinal = FechaFin ?? fechaReferencia;
        return FechaInicio.AddMonths(mesesMinimos) <= fechaFinal;
    }
}
