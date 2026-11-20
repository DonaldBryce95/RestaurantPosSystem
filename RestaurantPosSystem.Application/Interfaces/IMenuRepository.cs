using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IMenuRepository
  {
    Task<IEnumerable<Category>> GetAllCategoriesAsync();

    Task<IEnumerable<MenuItem>> GetMenuItemsByCategoryIdAsync(int categoryId);

    Task<Category?> GetCategoryByCategoryIdAsync(int categoryId);

    Task<MenuItem?> GetMenuItemByMenuItemIdAsync(int menuItemId);

    Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem);

    Task<Inventory?> GetInventoryAsync();

    Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem);

    Task<IEnumerable<MenuItem>> GetAvailableMenuItemsAsync();

    Task<Category?> GetCategoryByCategoryNameAsync(string categoryName);

    Task<Category> CreateCategoryAsync(Category category);

    Task<Category> UpdateCategoryAsync(Category category);

    Task<bool> DeleteCategoryAsync(Category category);
  }
}