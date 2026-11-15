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

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
      return await _dbContext.Categories.AsNoTracking().ToListAsync();
    }

    public async Task<Category?> GetCategoryByCategoryIdAsync(int categoryId)
    {
      return await _dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.CategoryId == categoryId);
    }

    public async Task<MenuItem?> GetMenuItemByMenuItemIdAsync(int menuItemId)
    {
      return await _dbContext.MenuItems.Include(mi => mi.InventoryItem).FirstOrDefaultAsync(mi => mi.MenuItemId == menuItemId);
    }

    public async Task<IEnumerable<MenuItem>> GetMenuItemsByCategoryIdAsync(int categoryId)
    {
      return await _dbContext.MenuItems.Include(mi => mi.InventoryItem).Where(mi => mi.CategoryId == categoryId).AsNoTracking().ToListAsync();
    }
  }
}