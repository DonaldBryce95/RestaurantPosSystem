using AutoMapper;
using Moq;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Application.Services;
using RestaurantPosSystem.Domain.Entities;
using Shouldly;

namespace RestaurantPosSystem.Tests.Unit
{
  public class InventoryServiceTests
  {
    private readonly Mock<IInventoryRepository> _inventoryRepositoryMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly InventoryService _inventoryService;

    public InventoryServiceTests()
    {
      _inventoryRepositoryMock = new Mock<IInventoryRepository>();
      _mapperMock = new Mock<IMapper>();

      _inventoryService = new InventoryService(_inventoryRepositoryMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task UpdateStockQuantity_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      var inventoryItemId = 1;

      await Assert.ThrowsAsync<ArgumentNullException>(() => _inventoryService.UpdateStockQuantityAsync(inventoryItemId, null!));
    }

    [Fact]
    public async Task UpdateStockQuantityAsync_ShouldReturnNull_WhenInventoryItemDoesntExist()
    {
      var updateStockQuantityDto = new UpdateStockQuantityDto
      {
        StockQuantity = 10
      };

      _inventoryRepositoryMock.Setup(x => x.GetInventoryItemByIdAsync(1)).ReturnsAsync((InventoryItem?) null);

      var result = await _inventoryService.UpdateStockQuantityAsync(1, updateStockQuantityDto);

      result.ShouldBeNull();

      _inventoryRepositoryMock.Verify(x => x.GetInventoryItemByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task UpdateStockQuantityAsync_ShouldUpdateStockQuantityAndReturnDto_WhenInventoryItemExists()
    {
      var updateStockQuantityDto = new UpdateStockQuantityDto
      {
        StockQuantity = 15
      };

      var existingInventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 10
      };

      var expectedDto = new InventoryItemDto
      {
        StockQuantity = 15
      };

      _inventoryRepositoryMock.Setup(x => x.GetInventoryItemByIdAsync(1)).ReturnsAsync(existingInventoryItem);

      _inventoryRepositoryMock.Setup(x => x.UpdateInventoryItemAsync(existingInventoryItem)).ReturnsAsync(existingInventoryItem);

      _mapperMock.Setup(x => x.Map<InventoryItemDto>(existingInventoryItem)).Returns(expectedDto);

      var result = await _inventoryService.UpdateStockQuantityAsync(1, updateStockQuantityDto);

      result.ShouldNotBeNull();
      result.StockQuantity.ShouldBe(15);

      _inventoryRepositoryMock.Verify(x => x.GetInventoryItemByIdAsync(1), Times.Once);

      _inventoryRepositoryMock.Verify(x => x.UpdateInventoryItemAsync(existingInventoryItem), Times.Once);
    }
  }
}