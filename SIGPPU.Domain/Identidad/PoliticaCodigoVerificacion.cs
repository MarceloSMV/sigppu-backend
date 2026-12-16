namespace SIGPPU.Domain.Identidad;

public static class PoliticaCodigoVerificacion
{
    public static readonly TimeSpan Vigencia = TimeSpan.FromMinutes(5);

    public const int LimiteGeneraciones = 5;

    public static readonly TimeSpan PlazoTrasVerificar = TimeSpan.FromMinutes(15);
}
