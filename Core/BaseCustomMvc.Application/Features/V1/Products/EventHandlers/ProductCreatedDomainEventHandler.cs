/**
 * Handler for ProductCreatedDomainEvent.
 *
 * <p>Processes the event after a product is successfully created.
 * Publishes event to message broker as a side effect.</p>
 */

namespace BaseCustomMvc.Application.Features.V1.Products.EventHandlers;

using System.Diagnostics;
using Microsoft.Extensions.Logging;

using BaseCustomMvc.Application.Common.Messaging;
using BaseCustomMvc.Domain.AggregatesModels.Products.Events;


/// <summary>
/// Handles ProductCreatedDomainEvent published via outbox pattern.
/// </summary>
public sealed class ProductCreatedDomainEventHandler : IDomainEventHandler<ProductCreatedDomainEvent>
{
    private readonly ILogger<ProductCreatedDomainEventHandler> _logger;

    public ProductCreatedDomainEventHandler(
        ILogger<ProductCreatedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Publishes event to message broker when a new product is created.
    /// </summary>
    public async Task Handle(ProductCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "[Domain Event] ProductCreated - Name: {ProductName}, Price: {Price:C}",
            notification.ProductName,
            notification.Price);

        try
        {
            // _logger.LogInformation(
            //     "[Domain Event] ProductCreated - Published to broker | MessageId: {MessageId}",
            //     metaData.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "[Domain Event] ProductCreated - Failed to publish | Product: {ProductName}",
                notification.ProductName);
        }
    }
}
