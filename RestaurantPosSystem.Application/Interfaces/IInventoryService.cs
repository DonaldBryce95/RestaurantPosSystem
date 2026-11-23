using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IInventoryService
  {
    Task<InventoryItemDto?> UpdateInventoryItemAsync(int inventoryItemId, UpdateInventoryItemDto updateInventoryItemDto);

    Task<InventoryItemDto?> GetInventoryItemByIdAsync(int inventoryItemId);

    Task<IEnumerable<InventoryItemDto>> GetAllInventoryItemsAsync();

    Task<bool> DeleteInventoryItemAsync(int inventoryItemId);
  }
}