using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IOrderRepository
  {
    Task<Order> CreateOrderAsync(int tableId);

    Task<Order?> GetOrderByOrderIdAsync(int orderId);

    Task<Order?> GetOrderByTableIdAsync(int tableId);

    Task<IEnumerable<Order>> GetAllOpenOrdersAsync();

    Task<OrderItem?> GetOrderItemByIdAsync(int orderItemId);

    Task SaveChangesAsync();
  }
}