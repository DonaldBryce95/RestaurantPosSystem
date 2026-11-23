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
    public async Task UpdateInventoryItemAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      var inventoryItemId = 1;

      await Assert.ThrowsAsync<ArgumentNullException>(() => _inventoryService.UpdateInventoryItemAsync(inventoryItemId, null!));
    }

    [Fact]
    public async Task UpdateInventoryItemAsync_ShouldReturnNull_WhenInventoryItemDoesntExist()
    {
      var updateInventoryItemDto = new UpdateInventoryItemDto
      {
        StockQuantity = 10
      };

      _inventoryRepositoryMock.Setup(x => x.GetInventoryItemByIdAsync(1)).ReturnsAsync((InventoryItem?) null);

      var result = await _inventoryService.UpdateInventoryItemAsync(1, updateInventoryItemDto);

      result.ShouldBeNull();

      _inventoryRepositoryMock.Verify(x => x.GetInventoryItemByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task UpdateInventoryItemAsync_ShouldUpdateInventoryItemAndReturnDto_WhenInventoryItemExists()
    {
      var updateInventoryItemDto = new UpdateInventoryItemDto
      {
        MenuItemName = "New Name",
        Description = "New Description",
        UnitPrice = 12.50m,
        StockQuantity = 15
      };

      var existingInventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 10,
        MenuItem = new MenuItem
        {
          MenuItemId = 1,
          MenuItemName = "Old Name",
          Description = "Old Description",
          UnitPrice = 10.00m
        }
      };

      var expectedDto = new InventoryItemDto
      {
        StockQuantity = 15,
        MenuItemName = "New Name",
        Description = "New Description",
        UnitPrice = 12.50m
      };

      _inventoryRepositoryMock.Setup(x => x.GetInventoryItemByIdAsync(1)).ReturnsAsync(existingInventoryItem);

      _inventoryRepositoryMock.Setup(x => x.UpdateInventoryItemAsync(existingInventoryItem)).ReturnsAsync(existingInventoryItem);

      _mapperMock.Setup(x => x.Map<InventoryItemDto>(existingInventoryItem)).Returns(expectedDto);

      var result = await _inventoryService.UpdateInventoryItemAsync(1, updateInventoryItemDto);

      result.ShouldNotBeNull();
      result.StockQuantity.ShouldBe(15);
      result.MenuItemName.ShouldBe("New Name");
      result.Description.ShouldBe("New Description");
      result.UnitPrice.ShouldBe(12.50m);

      existingInventoryItem.StockQuantity.ShouldBe(15);
      existingInventoryItem.MenuItem!.MenuItemName.ShouldBe("New Name");
      existingInventoryItem.MenuItem.Description.ShouldBe("New Description");
      existingInventoryItem.MenuItem.UnitPrice.ShouldBe(12.50m);

      _inventoryRepositoryMock.Verify(x => x.GetInventoryItemByIdAsync(1), Times.Once);

      _inventoryRepositoryMock.Verify(x => x.UpdateInventoryItemAsync(existingInventoryItem), Times.Once);
    }
  }
}