using System.Diagnostics.Tracing;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IInventoryRepository
  {
    Task<InventoryItem?> GetInventoryItemByIdAsync(int inventoryItemId);

    Task<InventoryItem> UpdateInventoryItemAsync(InventoryItem inventoryItem);

    Task<IEnumerable<InventoryItem>> GetAllInventoryItemsAsync();

    Task<bool> DeleteInventoryItemAsync(int inventoryItemId);
  }
}