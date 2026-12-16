using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Moq;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Events;
using RestaurantPosSystem.Application.Hubs;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Application.Services;
using RestaurantPosSystem.Domain.Entities;
using Shouldly;

namespace RestaurantPosSystem.Tests.Unit
{
  public class OrderServiceTests
  {
    private readonly Mock<IOrderRepository> _orderRepositoryMock;

    private readonly Mock<IMenuRepository> _menuRepositoryMock;

    private readonly Mock<IEventPublisher> _eventPublisherMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly Mock<IHubContext<RestaurantHub>> _hubContextMock;
    
    private readonly Mock<IHubClients> _hubClientsMock;

    private readonly Mock<IClientProxy> _clientProxyMock;

    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
      _orderRepositoryMock = new Mock<IOrderRepository>();
      _menuRepositoryMock = new Mock<IMenuRepository>();
      _eventPublisherMock = new Mock<IEventPublisher>();
      _mapperMock = new Mock<IMapper>();
      _hubContextMock = new Mock<IHubContext<RestaurantHub>>();
      _hubClientsMock = new Mock<IHubClients>();
      _clientProxyMock = new Mock<IClientProxy>();

      _hubContextMock
      .Setup(x => x.Clients)
      .Returns(_hubClientsMock.Object);

      _hubClientsMock
      .Setup(x => x.Group("Bar"))
      .Returns(_clientProxyMock.Object);

      _hubClientsMock
      .Setup(x => x.Group("Kitchen"))
      .Returns(_clientProxyMock.Object);

      _clientProxyMock
      .Setup(x => x.SendCoreAsync(
        "DrinksUpdated",
        It.IsAny<object?[]>(),
        It.IsAny<CancellationToken>()))
      .Returns(Task.CompletedTask);

      _clientProxyMock
      .Setup(x => x.SendCoreAsync(
        "FoodUpdated",
        It.IsAny<object?[]>(),
        It.IsAny<CancellationToken>()))
      .Returns(Task.CompletedTask);

      _orderService = new OrderService(_orderRepositoryMock.Object, _menuRepositoryMock.Object, _eventPublisherMock.Object, _mapperMock.Object, _hubContextMock.Object);
    }
    
    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldReturnNull_WhenOrderDoesNotExist()
    {
      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync((Order?) null);

      var result = await _orderService.AddOrderItemToOrderAsync(1, 1);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldThrowException_WhenOrderIsNotOpen()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Completed
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.AddOrderItemToOrderAsync(1, 1));

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(x => x.GetMenuItemByMenuItemIdAsync(1), Times.Never);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldReturnNull_WhenMenuItemDoesNotExist()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1)).ReturnsAsync((MenuItem?) null);

      var result = await _orderService.AddOrderItemToOrderAsync(1, 1);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldThrowInvalidOperationException_WhenMenuItemIsUnavailable()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemStatus = MenuItemStatus.Unavailable
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1)).ReturnsAsync(menuItem);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.AddOrderItemToOrderAsync(1, 1));

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.GetAllOpenOrdersAsync(), Times.Never);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldThrowException_WhenInventoryRecordDoesNotExist()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open
      };

      var item = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1)).ReturnsAsync(item);

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync()).ReturnsAsync(new List<Order>{ order });

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.AddOrderItemToOrderAsync(1, 1));

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldThrowException_WhenInsufficientStock()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        OrderItemStatus = OrderItemStatus.Pending,
        MenuItemId = 1,
        Quantity = 7
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m,
      };

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 5
      };

      menuItem.InventoryItem = inventoryItem;
      order.OrderItems = new List<OrderItem> { orderItem };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1)).ReturnsAsync(menuItem);

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync()).ReturnsAsync(new List<Order> { order });

      var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.AddOrderItemToOrderAsync(1, 1));

      exception.Message.ShouldBe("Insufficient available stock.");

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldAddNewOrderItem_WhenStockIsAvailable()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 20
      };

      var orderDto = new OrderDto
      {
        OrderId = 1
      };

      menuItem.InventoryItem = inventoryItem;

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1)).ReturnsAsync(menuItem);

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync()).ReturnsAsync(new List<Order>());

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _orderService.AddOrderItemToOrderAsync(1, 1);

      result.ShouldNotBeNull();
      result.OrderId.ShouldBe(1);
      order.OrderItems.Count.ShouldBe(1);
      order.OrderItems.First().MenuItemId.ShouldBe(1);
      order.OrderItems.First().Quantity.ShouldBe(1);
      order.OrderItems.First().UnitPrice.ShouldBe(9.99m);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.GetAllOpenOrdersAsync(), Times.Once);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldIncrementExistingOrderItemQuantity_WhenStockIsAvailable()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        OrderItemStatus = OrderItemStatus.Pending,
        MenuItemId = 1,
        Quantity = 2
      };

      order.OrderItems = new List<OrderItem> { orderItem };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m
      };

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 4
      };

      var orderDto = new OrderDto
      {
        OrderId = 1
      };

      menuItem.InventoryItem = inventoryItem;

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1)).ReturnsAsync(menuItem);

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync()).ReturnsAsync(new List<Order> { order });

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _orderService.AddOrderItemToOrderAsync(1, 1);

      result.ShouldNotBeNull();
      order.OrderItems.Count.ShouldBe(1);
      order.OrderItems.First().MenuItemId.ShouldBe(1);
      order.OrderItems.First().Quantity.ShouldBe(3);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _menuRepositoryMock.Verify(x => x.GetMenuItemByMenuItemIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.GetAllOpenOrdersAsync(), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CompleteOrderAsync_ShouldReturnNull_WhenOrderDoesntExist()
    {
      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync((Order?) null);

      var result = await _orderService.CompleteOrderAsync(1);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task AddOrderItemToOrderAsync_ShouldOnlyReservePendingAndPreparingItems_WhenCheckingAvailableStock()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
        OrderItems = new List<OrderItem>
        {
          new OrderItem
          {
            OrderItemId = 1,
            OrderId = 1,
            MenuItemId = 1,
            Quantity = 2,
            OrderItemStatus = OrderItemStatus.Pending
          },
          new OrderItem
          {
            OrderItemId = 2,
            OrderId = 1,
            MenuItemId = 1,
            Quantity = 3,
            OrderItemStatus = OrderItemStatus.Preparing
          },
          new OrderItem
          {
            OrderItemId = 3,
            OrderId = 1,
            MenuItemId = 1,
            Quantity = 4,
            OrderItemStatus = OrderItemStatus.Ready
          },
          new OrderItem
          {
            OrderItemId = 4,
            OrderId = 1,
            MenuItemId = 1,
            Quantity = 1,
            OrderItemStatus = OrderItemStatus.Served
          }
        }
      };

      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 6
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        UnitPrice = 9.99m,
        InventoryItem = inventoryItem
      };

      var orderDto = new OrderDto
      {
        OrderId = 1
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1))
        .ReturnsAsync(order);

      _menuRepositoryMock.Setup(x => x.GetMenuItemByMenuItemIdAsync(1))
        .ReturnsAsync(menuItem);

      _orderRepositoryMock.Setup(x => x.GetAllOpenOrdersAsync())
        .ReturnsAsync(new List<Order> { order });

      _mapperMock.Setup(x => x.Map<OrderDto>(order))
        .Returns(orderDto);

      var result = await _orderService.AddOrderItemToOrderAsync(1, 1);

      result.ShouldNotBeNull();
      order.OrderItems.First(x => x.OrderItemStatus == OrderItemStatus.Pending)
        .Quantity.ShouldBe(3);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CompleteOrderAsync_ShouldThrowInvalidOperationException_WhenOrderIsNotOpen()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Completed
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.CompleteOrderAsync(1));

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);


      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CompleteOrderAsync_ShouldThrowException_WhenOrderHasNoItems()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
        OrderItems = new List<OrderItem>()
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.CompleteOrderAsync(1));

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CompleteOrderAsync_ShouldThrowException_WhenNotAllOrderItemsAreServed()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        OrderItemStatus = OrderItemStatus.Pending
      };

      order.OrderItems = new List<OrderItem>{ orderItem };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.CompleteOrderAsync(1));

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);


      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(),Times.Never);
    }

    [Fact]
    public async Task CompleteOrderAsync_ShouldCompleteOrder_WhenAllItemsAreServed()
    {
      var order = new Order
      {
        OrderId = 1,
        TableId = 1,
        OrderStatus = OrderStatus.Open
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        OrderItemStatus = OrderItemStatus.Served,
        UnitPrice = 9.99m,
        Quantity = 2
      };

      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Occupied
      };

      order.Table = table;

      order.OrderItems = new List<OrderItem>{ orderItem };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      var result = await _orderService.CompleteOrderAsync(1);

      result.ShouldNotBeNull();
      result.OrderId.ShouldBe(1);
      result.Total.ShouldBe(19.98m);
      order.OrderStatus.ShouldBe(OrderStatus.Completed);
      order.Table.TableStatus.ShouldBe(TableStatus.Available);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task CompleteOrderAsync_ShouldThrowInvalidOperationException_WhenTableDoesntExist()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        OrderItemStatus = OrderItemStatus.Served,
        UnitPrice = 9.99m,
        Quantity = 2
      };

      order.OrderItems = new List<OrderItem>{ orderItem };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.CompleteOrderAsync(1));

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetOrderByOrderIdAsync_ShouldReturnNull_WhenOrderDoesntExist()
    {
      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync((Order?) null);

      var result = await _orderService.GetOrderByOrderIdAsync(1);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetOrderByOrderIdAsync_ShouldReturnOrderDto_WhenOrderExists()
    {
      var order = new Order
      {
        OrderId = 1,
        TableId = 1,
        OrderStatus = OrderStatus.Open, 
      };

      var orderDto = new OrderDto
      {
        OrderId = 1,
        TableId = 1
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _orderService.GetOrderByOrderIdAsync(1);

      result.ShouldNotBeNull();
      result.OrderId.ShouldBe(1);
      result.TableId.ShouldBe(1);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetOrderByTableIdAsync_ShouldThrowInvalidOperationException_WhenTableIdIsZero()
    {
      int tableId = 0;

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.GetOrderByTableIdAsync(tableId));
    }

    [Fact]
    public async Task GetOrderByTableIdAsync_ShouldReturnNull_WhenOrderDoesntExist()
    {
      int tableId = 4;

      _orderRepositoryMock.Setup(x => x.GetOrderByTableIdAsync(tableId)).ReturnsAsync((Order?) null);

      var result = await _orderService.GetOrderByTableIdAsync(tableId);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderByTableIdAsync(tableId), Times.Once);
    }

    [Fact]
    public async Task GetOrderByTableIdAsync_ShouldReturnOrderDto_WhenOrderExists()
    {
      var order = new Order
      {
        OrderId = 1,
        TableId = 1
      };

      var orderDto = new OrderDto
      {
        OrderId = 1,
        TableId = 1,
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByTableIdAsync(order.TableId)).ReturnsAsync(order);

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _orderService.GetOrderByTableIdAsync(order.TableId);

      result.ShouldNotBeNull();
      result.OrderId.ShouldBe(1);
      result.TableId.ShouldBe(1);

      _orderRepositoryMock.Verify(x => x.GetOrderByTableIdAsync(order.TableId), Times.Once);

      _mapperMock.Verify(x => x.Map<OrderDto>(order), Times.Once);
    }

    [Fact]
    public async Task MarkOrderItemAsServedAsync_ShouldReturnNull_WhenOrderItemDoesntExist()
    {
      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync((OrderItem?) null);

      var result = await _orderService.MarkOrderItemAsServedAsync(1);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task MarkOrderItemAsServedAsync_ShouldThrowInvalidOperationException_WhenOrderItemIsNotReady()
    {
      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync(orderItem);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.MarkOrderItemAsServedAsync(orderItem.OrderItemId));

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task MarkOrderItemAsServedAsync_ShouldReturnOrderItemDto_WhenOrderItemIsReady()
    {
      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Ready
      };

      var orderItemDto = new OrderItemDto
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Served
      };

      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync(orderItem);

      _mapperMock.Setup(x => x.Map<OrderItemDto>(orderItem)).Returns(orderItemDto);

      var result = await _orderService.MarkOrderItemAsServedAsync(1);

      result.ShouldNotBeNull();
      result.OrderItemId.ShouldBe(1);
      orderItem.OrderItemStatus.ShouldBe(OrderItemStatus.Served);
      result.OrderItemStatus.ShouldBe(OrderItemStatus.Served);

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);

      _mapperMock.Verify(x => x.Map<OrderItemDto>(orderItem), Times.Once);
    }

    [Fact]
    public async Task SendOrderItemsToKitchenAsync_ShouldReturnNull_WhenOrderDoesntExist()
    {
      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync((Order?) null);

      var result = await _orderService.SendOrderItemsToKitchenAsync(1);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task SendOrderItemsToKitchenAsync_ShouldThrowInvalidOperationException_WhenOrderIsNotOpen()
    {

      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Completed
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.SendOrderItemsToKitchenAsync(1));

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task SendOrderItemsToKitchenAsync_ShouldThrowInvalidOperationException_WhenNoPendingItemsExist()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
        OrderItems = new List<OrderItem>()
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.SendOrderItemsToKitchenAsync(1));

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToKitchenEvent>()), Times.Never);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToBarEvent>()), Times.Never);   
    }

    [Fact]
    public async Task SendOrderItemsToKitchenAsync_ShouldPublishKitchenEvent_WhenOrderContainsPendingFoodItemsOnly()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
      };

      var orderItem1 = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        Quantity = 2,
        MenuItemId = 1,
        UnitPrice = 9.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

      var orderItem2 = new OrderItem
      {
        OrderItemId = 2,
        OrderId = 1,
        Quantity = 3,
        MenuItemId = 2,
        UnitPrice = 5.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

      var menuItem1 = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Soup Of The Day",
        CategoryId = 2
      };

      var menuItem2 = new MenuItem
      {
        MenuItemId = 2,
        MenuItemName = "Cheesey Fries",
        CategoryId = 2
      };

      orderItem1.MenuItem = menuItem1;
      orderItem2.MenuItem = menuItem2;

      order.OrderItems = new List<OrderItem>
      {
        orderItem1,
        orderItem2 
      };

      var orderDto = new OrderDto
      {
        OrderId = 1,
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _orderService.SendOrderItemsToKitchenAsync(1);

      result.ShouldNotBeNull();
      result.OrderId.ShouldBe(1);

      orderItem1.OrderItemStatus.ShouldBe(OrderItemStatus.Preparing);
      orderItem2.OrderItemStatus.ShouldBe(OrderItemStatus.Preparing);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToKitchenEvent>()), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToBarEvent>()), Times.Never);
 
      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);

      _hubContextMock.Verify(
      x => x.Clients.Group("Kitchen"),
      Times.Once);

      _clientProxyMock.Verify(
      x => x.SendCoreAsync(
          "FoodUpdated",
          It.IsAny<object?[]>(),
          It.IsAny<CancellationToken>()),
      Times.Once);

      _clientProxyMock.Verify(
      x => x.SendCoreAsync(
          "DrinksUpdated",
          It.IsAny<object?[]>(),
          It.IsAny<CancellationToken>()),
      Times.Never);
    }

    [Fact]
    public async Task SendOrderItemsToKitchenAsync_ShouldPublishBarEvent_WhenOrderContainsPendingDrinksOnly()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
      };

      var orderItem1 = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        Quantity = 2,
        MenuItemId = 1,
        UnitPrice = 2.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

      var orderItem2 = new OrderItem
      {
        OrderItemId = 2,
        OrderId = 1,
        Quantity = 3,
        MenuItemId = 2,
        UnitPrice = 1.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

      var menuItem1 = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Lager",
        CategoryId = 10
      };

      var menuItem2 = new MenuItem
      {
        MenuItemId = 2,
        MenuItemName = "Coca-Cola",
        CategoryId = 10
      };

      orderItem1.MenuItem = menuItem1;
      orderItem2.MenuItem = menuItem2;

      order.OrderItems = new List<OrderItem>
      {
        orderItem1,
        orderItem2 
      };

      var orderDto = new OrderDto
      {
        OrderId = 1,
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _orderService.SendOrderItemsToKitchenAsync(1);

      result.ShouldNotBeNull();
      result.OrderId.ShouldBe(1);

      orderItem1.OrderItemStatus.ShouldBe(OrderItemStatus.Preparing);
      orderItem2.OrderItemStatus.ShouldBe(OrderItemStatus.Preparing);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToBarEvent>()), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToKitchenEvent>()), Times.Never);
 
      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);

      _hubContextMock.Verify(
      x => x.Clients.Group("Bar"),
      Times.Once);

      _clientProxyMock.Verify(
      x => x.SendCoreAsync(
          "DrinksUpdated",
          It.IsAny<object?[]>(),
          It.IsAny<CancellationToken>()),
      Times.Once);

      _clientProxyMock.Verify(
      x => x.SendCoreAsync(
          "FoodUpdated",
          It.IsAny<object?[]>(),
          It.IsAny<CancellationToken>()),
      Times.Never);
    }

    [Fact]
    public async Task SendOrderItemsToKitchenAsync_ShouldPublishBothEvents_WhenOrderContainsPendingFoodAndDrinks()
    {
      var order = new Order
      {
        OrderId = 1,
        OrderStatus = OrderStatus.Open,
      };

      var orderItem1 = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        Quantity = 2,
        MenuItemId = 1,
        UnitPrice = 2.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

      var orderItem2 = new OrderItem
      {
        OrderItemId = 2,
        OrderId = 1,
        Quantity = 3,
        MenuItemId = 2,
        UnitPrice = 1.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

      var menuItem1 = new MenuItem
      {
        MenuItemId = 1,
        MenuItemName = "Lager",
        CategoryId = 10
      };

      var menuItem2 = new MenuItem
      {
        MenuItemId = 2,
        MenuItemName = "Soup Of The Day",
        CategoryId = 2
      };

      orderItem1.MenuItem = menuItem1;
      orderItem2.MenuItem = menuItem2;

      order.OrderItems = new List<OrderItem>
      {
        orderItem1,
        orderItem2 
      };

      var orderDto = new OrderDto
      {
        OrderId = 1,
      };

      _orderRepositoryMock.Setup(x => x.GetOrderByOrderIdAsync(1)).ReturnsAsync(order);

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _orderService.SendOrderItemsToKitchenAsync(1);

      result.ShouldNotBeNull();
      result.OrderId.ShouldBe(1);

      orderItem1.OrderItemStatus.ShouldBe(OrderItemStatus.Preparing);
      orderItem2.OrderItemStatus.ShouldBe(OrderItemStatus.Preparing);

      _orderRepositoryMock.Verify(x => x.GetOrderByOrderIdAsync(1), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToBarEvent>()), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderSentToKitchenEvent>()), Times.Once);
 
      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);

      _hubContextMock.Verify(
      x => x.Clients.Group("Bar"),
      Times.Once);

      _hubContextMock.Verify(
      x => x.Clients.Group("Kitchen"),
      Times.Once);

      _clientProxyMock.Verify(
      x => x.SendCoreAsync(
          "DrinksUpdated",
          It.IsAny<object?[]>(),
          It.IsAny<CancellationToken>()),
      Times.Once);

      _clientProxyMock.Verify(
      x => x.SendCoreAsync(
          "FoodUpdated",
          It.IsAny<object?[]>(),
          It.IsAny<CancellationToken>()),
      Times.Once);
    }

    [Fact]
    public async Task MarkOrderItemAsReadyAsync_ShouldReturnNull_WhenOrderItemDoesntExist()
    {
      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync((OrderItem?) null);

      var result = await _orderService.MarkOrderItemAsReadyAsync(1);

      result.ShouldBeNull();

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task MarkOrderItemAsReadyAsync_ShouldThrowInvalidOperationException_WhenOrderItemIsAlreadyReady()
    {
      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Ready
      };

      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync(orderItem);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.MarkOrderItemAsReadyAsync(1));

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task MarkOrderItemAsReadyAsync_ShouldReturnOrderItemDto_WhenOrderItemExists()
    {
      var inventoryItem = new InventoryItem
      {
        InventoryItemId = 1,
        MenuItemId = 1,
        StockQuantity = 10
      };

      var menuItem = new MenuItem
      {
        MenuItemId = 1,
        InventoryItem = inventoryItem
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        MenuItemId = 1,
        MenuItem = menuItem,
        Quantity = 2,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItemDto = new OrderItemDto
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Ready
      };

      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync(orderItem);

      _mapperMock.Setup(x => x.Map<OrderItemDto>(orderItem)).Returns(orderItemDto);

      var result = await _orderService.MarkOrderItemAsReadyAsync(1);

      result.ShouldNotBeNull();
      result.OrderItemId.ShouldBe(1);
      result.OrderItemStatus.ShouldBe(OrderItemStatus.Ready);
      
      inventoryItem.StockQuantity.ShouldBe(8);
      
      orderItem.OrderItemStatus.ShouldBe(OrderItemStatus.Ready);

      _mapperMock.Verify(x => x.Map<OrderItemDto>(orderItem), Times.Once);

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task PublishOrderItemReadyAsync_ShouldReturnFalse_WhenOrderItemDoesntExist()
    {
      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync((OrderItem?) null);

      var result = await _orderService.PublishOrderItemReadyAsync(1);

      result.ShouldBeFalse();

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task PublishOrderItemReadyAsync_ShouldThrowInvalidOperationException_WhenOrderItemIsNotPreparing()
    {
      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Pending
      };

      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync(orderItem);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.PublishOrderItemReadyAsync(1));

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderItemReadyEvent>()), Times.Never);
    }

    [Fact]
    public async Task PublishOrderItemReadyAsync_ShouldPublishOrderItemReadyEvent_WhenOrderItemIsPreparing()
    {
      var orderItem = new OrderItem
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      _orderRepositoryMock.Setup(x => x.GetOrderItemByIdAsync(1)).ReturnsAsync(orderItem);

      var result = await _orderService.PublishOrderItemReadyAsync(1);

      result.ShouldBe(true);

      _orderRepositoryMock.Verify(x => x.GetOrderItemByIdAsync(1), Times.Once);

      _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<OrderItemReadyEvent>()), Times.Once);
    }
  }
}