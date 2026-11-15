using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IBarRepository
  {
    Task<IEnumerable<OrderItem>> GetPreparingDrinksAsync();
  }
}