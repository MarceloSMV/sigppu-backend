using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public sealed record Correo
{
    public string Valor { get; }

    public Correo(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor) || !valor.Contains('@') || !valor.Contains('.'))
        {
            throw new ExcepcionDominio("El correo no tiene un formato valido.");
        }

        Valor = valor.Trim().ToLowerInvariant();
    }

    public override string ToString() => Valor;
}
