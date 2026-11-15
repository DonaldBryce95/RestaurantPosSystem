using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IBarService
  {
    Task<IEnumerable<KitchenOrderDto>> GetAllPreparingDrinksAsync();

    Task<bool> PublishOrderItemReadyAsync(int orderItemId);
  }
}