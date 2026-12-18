namespace Vendas.Domain.Events;

public abstract record DomainEventBase : IDomainEvent
{
    public DateTime DateOcurred { get; protected set; } = DateTime.UtcNow;
}
