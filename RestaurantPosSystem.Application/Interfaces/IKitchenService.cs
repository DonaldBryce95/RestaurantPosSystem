using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IKitchenService
  {
    Task<IEnumerable<KitchenOrderDto>> GetAllPreparingOrderItemsAsync();
  }
}