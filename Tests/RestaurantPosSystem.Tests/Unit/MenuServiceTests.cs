using AutoMapper;
using Moq;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Application.Services;
using RestaurantPosSystem.Domain.Entities;
using Shouldly;

namespace RestaurantPosSystem.Tests.Unit
{
  public class MenuServiceTests
  {
    private readonly Mock<IMenuRepository> _menuRepositoryMock;

    private readonly Mock<IOrderRepository> _orderRepositoryMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly MenuService _menuService;

    public MenuServiceTests()
    {
      _menuRepositoryMock = new Mock<IMenuRepository>();

      _orderRepositoryMock = new Mock<IOrderRepository>();

      _mapperMock = new Mock<IMapper>();

      _menuService = new MenuService(_menuRepositoryMock.Object, _orderRepositoryMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetAllCategories_ShouldReturnCategories_WhenCategoriesExist()
    {
      var category1 = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters"
      };

      var category1Dto = new CategoryDto
      {
        CategoryId = 6,
        CategoryName = "Starters"
      };

      var category2 = new Category
      {
        CategoryId = 7,
        CategoryName = "Mains"
      };

      var category2Dto = new CategoryDto
      {
        CategoryId = 7,
        CategoryName = "Mains"
      };

      var category3 = new Category
      {
        CategoryId = 9,
        CategoryName = "Desserts"
      };

      var category3Dto = new CategoryDto
      {
        CategoryId = 9,
        CategoryName = "Desserts"
      };

      var category4 = new Category
      {
        CategoryId = 8,
        CategoryName = "Sides"
      };

      var category4Dto = new CategoryDto
      {
        CategoryId = 8,
        CategoryName = "Sides"
      };

      var category5 = new Category
      {
        CategoryId = 10,
        CategoryName = "Drinks"
      };

      var category5Dto = new CategoryDto
      {
        CategoryId = 10,
        CategoryName = "Drinks"
      };

      _menuRepositoryMock.Setup(x => x.GetAllCategoriesAsync())
        .ReturnsAsync(new List<Category>
        {
          category1,
          category2,
          category3,
          category4,
          category5
        });

      _mapperMock.Setup(x => x.Map<IEnumerable<CategoryDto>>(It.IsAny<object>()))
        .Returns(new List<CategoryDto>
        {
          category1Dto,
          category2Dto,
          category3Dto,
          category4Dto,
          category5Dto
        });

      var result = await _menuService.GetAllCategoriesAsync();

      result.Count().ShouldBe(5);

      result.Select(x => x.CategoryId)
        .ShouldBe(new[] { 6, 7, 9, 8, 10 });

      result.Select(x => x.CategoryName)
        .ShouldBe(new[] { "Starters", "Mains", "Desserts", "Sides", "Drinks" });
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldReturnNull_WhenCategoryDoesntExist()
    {
      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(2))
        .ReturnsAsync((Category?)null);

      var result = await _menuService.GetMenuItemsByCategoryIdAsync(2);

      result.ShouldBe(null);

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldReturnAnEmptyList_WhenCategoryExist_WithNoMenuItems()
    {
      var category = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters"
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetMenuItemsByCategoryIdAsync(6))
        .ReturnsAsync(new List<MenuItem>());

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order>());

      _mapperMock.Setup(x => x.Map<IEnumerable<MenuItemDto>>(It.IsAny<object>()))
        .Returns(new List<MenuItemDto>());

      var result = await _menuService.GetMenuItemsByCategoryIdAsync(6);

      result.ShouldNotBeNull();
      result.Count().ShouldBe(0);

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(6), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemsByCategoryIdAsync(6), Times.Once);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldThrowInvalidOperationException_WhenInvenntoryRecordIsMissing()
    {
      var category = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters",
        MenuItems = new List<MenuItem>()
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 6,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      category.MenuItems.Add(menuItem);

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetMenuItemsByCategoryIdAsync(6))
        .ReturnsAsync(new List<MenuItem> { menuItem });

      _mapperMock.Setup(x => x.Map<IEnumerable<MenuItemDto>>(It.IsAny<object>()))
        .Returns(new List<MenuItemDto> { menuItemDto });

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order>());

      await Assert.ThrowsAsync<InvalidOperationException>(
        () => _menuService.GetMenuItemsByCategoryIdAsync(6));

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(6), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemsByCategoryIdAsync(6), Times.Once);

      _orderRepositoryMock.Verify(
        x => x.GetAllOpenOrdersAsync(), Times.Once);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldReturnMenuItems_WhenCategoryExistsAndMenuItemsExist()
    {
      var category = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters",
        MenuItems = new List<MenuItem>()
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 6,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 20
      };

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      menuItem.InventoryItem = inventoryItem;
      category.MenuItems.Add(menuItem);

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetMenuItemsByCategoryIdAsync(6))
        .ReturnsAsync(new List<MenuItem> { menuItem });

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order>());

      _mapperMock.Setup(x => x.Map<IEnumerable<MenuItemDto>>(It.IsAny<object>()))
        .Returns(new List<MenuItemDto> { menuItemDto });

      var result = await _menuService.GetMenuItemsByCategoryIdAsync(6);

      result.ShouldNotBeNull();
      result.Count().ShouldBe(1);
      result.First().MenuItemId.ShouldBe(1);
      result.First().MenuItemName.ShouldBe("Soup Of The Day");
      result.First().UnitPrice.ShouldBe(9.99m);
      result.First().AvailableStock.ShouldBe(20);

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(6), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemsByCategoryIdAsync(6), Times.Once);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldDeductReservedQuantityFromAvailableStock()
    {
      var category = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters",
        MenuItems = new List<MenuItem>()
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 6,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      category.MenuItems.Add(menuItem);

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 20
      };

      menuItem.InventoryItem = inventoryItem;

      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
        OrderItems = new List<OrderItem>()
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        Quantity = 5,
        MenuItemId = 1
      };

      order.OrderItems.Add(orderItem);

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetMenuItemsByCategoryIdAsync(6))
        .ReturnsAsync(new List<MenuItem> { menuItem });

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order> { order });

      _mapperMock.Setup(x => x.Map<IEnumerable<MenuItemDto>>(It.IsAny<object>()))
        .Returns(new List<MenuItemDto> { menuItemDto });

      var result = await _menuService.GetMenuItemsByCategoryIdAsync(6);

      result.ShouldNotBeNull();
      result.First().AvailableStock.ShouldBe(15);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldDeductReservedQuantitiesFromMultipleOpenOrders()
    {
      var category = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters",
        MenuItems = new List<MenuItem>()
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 6,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      category.MenuItems.Add(menuItem);

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 20
      };

      menuItem.InventoryItem = inventoryItem;

      var order1 = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
        OrderItems = new List<OrderItem>()
      };

      var order2 = new Order
      {
        OrderId = 2,
        OrderStatus = OrderStatus.Open,
        OrderItems = new List<OrderItem>()
      };

      var orderItem1 = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        Quantity = 5,
        MenuItemId = 1
      };

      var orderItem2 = new OrderItem
      {
        OrderItemId = 2,
        OrderId = 2,
        Quantity = 5,
        MenuItemId = 1
      };

      order1.OrderItems.Add(orderItem1);
      order2.OrderItems.Add(orderItem2);

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetMenuItemsByCategoryIdAsync(6))
        .ReturnsAsync(new List<MenuItem> { menuItem });

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order> { order1, order2 });

      _mapperMock.Setup(x => x.Map<IEnumerable<MenuItemDto>>(It.IsAny<object>()))
        .Returns(new List<MenuItemDto> { menuItemDto });

      var result = await _menuService.GetMenuItemsByCategoryIdAsync(6);

      result.ShouldNotBeNull();
      result.First().AvailableStock.ShouldBe(10);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldNotDeductStock_WhenNoOpenOrdersExist()
    {
      var category = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters",
        MenuItems = new List<MenuItem>()
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 6,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      category.MenuItems.Add(menuItem);

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 20
      };

      menuItem.InventoryItem = inventoryItem;

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetMenuItemsByCategoryIdAsync(6))
        .ReturnsAsync(new List<MenuItem> { menuItem });

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order>());

      _mapperMock.Setup(x => x.Map<IEnumerable<MenuItemDto>>(It.IsAny<object>()))
        .Returns(new List<MenuItemDto> { menuItemDto });

      var result = await _menuService.GetMenuItemsByCategoryIdAsync(6);

      result.ShouldNotBeNull();
      result.First().AvailableStock.ShouldBe(20);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryIdAsync_ShouldOnlyDeductPendingAndPreparingItemsFromAvailableStock()
    {
      var category = new Category
      {
        CategoryId = 6,
        CategoryName = "Starters"
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 6,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m,
        InventoryItem = new InventoryItem
        {
          InventoryItemId = 1,
          MenuItemId = 1,
          StockQuantity = 20
        }
      };

      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
        OrderItems = new List<OrderItem>
        {
          new OrderItem
          {
            MenuItemId = 1,
            Quantity = 2,
            OrderItemStatus = OrderItemStatus.Pending
          },
          new OrderItem
          {
            MenuItemId = 1,
            Quantity = 3,
            OrderItemStatus = OrderItemStatus.Preparing
          },
          new OrderItem
          {
            MenuItemId = 1,
            Quantity = 4,
            OrderItemStatus = OrderItemStatus.Ready
          },
          new OrderItem
          {
            MenuItemId = 1,
            Quantity = 1,
            OrderItemStatus = OrderItemStatus.Served
          }
        }
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetMenuItemsByCategoryIdAsync(6))
        .ReturnsAsync(new List<MenuItem> { menuItem });

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order> { order });

      _mapperMock.Setup(x => x.Map<IEnumerable<MenuItemDto>>(It.IsAny<object>()))
        .Returns(new List<MenuItemDto>
        {
          new MenuItemDto
          {
            MenuItemId = 1,
            MenuItemName = "Soup Of The Day",
            UnitPrice = 9.99m
          }
        });

      var result = await _menuService.GetMenuItemsByCategoryIdAsync(6);

      result.ShouldNotBeNull();
      result.First().AvailableStock.ShouldBe(15);
    }

    [Fact]
    public async Task CreateMenuItemAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      await Assert.ThrowsAsync<ArgumentNullException>(
        () => _menuService.CreateMenuItemAsync(null!));
    }

    [Fact]
    public async Task CreateMenuItemAsync_ShouldThrowArgumentException_WhenCategoryDoesntExist()
    {
      var createMenuItemDto = new CreateMenuItemDto
      {
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      _menuRepositoryMock.Setup(
        x => x.GetCategoryByCategoryIdAsync(createMenuItemDto.CategoryId))
        .ReturnsAsync((Category?)null);

      await Assert.ThrowsAsync<ArgumentException>(
        () => _menuService.CreateMenuItemAsync(createMenuItemDto));
    }

    [Fact]
    public async Task CreateMenuItemAsync_ShouldCreateNewInventory_WhenInventoryDoesntExist()
    {
      var createMenuItemDto = new CreateMenuItemDto
      {
        CategoryId = 6,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var itemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var category = new Category
      {
        CategoryId = 6
      };

      MenuItem? capturedMenuItem = null;

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetInventoryAsync())
        .ReturnsAsync((Inventory?)null);

      _menuRepositoryMock.Setup(x => x.CreateMenuItemAsync(It.IsAny<MenuItem>()))
        .Callback<MenuItem>(menuItem => capturedMenuItem = menuItem)
        .ReturnsAsync((MenuItem menuItem) => menuItem);

      _mapperMock.Setup(x => x.Map<MenuItemDto>(It.IsAny<MenuItem>()))
        .Returns(itemDto);

      var result = await _menuService.CreateMenuItemAsync(createMenuItemDto);

      result.ShouldNotBeNull();
      result.MenuItemId.ShouldBe(1);

      capturedMenuItem.ShouldNotBeNull();
      capturedMenuItem!.InventoryItem.ShouldNotBeNull();
      capturedMenuItem.InventoryItem.StockQuantity.ShouldBe(0);
      capturedMenuItem.InventoryItem.MenuItem.ShouldBe(capturedMenuItem);
      capturedMenuItem.InventoryItem.Inventory.ShouldNotBeNull();

      _menuRepositoryMock.Verify(
        x => x.CreateMenuItemAsync(It.IsAny<MenuItem>()), Times.Once);
    }

    [Fact]
    public async Task CreateMenuItemAsync_ShouldReturnMenuItemDto_WhenDtoIsValid()
    {
      var createMenuItemDto = new CreateMenuItemDto
      {
        CategoryId = 6,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var itemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var category = new Category
      {
        CategoryId = 6
      };

      _menuRepositoryMock.Setup(
        x => x.GetCategoryByCategoryIdAsync(createMenuItemDto.CategoryId))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetInventoryAsync())
        .ReturnsAsync(new Inventory());

      _menuRepositoryMock.Setup(x => x.CreateMenuItemAsync(It.IsAny<MenuItem>()))
        .ReturnsAsync((MenuItem menuItem) => menuItem);

      _mapperMock.Setup(x => x.Map<MenuItemDto>(It.IsAny<MenuItem>()))
        .Returns(itemDto);

      var result = await _menuService.CreateMenuItemAsync(createMenuItemDto);

      result.MenuItemId.ShouldBe(1);
      result.MenuItemName.ShouldBe("Chips");
      result.Description.ShouldBe("Delicious Chips");
      result.UnitPrice.ShouldBe(4.99m);

      _menuRepositoryMock.Verify(
        x => x.CreateMenuItemAsync(It.IsAny<MenuItem>()), Times.Once);
    }

    [Fact]
    public async Task CreateMenuItemAsync_ShouldCreateInventoryItemWithZeroStock_WhenDtoIsValid()
    {
      var createMenuItemDto = new CreateMenuItemDto
      {
        CategoryId = 6,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var category = new Category
      {
        CategoryId = 6
      };

      MenuItem? capturedMenuItem = null;

      var inventory = new Inventory();

      _menuRepositoryMock.Setup(
        x => x.GetCategoryByCategoryIdAsync(createMenuItemDto.CategoryId))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.CreateMenuItemAsync(It.IsAny<MenuItem>()))
        .Callback<MenuItem>(menuItem => capturedMenuItem = menuItem)
        .ReturnsAsync((MenuItem menuItem) => menuItem);

      _menuRepositoryMock.Setup(x => x.GetInventoryAsync())
        .ReturnsAsync(inventory);

      await _menuService.CreateMenuItemAsync(createMenuItemDto);

      capturedMenuItem.ShouldNotBeNull();
      capturedMenuItem!.InventoryItem.ShouldNotBeNull();
      capturedMenuItem.InventoryItem.StockQuantity.ShouldBe(0);
      capturedMenuItem.InventoryItem.MenuItem.ShouldBe(capturedMenuItem);
      capturedMenuItem.InventoryItem.Inventory.ShouldBe(inventory);

      _menuRepositoryMock.Verify(
        x => x.CreateMenuItemAsync(It.IsAny<MenuItem>()), Times.Once);
    }

    [Fact]
    public async Task UpdateMenuItemAsync_ShouldThrowArgumentNullException_WhenUpdateDtoIsNull()
    {
      int menuItemId = 2;

      await Assert.ThrowsAsync<ArgumentNullException>(
        () => _menuService.UpdateMenuItemAsync(menuItemId, null!));
    }

    [Fact]
    public async Task UpdateMenuItemAsync_ShouldReturnNull_WhenExistingMenuItemIsNull()
    {
      var updateMenuItemDto = new UpdateMenuItemDto
      {
        CategoryId = 6,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync((MenuItem?)null);

      var result = await _menuService.UpdateMenuItemAsync(1, updateMenuItemDto);

      result.ShouldBeNull();

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task UpdateMenuItemAsync_ShouldReturnNull_WhenCategoryDoesntExist()
    {
      var updateMenuItemDto = new UpdateMenuItemDto
      {
        CategoryId = 999,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 6,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync(menuItem);

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(999))
        .ReturnsAsync((Category?)null);

      var result = await _menuService.UpdateMenuItemAsync(1, updateMenuItemDto);

      result.ShouldBeNull();

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task UpdateMenuItemAsync_ShouldUpdateMenuItemAndReturnDto_WhenDtoIsValid()
    {
      var updateMenuItemDto = new UpdateMenuItemDto
      {
        CategoryId = 6,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 7,
        MenuItemName = "Old Name",
        Description = "Old Description",
        UnitPrice = 2.99m
      };

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var category = new Category
      {
        CategoryId = 6
      };

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync(menuItem);

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(6))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.UpdateMenuItemAsync(menuItem))
        .ReturnsAsync(menuItem);

      _mapperMock.Setup(x => x.Map<MenuItemDto>(menuItem))
        .Returns(menuItemDto);

      var result = await _menuService.UpdateMenuItemAsync(1, updateMenuItemDto);

      result.ShouldNotBeNull();
      result.MenuItemId.ShouldBe(1);
      result.MenuItemName.ShouldBe("Chips");
      result.Description.ShouldBe("Delicious Chips");
      result.UnitPrice.ShouldBe(4.99m);

      menuItem.CategoryId.ShouldBe(6);
      menuItem.MenuItemName.ShouldBe("Chips");
      menuItem.Description.ShouldBe("Delicious Chips");
      menuItem.UnitPrice.ShouldBe(4.99m);

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(6), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.UpdateMenuItemAsync(menuItem), Times.Once);

      _mapperMock.Verify(
        x => x.Map<MenuItemDto>(menuItem), Times.Once);
    }

    [Fact]
    public async Task MarkMenuItemAsUnavailableAsync_ShouldReturnNull_WhenMenuItemDoesntExist()
    {
      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync((MenuItem?)null);

      var result = await _menuService.MarkMenuItemAsUnavailableAsync(1);

      result.ShouldBeNull();

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task MarkMenuItemAsUnavailableAsync_ShouldReturnNull_WhenMenuItemIsUnavailable()
    {
      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        MenuItemStatus = MenuItemStatus.Unavailable
      };

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync(menuItem);

      var result = await _menuService.MarkMenuItemAsUnavailableAsync(1);

      result.ShouldBeNull();

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.UpdateMenuItemAsync(menuItem), Times.Never);
    }

    [Fact]
    public async Task MarkMenuItemAsUnavailableAsync_ShouldReturnMenuItemDto_WhenDataIsValid()
    {
      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        MenuItemStatus = MenuItemStatus.Available
      };

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        MenuItemStatus = MenuItemStatus.Unavailable
      };

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync(menuItem);

      _menuRepositoryMock.Setup(x => x.UpdateMenuItemAsync(menuItem))
        .ReturnsAsync(menuItem);

      _mapperMock.Setup(x => x.Map<MenuItemDto>(menuItem))
        .Returns(menuItemDto);

      var result = await _menuService.MarkMenuItemAsUnavailableAsync(1);

      result.ShouldNotBeNull();
      result.MenuItemStatus.ShouldBe(MenuItemStatus.Unavailable);

      menuItem.MenuItemStatus.ShouldBe(MenuItemStatus.Unavailable);

      _menuRepositoryMock.Verify(
        x => x.UpdateMenuItemAsync(menuItem), Times.Once);
    }

    [Fact]
    public async Task MarkMenuItemAsAvailableAsync_ShouldReturnNull_WhenMenuItemDoesntExist()
    {
      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync((MenuItem?)null);

      var result = await _menuService.MarkMenuItemAsAvailableAsync(1);

      result.ShouldBeNull();

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task MarkMenuItemAsAvailableAsync_ShouldReturnNull_WhenMenuItemIsAvailable()
    {
      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        MenuItemStatus = MenuItemStatus.Available
      };

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync(menuItem);

      var result = await _menuService.MarkMenuItemAsAvailableAsync(1);

      result.ShouldBeNull();

      _menuRepositoryMock.Verify(
        x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.UpdateMenuItemAsync(menuItem), Times.Never);
    }

    [Fact]
    public async Task MarkMenuItemAsAvailableAsync_ShouldReturnMenuItemDto_WhenDataIsValid()
    {
      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        MenuItemStatus = MenuItemStatus.Unavailable
      };

      var menuItemDto = new MenuItemDto
      {
        MenuItemId = 1,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        MenuItemStatus = MenuItemStatus.Available
      };

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync(menuItem);

      _menuRepositoryMock.Setup(x => x.UpdateMenuItemAsync(menuItem))
        .ReturnsAsync(menuItem);

      _mapperMock.Setup(x => x.Map<MenuItemDto>(menuItem))
        .Returns(menuItemDto);

      var result = await _menuService.MarkMenuItemAsAvailableAsync(1);

      result.ShouldNotBeNull();
      result.MenuItemStatus.ShouldBe(MenuItemStatus.Available);

      menuItem.MenuItemStatus.ShouldBe(MenuItemStatus.Available);

      _menuRepositoryMock.Verify(
        x => x.UpdateMenuItemAsync(menuItem), Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      await Assert.ThrowsAsync<ArgumentNullException>(
        () => _menuService.CreateCategoryAsync(null!));
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldThrowArgumentException_WhenCategoryNameExists()
    {
      var category = new Category
      {
        CategoryId = 1,
        CategoryName = "Sides"
      };

      var createCategoryDto = new CreateCategoryDto
      {
        CategoryName = " Sides "
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryNameAsync("Sides"))
        .ReturnsAsync(category);

      await Assert.ThrowsAsync<ArgumentException>(
        () => _menuService.CreateCategoryAsync(createCategoryDto));

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryNameAsync("Sides"), Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldReturnCategoryDto_WhenDtoIsValid()
    {
      var createCategoryDto = new CreateCategoryDto
      {
        CategoryName = "Starters"
      };

      var categoryDto = new CategoryDto
      {
        CategoryId = 1,
        CategoryName = "Starters"
      };

      var createdCategory = new Category
      {
        CategoryId = 1,
        CategoryName = "Starters"
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryNameAsync("Starters"))
        .ReturnsAsync((Category?)null);

      _mapperMock.Setup(x => x.Map<CategoryDto>(createdCategory))
        .Returns(categoryDto);

      _menuRepositoryMock.Setup(x => x.CreateCategoryAsync(It.IsAny<Category>()))
        .ReturnsAsync(createdCategory);

      var result = await _menuService.CreateCategoryAsync(createCategoryDto);

      result.ShouldNotBeNull();
      result.CategoryId.ShouldBe(1);
      result.CategoryName.ShouldBe("Starters");

      _menuRepositoryMock.Verify(
        x => x.CreateCategoryAsync(It.IsAny<Category>()), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryNameAsync("Starters"), Times.Once);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      var categoryId = 1;

      await Assert.ThrowsAsync<ArgumentNullException>(
        () => _menuService.UpdateCategoryAsync(categoryId, null!));
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldReturnNull_WhenCategoryDoesntExist()
    {
      var updateCategoryDto = new UpdateCategoryDto
      {
        CategoryName = "Sides"
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(1))
        .ReturnsAsync((Category?)null);

      var result = await _menuService.UpdateCategoryAsync(1, updateCategoryDto);

      result.ShouldBeNull();

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldThrowArgumentException_WhenCategoryNameAlreadyExists()
    {
      var updateCategoryDto = new UpdateCategoryDto
      {
        CategoryName = "Drinks"
      };

      var category1 = new Category
      {
        CategoryId = 1,
        CategoryName = "Starters"
      };

      var category2 = new Category
      {
        CategoryId = 2,
        CategoryName = "Drinks"
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(1))
        .ReturnsAsync(category1);

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryNameAsync("Drinks"))
        .ReturnsAsync(category2);

      await Assert.ThrowsAsync<ArgumentException>(
        () => _menuService.UpdateCategoryAsync(1, updateCategoryDto));

      _menuRepositoryMock.Verify(
        x => x.UpdateCategoryAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldReturnCategoryDto_WhenDataIsValid()
    {
      var updateCategoryDto = new UpdateCategoryDto
      {
        CategoryName = "Drinks"
      };

      var category = new Category
      {
        CategoryId = 1,
        CategoryName = "Starters"
      };

      var categoryDto = new CategoryDto
      {
        CategoryId = 1,
        CategoryName = "Drinks"
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(1))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryNameAsync("Drinks"))
        .ReturnsAsync((Category?)null);

      _menuRepositoryMock.Setup(x => x.UpdateCategoryAsync(It.IsAny<Category>()))
        .ReturnsAsync(category);

      _mapperMock.Setup(x => x.Map<CategoryDto>(category))
        .Returns(categoryDto);

      var result = await _menuService.UpdateCategoryAsync(1, updateCategoryDto);

      result.ShouldNotBeNull();
      result.CategoryId.ShouldBe(1);
      result.CategoryName.ShouldBe("Drinks");

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryNameAsync("Drinks"), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.UpdateCategoryAsync(It.IsAny<Category>()), Times.Once);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ShouldReturnFalse_WhenCatgeoryDoesntExist()
    {
      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(1))
        .ReturnsAsync((Category?)null);

      var result = await _menuService.DeleteCategoryAsync(1);

      result.ShouldBeFalse();

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.DeleteCategoryAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ShouldThrowInvalidOperationException_WhenMenuItemsExist()
    {
      var menuItem1 = new MenuItem
      {
        MenuItemId = 1,
        CategoryId = 1,
        MenuItemName = "Chips"
      };

      var menuItem2 = new MenuItem
      {
        MenuItemId = 2,
        CategoryId = 1,
        MenuItemName = "Garlic Bread"
      };

      var category = new Category
      {
        CategoryId = 1,
        CategoryName = "Starters",
        MenuItems = new List<MenuItem>
        {
          menuItem1,
          menuItem2
        }
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(1))
        .ReturnsAsync(category);

      await Assert.ThrowsAsync<InvalidOperationException>(
        () => _menuService.DeleteCategoryAsync(1));

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.DeleteCategoryAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ShouldReturnTrue_WhenDataIsValid()
    {
      var category = new Category
      {
        CategoryId = 1,
        CategoryName = "Starters"
      };

      _menuRepositoryMock.Setup(x => x.GetCategoryByCategoryIdAsync(1))
        .ReturnsAsync(category);

      _menuRepositoryMock.Setup(x => x.DeleteCategoryAsync(It.IsAny<Category>()))
        .ReturnsAsync(true);

      var result = await _menuService.DeleteCategoryAsync(1);

      result.ShouldBeTrue();

      _menuRepositoryMock.Verify(
        x => x.GetCategoryByCategoryIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(
        x => x.DeleteCategoryAsync(category), Times.Once);
    }
  }
}