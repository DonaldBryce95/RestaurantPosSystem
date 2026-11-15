using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IOrderService
  {
    Task<OrderDto?> AddOrderItemToOrderAsync(int orderId, int menuItemId); 

    Task<OrderDto?> GetOrderByOrderIdAsync(int orderId);

    Task<OrderDto?> GetOrderByTableIdAsync(int tableId);

    Task<OrderDto?> SendOrderItemsToKitchenAsync(int orderId);

    Task<OrderItemDto?> MarkOrderItemAsServedAsync(int orderItemId);

    Task<OrderItemDto?> MarkOrderItemAsReadyAsync(int orderItemId);

    Task<bool> PublishOrderItemReadyAsync(int orderItemId);

    Task<PaymentDto?> CompleteOrderAsync(int orderId);
  }
}