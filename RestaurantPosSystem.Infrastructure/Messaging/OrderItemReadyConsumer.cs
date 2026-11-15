using MassTransit;
using Microsoft.Extensions.Logging;
using RestaurantPosSystem.Application.Events;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Infrastructure.Messaging
{
  public class OrderItemReadyConsumer : IConsumer<OrderItemReadyEvent>
  {
    private readonly ILogger<OrderItemReadyConsumer> _logger;

    private readonly IOrderService _orderService;

    public OrderItemReadyConsumer(ILogger<OrderItemReadyConsumer> logger, IOrderService orderService)
    {
      _logger = logger;
      _orderService = orderService;
    }
    public async Task Consume(ConsumeContext<OrderItemReadyEvent> context)
    {
      var message = context.Message;

      await _orderService.MarkOrderItemAsReadyAsync(message.OrderItemId);
 
      _logger.LogInformation(
      "Order item {OrderItemId} marked as ready",
      message.OrderItemId);
    }
  }
}