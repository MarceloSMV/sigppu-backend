namespace SIGPPU.Domain.Comun;

public abstract record EventoDominio
{
    public DateTime FechaOcurrencia { get; } = DateTime.UtcNow;
}
