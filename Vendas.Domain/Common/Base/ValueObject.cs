namespace Vendas.Domain.Common.Base;

public abstract class ValueObject
{
    protected abstract IEnumerable<object> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj == null || obj.GetType() != GetType()) return false;

        var other = obj as ValueObject;

        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public override int GetHashCode() => GetEqualityComponents()
                                         .Select(x => x != null ? x.GetHashCode() : 0)
                                         .Aggregate((x, y) => x ^ y);

    public static bool operator ==(ValueObject a, ValueObject b) => a?.Equals(b) ?? b is null;

    public static bool operator !=(ValueObject a, ValueObject b) => !(a == b);
}