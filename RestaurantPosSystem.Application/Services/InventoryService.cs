using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Application.Services
{
  public class InventoryService : IInventoryService
  {
    private readonly IInventoryRepository _inventoryRepository;

    private readonly IMapper _mapper;

    public InventoryService(IInventoryRepository inventoryRepository, IMapper mapper)
    {
      _inventoryRepository = inventoryRepository;
      _mapper = mapper;
    }

    public async Task<InventoryItemDto?> UpdateStockQuantityAsync(int inventoryItemId, UpdateStockQuantityDto updateStockQuantityDto)
    {
      if(updateStockQuantityDto == null)
      {
        throw new ArgumentNullException(nameof(updateStockQuantityDto));
      }

      var existingInventoryItem = await _inventoryRepository.GetInventoryItemByIdAsync(inventoryItemId);

      if(existingInventoryItem == null)
      {
        return null;
      }

      existingInventoryItem.StockQuantity = updateStockQuantityDto.StockQuantity;

      var updatedInventoryItem = await _inventoryRepository.UpdateInventoryItemAsync(existingInventoryItem);

      return _mapper.Map<InventoryItemDto>(existingInventoryItem);
    }
  }
}