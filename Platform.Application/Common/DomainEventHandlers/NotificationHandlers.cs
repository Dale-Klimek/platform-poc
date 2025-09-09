using Mediator;
using Platform.Domain.Common;

namespace Platform.Application.Common.DomainEventHandlers;


public interface IBeforeCommitHandler<in T> : INotificationHandler<T> where T : DomainEventBase;
public interface IAfterCommitHandler<in T>  : INotificationHandler<T> where T : DomainEventBase;