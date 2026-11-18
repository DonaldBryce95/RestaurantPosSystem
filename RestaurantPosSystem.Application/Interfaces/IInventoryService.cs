using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface IInventoryService
  {
    Task<InventoryItemDto?> UpdateStockQuantityAsync(int inventoryItemId, UpdateStockQuantityDto updateStockQuantityDto);
  }
}