using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IMenuService
  {
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();

    Task<CategoryDto?> GetCategoryByIdAsync(int categoryId);

    Task<IEnumerable<MenuItemDto>?> GetMenuItemsByCategoryIdAsync(int categoryId);

    Task<MenuItemDto> CreateMenuItemAsync(CreateMenuItemDto createMenuItemDto);

    Task<MenuItemDto?> UpdateMenuItemAsync(int menuItemId, UpdateMenuItemDto updateMenuItemDto);

    Task<MenuItemDto?> MarkMenuItemAsUnavailableAsync(int menuItemId);

    Task<MenuItemDto?> MarkMenuItemAsAvailableAsync(int menuItemId);

    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto);

    Task<CategoryDto?> UpdateCategoryAsync(int categoryId, UpdateCategoryDto updateCategoryDto);

    Task<bool> DeleteCategoryAsync(int categoryId);
  }
}