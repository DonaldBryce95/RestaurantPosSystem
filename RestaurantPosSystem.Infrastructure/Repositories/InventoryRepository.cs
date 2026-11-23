using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;

namespace RestaurantPosSystem.Infrastructure.Repositories
{
  public class InventoryRepository : IInventoryRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public InventoryRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<bool> DeleteInventoryItemAsync(int inventoryItemId)
    {
      var item = await _dbContext.InventoryItems.FirstOrDefaultAsync(ii => ii.InventoryItemId == inventoryItemId);

      if(item == null)
      {
        return false;
      }

      _dbContext.InventoryItems.Remove(item);

      await _dbContext.SaveChangesAsync();

      return true;
    }

    public async Task<IEnumerable<InventoryItem>> GetAllInventoryItemsAsync()
    {
      return await _dbContext.InventoryItems.Include(ii => ii.MenuItem).AsNoTracking().ToListAsync();
    }

    public async Task<InventoryItem?> GetInventoryItemByIdAsync(int inventoryItemId)
    {
      return await _dbContext.InventoryItems.Include(ii => ii.MenuItem).FirstOrDefaultAsync(ii => ii.InventoryItemId == inventoryItemId);
    }

    public async Task<InventoryItem> UpdateInventoryItemAsync(InventoryItem inventoryItem)
    {
      _dbContext.InventoryItems.Update(inventoryItem);

      await _dbContext.SaveChangesAsync();

      return inventoryItem;
    }
  }
}