namespace BaseCustomMvc.Application.Common.Messaging;

using MediatR;

using BaseCustomMvc.Domain.Events;


public interface IDomainEventHandler<TEvent> : INotificationHandler<TEvent>
    where TEvent : IDomainEvent
{
}
