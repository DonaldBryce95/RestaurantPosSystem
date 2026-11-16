using AutoMapper;
using Moq;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Application.Services;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;
using Shouldly;

namespace RestaurantPosSystem.Tests.Unit;

public class BarServiceTests
{

    private readonly Mock<IBarRepository> _barRepositoryMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly Mock<IOrderService> _orderServiceMock;

    private readonly BarService _barService;

    public BarServiceTests()
    {
        _barRepositoryMock = new Mock<IBarRepository>();
        _orderServiceMock = new Mock<IOrderService>();
        _mapperMock = new Mock<IMapper>();

        _barService = new BarService(_barRepositoryMock.Object, _orderServiceMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetAllPreparingDrinksShouldReturn_KitchenOrderDto_WhenDataIsValid()
    {
        var order1 = new Order
        {
            OrderId = 1,
            TableId = 1,
            OrderStatus = OrderStatus.Open,
            OrderItems = new List<OrderItem>()
        };

        var order2 = new Order
        {
            OrderId = 2,
            TableId = 2,
            OrderStatus = OrderStatus.Open,
            OrderItems = new List<OrderItem>()
        };

        var order3 = new Order
        {
            OrderId = 3,
            TableId = 3,
            OrderStatus = OrderStatus.Open,
            OrderItems = new List<OrderItem>()
        };

        var itemDto1 = new OrderItemDto
        {
            OrderId = 1,
            MenuItemId = 1,
            Quantity = 2
        };

        var itemDto2 = new OrderItemDto
        {
            OrderId = 1,
            MenuItemId = 2,
            Quantity = 3
        };

        var itemDto3 = new OrderItemDto
        {
            OrderId = 2,
            MenuItemId = 2,
            Quantity = 3
        };

        var itemDto4 = new OrderItemDto
        {
            OrderId = 2,
            MenuItemId = 4,
            Quantity = 2
        };

        var itemDto5 = new OrderItemDto
        {
            OrderId = 3,
            MenuItemId = 2,
            Quantity = 1
        };

        var itemDto6 = new OrderItemDto
        {
            OrderId = 3,
            MenuItemId = 4,
            Quantity = 2
        };

        var orderItem1 = new OrderItem
        {
            OrderId = 1,
            Order = order1,
            MenuItemId = 1,
            Quantity = 2,
            UnitPrice = 15.99m,
            OrderItemStatus = OrderItemStatus.Preparing
        };

        var orderItem2 = new OrderItem
        {
            OrderId = 1,
            Order = order1,
            MenuItemId = 2,
            Quantity = 3,
            UnitPrice = 9.99m,
            OrderItemStatus = OrderItemStatus.Preparing
        };

        order1.OrderItems.Add(orderItem1);
        order1.OrderItems.Add(orderItem2);

        var orderItem3 = new OrderItem
        {
            OrderId = 2,
            Order = order2,
            MenuItemId = 2,
            Quantity = 3,
            UnitPrice = 11.99m,
            OrderItemStatus = OrderItemStatus.Preparing
        };

        var orderItem4 = new OrderItem
        {
            OrderId = 2,
            Order = order2,
            MenuItemId = 4,
            Quantity = 2,
            UnitPrice = 19.99m,
            OrderItemStatus = OrderItemStatus.Preparing
        };

        order2.OrderItems.Add(orderItem3);
        order2.OrderItems.Add(orderItem4);

        var orderItem5 = new OrderItem
        {
            OrderId = 3,
            Order = order3,
            MenuItemId = 2,
            Quantity = 1,
            UnitPrice = 11.99m,
            OrderItemStatus = OrderItemStatus.Preparing
        };

        var orderItem6 = new OrderItem
        {
            OrderId = 3,
            Order = order3,
            MenuItemId = 4,
            Quantity = 2,
            UnitPrice = 29.99m,
            OrderItemStatus = OrderItemStatus.Preparing
        };

        order3.OrderItems.Add(orderItem5);
        order3.OrderItems.Add(orderItem6);

        _barRepositoryMock.Setup(x => x.GetPreparingDrinksAsync()).ReturnsAsync(new List<OrderItem>
        {
            orderItem1,
            orderItem2,
            orderItem3,
            orderItem4,
            orderItem5,
            orderItem6,
        });

        _mapperMock.SetupSequence(x => x.Map<List<OrderItemDto>>(It.IsAny<object>())).Returns(new List<OrderItemDto>
        {
            itemDto1,
            itemDto2
        })
        .Returns(new List<OrderItemDto>
        {
            itemDto3,
            itemDto4
        })
        .Returns(new List<OrderItemDto>
        {
            itemDto5,
            itemDto6
        });

        var result = (await _barService.GetAllPreparingDrinksAsync()).ToList();

        result.Count().ShouldBe(3);

        result.Select(x => x.OrderId).ShouldBe(new[] { 1, 2, 3 });

        result.Select(x => x.OrderItems.Count).ShouldBe(new[] { 2, 2, 2 });

        result.Select(x => x.TableId).ShouldBe(new[] { 1, 2, 3 });

        result.SelectMany(x => x.OrderItems).Select(x => x.OrderId).ShouldBe(new[] { 1, 1, 2, 2, 3, 3 });
    }

    [Fact]
    public async Task PublishOrderItemReadyAsync_ShouldReturnTrue_WhenOrderServiceReturnsTrue()
    {
        _orderServiceMock.Setup(x => x.PublishOrderItemReadyAsync(1)).ReturnsAsync(true);

        var result = await _barService.PublishOrderItemReadyAsync(1);

        result.ShouldBe(true);

        _orderServiceMock.Verify(x => x.PublishOrderItemReadyAsync(1), Times.Once);
    }

    [Fact]
    public async Task PublishOrderItemReadyAsync_ShouldReturnFalse_WhenOrderServiceReturnsFalse()
    {
        _orderServiceMock.Setup(x => x.PublishOrderItemReadyAsync(1)).ReturnsAsync(false);

        var result = await _barService.PublishOrderItemReadyAsync(1);

        result.ShouldBe(false);

        _orderServiceMock.Verify(x => x.PublishOrderItemReadyAsync(1), Times.Once);
    }
}
