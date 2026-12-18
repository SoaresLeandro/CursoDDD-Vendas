using Vendas.Domain.Events;

namespace Vendas.Domain.Common.Base;

public abstract class Entity
{
    public Guid Id { get; protected set; }
    public DateTime DataCriacao { get; protected set; }
    public DateTime DataAtualizacao { get; protected set; }

    public Entity()
    {
        Id = Guid.NewGuid();
        DataCriacao = DateTime.UtcNow;
    }

    public Entity(Guid id)
    {
        Id = id;
    }

    protected void SetDataAtualizacao() => DataAtualizacao = DateTime.UtcNow;

    public override bool Equals(object? obj)
    {
        if (obj is not Entity other) return false;

        if(ReferenceEquals(this, other)) return true;

        return Id.Equals(other.Id);
    }

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(Entity left, Entity right)
    {
        if(ReferenceEquals(left, null)) return ReferenceEquals(right, null);

        return left.Equals(right);
    }

    public static bool operator !=(Entity left, Entity right) => !(left == right);

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    protected void RemoveDomainEvent(IDomainEvent domainEvent) => _domainEvents.Remove(domainEvent);

    protected void ClearDomainEvents() => _domainEvents.Clear();
}