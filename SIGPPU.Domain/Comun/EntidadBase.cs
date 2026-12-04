namespace SIGPPU.Domain.Comun;

public abstract class EntidadBase<TId> where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    public override bool Equals(object? obj)
    {
        if (obj is not EntidadBase<TId> otra) return false;
        if (ReferenceEquals(this, otra)) return true;
        return Id.Equals(otra.Id);
    }

    public override int GetHashCode() => Id.GetHashCode();
}
