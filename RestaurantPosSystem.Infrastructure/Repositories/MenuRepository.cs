using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;

namespace RestaurantPosSystem.Infrastructure.Repositories
{
  public class MenuRepository : IMenuRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public MenuRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
      await _dbContext.Categories.AddAsync(category);

      await _dbContext.SaveChangesAsync();

      return category;
    }

    public async Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem)
    {
      await _dbContext.MenuItems.AddAsync(menuItem);

      await _dbContext.SaveChangesAsync();

      return menuItem;
    }

    public async Task<bool> DeleteCategoryAsync(Category category)
    {
      _dbContext.Categories.Remove(category);

      await _dbContext.SaveChangesAsync();

      return true;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
      return await _dbContext.Categories.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<MenuItem>> GetAvailableMenuItemsAsync()
    {
      return await _dbContext.MenuItems.Where(mi => mi.MenuItemStatus == MenuItemStatus.Available).ToListAsync();
    }

    public async Task<Category?> GetCategoryByCategoryIdAsync(int categoryId)
    {
      return await _dbContext.Categories.AsNoTracking().Include(c => c.MenuItems).FirstOrDefaultAsync(c => c.CategoryId == categoryId);
    }

    public async Task<Category?> GetCategoryByCategoryNameAsync(string categoryName)
    {
      return await _dbContext.Categories.FirstOrDefaultAsync(c => c.CategoryName == categoryName);
    }

    public async Task<Inventory?> GetInventoryAsync()
    {
      return await _dbContext.Inventories.FirstOrDefaultAsync();
    }

    public async Task<MenuItem?> GetMenuItemByMenuItemIdAsync(int menuItemId)
    {
      return await _dbContext.MenuItems.Include(mi => mi.InventoryItem).FirstOrDefaultAsync(mi => mi.MenuItemId == menuItemId);
    }

    public async Task<IEnumerable<MenuItem>> GetMenuItemsByCategoryIdAsync(int categoryId)
    {
      return await _dbContext.MenuItems.Where(mi => mi.MenuItemStatus == MenuItemStatus.Available).Include(mi => mi.InventoryItem).Where(mi => mi.CategoryId == categoryId).AsNoTracking().ToListAsync();
    }

    public async Task<Category> UpdateCategoryAsync(Category category)
    {
      _dbContext.Categories.Update(category);

      await _dbContext.SaveChangesAsync();

      return category;
    }

    public async Task<MenuItem> UpdateMenuItemAsync(MenuItem menuItem)
    {
      _dbContext.MenuItems.Update(menuItem);

      await _dbContext.SaveChangesAsync();

      return menuItem;
    }
  }
}