using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IMenuRepository
  {
    Task<IEnumerable<Category>> GetAllCategoriesAsync();

    Task<IEnumerable<MenuItem>> GetMenuItemsByCategoryIdAsync(int categoryId);

    Task<Category?> GetCategoryByCategoryIdAsync(int categoryId);

    Task<MenuItem?> GetMenuItemByMenuItemIdAsync(int menuItemId);
  }
}