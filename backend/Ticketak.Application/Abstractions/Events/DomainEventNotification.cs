using MediatR;
using Ticketak.Domain.Common.Events;

namespace Ticketak.Application.Abstractions.Events;

public sealed record DomainEventNotification(
    DomainEvent DomainEvent) : INotification;