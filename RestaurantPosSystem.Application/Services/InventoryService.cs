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

    public async Task<bool> DeleteInventoryItemAsync(int inventoryItemId)
    {
      return await _inventoryRepository.DeleteInventoryItemAsync(inventoryItemId);
    }

    public async Task<IEnumerable<InventoryItemDto>> GetAllInventoryItemsAsync()
    {
      var inventoryItems = await _inventoryRepository.GetAllInventoryItemsAsync();

      return _mapper.Map<IEnumerable<InventoryItemDto>>(inventoryItems);
    }

    public async Task<InventoryItemDto?> GetInventoryItemByIdAsync(int inventoryItemId)
    {
      var item = await _inventoryRepository.GetInventoryItemByIdAsync(inventoryItemId);

      if(item == null)
      {
        return null;
      }

      return _mapper.Map<InventoryItemDto>(item);
    }

    public async Task<InventoryItemDto?> UpdateInventoryItemAsync(int inventoryItemId, UpdateInventoryItemDto updateInventoryItemDto)
    {
      if(updateInventoryItemDto == null)
      {
        throw new ArgumentNullException(nameof(updateInventoryItemDto));
      }

      var existingInventoryItem = await _inventoryRepository.GetInventoryItemByIdAsync(inventoryItemId);

      if(existingInventoryItem == null)
      {
        return null;
      }

      existingInventoryItem.StockQuantity = updateInventoryItemDto.StockQuantity;

      existingInventoryItem.MenuItem!.Description = updateInventoryItemDto.Description;

      existingInventoryItem.MenuItem.MenuItemName = updateInventoryItemDto.MenuItemName;

      existingInventoryItem.MenuItem.UnitPrice = updateInventoryItemDto.UnitPrice;


      var updatedInventoryItem = await _inventoryRepository.UpdateInventoryItemAsync(existingInventoryItem);

      return _mapper.Map<InventoryItemDto>(updatedInventoryItem);
    }
  }
}