namespace SIGPPU.Domain.Tramite;

public readonly record struct DocumentoExpedienteId(Guid Valor)
{
    public static DocumentoExpedienteId Nuevo() => new(Guid.NewGuid());
}
