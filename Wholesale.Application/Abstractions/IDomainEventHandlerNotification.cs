using MediatR;
using Wholesale.Domain.Abstractions;

namespace Wholesale.Application.Abstractions
{
    public interface IDomainEventHandlerNotification : INotification, IDomainEvent
    {
    }
}
