using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IMenuService
  {
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();

    Task<IEnumerable<MenuItemDto>?> GetMenuItemsByCategoryIdAsync(int categoryId);
  }
}