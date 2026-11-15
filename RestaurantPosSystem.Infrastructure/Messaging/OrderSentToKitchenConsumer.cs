using MassTransit;
using Microsoft.Extensions.Logging;
using RestaurantPosSystem.Application.Events;

namespace RestaurantPosSystem.Infrastructure.Messaging
{
  public class OrderSentToKitchenConsumer : IConsumer<OrderSentToKitchenEvent>
  {
    private readonly ILogger<OrderSentToKitchenConsumer> _logger;

    public OrderSentToKitchenConsumer(ILogger<OrderSentToKitchenConsumer> logger)
    {
      _logger = logger;
    }

    public Task Consume(ConsumeContext<OrderSentToKitchenEvent> context)
    {
      var message = context.Message;

      _logger.LogInformation(
      "Kitchen received Order {OrderId} for Table {TableId}",
      message.OrderId,
      message.TableId);

      foreach(var item in message.Items)
      {
        _logger.LogInformation(
        "Kitchen item: {Quantity} x {MenuItemName}",
        item.Quantity,
        item.MenuItemName);
      }

      return Task.CompletedTask;
    }
  }
}