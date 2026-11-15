using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IKitchenRepository
  {
    Task<IEnumerable<OrderItem>> GetAllPreparingOrderItemsAsync();
  }
}