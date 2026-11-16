using AutoMapper;
using Moq;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Application.Services;
using RestaurantPosSystem.Domain.Entities;
using Shouldly;

namespace RestaurantPosSystem.Tests.Unit
{
  public class KitchenServiceTests
  {
    private readonly Mock<IKitchenRepository> _kitchenRepositoryMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly KitchenService _kitchenService;

    public KitchenServiceTests()
    {
      _kitchenRepositoryMock = new Mock<IKitchenRepository>();
      _mapperMock = new Mock<IMapper>();

      _kitchenService = new KitchenService(_kitchenRepositoryMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetAllPreparingItems_ShouldReturnEmptyList_WhenNoPreparingItemsExists()
    {
      _kitchenRepositoryMock.Setup(x => x.GetAllPreparingOrderItemsAsync()).ReturnsAsync(new List<OrderItem>());

      var result = await _kitchenService.GetAllPreparingOrderItemsAsync();

      result.ShouldBeEmpty();

      _kitchenRepositoryMock.Verify(x => x.GetAllPreparingOrderItemsAsync(),Times.Once);
    }

    [Fact]
    public async Task GetAllPreparingItemsAsync_ShouldReturnOneKitchenOrderDto_WhenOrderContainsMultiplePreparingItems()
    {

      var order = new Order
      {
        OrderId = 1,
        TableId = 1,
        OrderStatus = OrderStatus.Open
      };

      var orderItem1 = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        Order = order,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem2 = new OrderItem
      {
        OrderItemId = 2,
        OrderId = 1,
        Order = order,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem1Dto = new OrderItemDto
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem2Dto = new OrderItemDto
      {
        OrderItemId = 2,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      _kitchenRepositoryMock.Setup(x => x.GetAllPreparingOrderItemsAsync()).ReturnsAsync(new List<OrderItem>{ orderItem1, orderItem2});

      _mapperMock.Setup(x => x.Map<List<OrderItemDto>>(It.IsAny<IEnumerable<OrderItem>>())).Returns(new List<OrderItemDto>
      {
        orderItem1Dto,
        orderItem2Dto
      });

      var result = await _kitchenService.GetAllPreparingOrderItemsAsync();

      result.ShouldNotBeNull();
      result.Count().ShouldBe(1);

      var kitchenOrderResult = result.Single();

      kitchenOrderResult.OrderId.ShouldBe(1);
      kitchenOrderResult.TableId.ShouldBe(1);
      kitchenOrderResult.OrderItems.Count.ShouldBe(2);


      kitchenOrderResult.OrderItems.Select(x => x.OrderItemId).ShouldBe(new[] { 1, 2 });

      _kitchenRepositoryMock.Verify(x => x.GetAllPreparingOrderItemsAsync(), Times.Once);

      _mapperMock.Verify(x => x.Map<List<OrderItemDto>>(It.IsAny<IEnumerable<OrderItem>>()), Times.Once);
    }

    [Fact]
    public async Task GetAllPreparingItemsAsync_ShouldReturnTwoKitchenOrderDtos_WhenItemsBelongToDifferentOrders()
    {

      var order1 = new Order
      {
        OrderId = 1,
        TableId = 1,
        OrderStatus = OrderStatus.Open
      };

      var order2 = new Order
      {
        OrderId = 2,
        TableId = 2,
        OrderStatus = OrderStatus.Open
      };

      var orderItem1 = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        Order = order1,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem2 = new OrderItem
      {
        OrderItemId = 2,
        OrderId = 1,
        Order = order1,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem3 = new OrderItem
      {
        OrderItemId = 3,
        OrderId = 2,
        Order = order2,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem4 = new OrderItem
      {
        OrderItemId = 4,
        OrderId = 2,
        Order = order2,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem1Dto = new OrderItemDto
      {
        OrderItemId = 1,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem2Dto = new OrderItemDto
      {
        OrderItemId = 2,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem3Dto = new OrderItemDto
      {
        OrderItemId = 3,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem4Dto = new OrderItemDto
      {
        OrderItemId = 4,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      _kitchenRepositoryMock.Setup(x => x.GetAllPreparingOrderItemsAsync()).ReturnsAsync(new List<OrderItem>{ orderItem1, orderItem2, orderItem3, orderItem4});

      _mapperMock.SetupSequence(x => x.Map<List<OrderItemDto>>(It.IsAny<IEnumerable<OrderItem>>())).Returns(new List<OrderItemDto>
      {
        orderItem1Dto,
        orderItem2Dto
      })
      .Returns(new List<OrderItemDto>
      {
        orderItem3Dto,
        orderItem4Dto
      });

      var result = await _kitchenService.GetAllPreparingOrderItemsAsync();

      result.ShouldNotBeNull();
      result.Count().ShouldBe(2);

      var kitchenOrderResult1 = result.First();
      var kitchenOrderResult2 = result.Last();

      kitchenOrderResult1.OrderId.ShouldBe(1);
      kitchenOrderResult1.TableId.ShouldBe(1);
      kitchenOrderResult1.OrderItems.Count.ShouldBe(2);

      kitchenOrderResult2.OrderId.ShouldBe(2);
      kitchenOrderResult2.TableId.ShouldBe(2);
      kitchenOrderResult2.OrderItems.Count.ShouldBe(2);

      _kitchenRepositoryMock.Verify(x => x.GetAllPreparingOrderItemsAsync(), Times.Once);

      _mapperMock.Verify(x => x.Map<List<OrderItemDto>>(It.IsAny<IEnumerable<OrderItem>>()), Times.Exactly(2));
    }
  }
}