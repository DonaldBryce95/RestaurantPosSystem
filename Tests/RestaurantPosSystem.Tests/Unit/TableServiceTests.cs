using AutoMapper;
using Moq;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Application.Services;
using RestaurantPosSystem.Domain.Entities;
using Shouldly;

namespace RestaurantPosSystem.Tests.Unit
{
  public class TableServiceTests
  {
    private readonly Mock<ITableRepository> _tableRepositoryMock;

    private readonly Mock<IOrderRepository> _orderRepositoryMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly TableService _tableService;

    public TableServiceTests()
    {
      _tableRepositoryMock = new Mock<ITableRepository>();
      _orderRepositoryMock = new Mock<IOrderRepository>();
      _mapperMock = new Mock<IMapper>();

      _tableService = new TableService(_tableRepositoryMock.Object, _mapperMock.Object, _orderRepositoryMock.Object);
    }

    [Fact]
    public async Task AssignTableAsync_ShouldReturnNull_WhenTableDoesntExist()
    {
      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync((Table?) null);

      var result = await _tableService.AssignTableAsync(1);

      result.ShouldBeNull();

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _tableRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);

      _orderRepositoryMock.Verify(x => x.CreateOrderAsync(1), Times.Never);
    }

    [Fact]
    public async Task AssignTableAsync_ShouldThrowInvalidOperationException_WhenTableIsOccupied()
    {

      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Occupied
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync(table);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _tableService.AssignTableAsync(1));

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _tableRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task AssignTableAsync_ShouldReturnOrderDto_WhenTableIsAvailable()
    {
      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Available
      };

      var order = new Order
      {
        OrderId = 1,
        TableId = 1,
        OrderStatus = OrderStatus.Open
      };

      var orderDto = new OrderDto
      {
        OrderId = 1,
        TableId = 1
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync(table);

      _orderRepositoryMock.Setup(x => x.CreateOrderAsync(table.TableId)).ReturnsAsync(order);

      _mapperMock.Setup(x => x.Map<OrderDto>(order)).Returns(orderDto);

      var result = await _tableService.AssignTableAsync(1);

      result.ShouldNotBeNull();
      result.TableId.ShouldBe(1);
      result.OrderId.ShouldBe(1);
      table.TableStatus.ShouldBe(TableStatus.Occupied);

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _orderRepositoryMock.Verify(x => x.CreateOrderAsync(table.TableId), Times.Once);

      _mapperMock.Verify(x => x.Map<OrderDto>(order), Times.Once);

      _tableRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllTablesAsync_ShouldReturnAListOfTables_WhenTablesExist()
    {
      var tables = new List<Table>
      {
        new Table
        {
          TableId = 1,
          TableStatus = TableStatus.Occupied
        },
        new Table
        {
          TableId = 2,
          TableStatus = TableStatus.Occupied
        }
      };

      var tablesDto = new List<TableDto>
      {
        new TableDto
        {
          TableId = 1,
          TableStatus = TableStatus.Occupied
        },
        new TableDto
        {
          TableId = 2,
          TableStatus = TableStatus.Occupied
        }
      };

      _tableRepositoryMock.Setup(x => x.GetAllTablesAsync()).ReturnsAsync(tables);

      _mapperMock.Setup(x => x.Map<IEnumerable<TableDto>>(tables)).Returns(tablesDto);

      var result = await _tableService.GetAllTablesAsync();
      
      result.Count().ShouldBe(2);
      result.Select(x => x.TableId).ShouldBe(new[] { 1, 2 });

      _tableRepositoryMock.Verify(x => x.GetAllTablesAsync(), Times.Once);

      _mapperMock.Verify(x => x.Map<IEnumerable<TableDto>>(tables), Times.Once);
    }

    [Fact]
    public async Task GetTableByTableIdAsync_ShouldReturnNull_WhenTableDoesntExist()
    {
      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync((Table?) null);

      var result = await _tableService.GetTableByTableIdAsync(1);

      result.ShouldBeNull();

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetTableByTableIdAsync_ShouldReturnTableDto_WhenTableExists()
    {

      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Occupied
      };

      var tableDto = new TableDto
      {
        TableId = 1,
        TableStatus = TableStatus.Occupied
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync(table);

      _mapperMock.Setup(x => x.Map<TableDto>(table)).Returns(tableDto);

      var result = await _tableService.GetTableByTableIdAsync(1);

      result.ShouldNotBeNull();
      result.TableId.ShouldBe(1);
      result.TableStatus.ShouldBe(TableStatus.Occupied);

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _mapperMock.Verify(x => x.Map<TableDto>(table), Times.Once);
    }

    [Fact]
    public async Task CreateTableAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      await Assert.ThrowsAsync<ArgumentNullException>(() => _tableService.CreateTableAsync(null!));
    }

    [Fact]
    public async Task CreateTableAsync_ShouldReturnTableDto_WhenDataIsValid()
    {
      var createTableDto = new CreateTableDto
      {
        Capacity = 4
      };

      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Available,
        Capacity = createTableDto.Capacity
      };

      _tableRepositoryMock.Setup(r => r.CreateTableAsync(It.IsAny<Table>())).ReturnsAsync(table);

      _mapperMock.Setup(m => m.Map<TableDto>(It.IsAny<Table>())).Returns(new TableDto
      {
        TableId = 1,
        Capacity = 4,
        TableStatus = TableStatus.Available
      });

      var result = await _tableService.CreateTableAsync(createTableDto);

      result.TableId.ShouldBe(1);
      result.Capacity.ShouldBe(4);
      result.TableStatus.ShouldBe(TableStatus.Available);

      _tableRepositoryMock.Verify(r => r.CreateTableAsync(It.Is<Table>(t => t.Capacity == 4 && t.TableStatus == TableStatus.Available)), Times.Once);

      _mapperMock.Verify(m => m.Map<TableDto>(It.IsAny<Table>()), Times.Once);
    }

    [Fact]
    public async Task UpdateTableAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      int tableId = 1;

      await Assert.ThrowsAsync<ArgumentNullException>(() => _tableService.UpdateTableAsync(tableId, null!));
    }

    [Fact]
    public async Task UpdateTableAsync_ReturnsNull_WhenTableDoesntExist()
    {
      var updateTableDto = new UpdateTableDto
      {
        Capacity = 5
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync((Table?) null);

      var result = await _tableService.UpdateTableAsync(1, updateTableDto);

      result.ShouldBeNull();

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task UpdateTableAsync_ShouldReturnDto_WhenDataIsValid()
    {
      var updateTableDto = new UpdateTableDto
      {
        Capacity = 5
      };

      var table = new Table
      {
        TableId = 1,
        Capacity = 4,
        TableStatus = TableStatus.Available
      };

      var tableDto = new TableDto
      {
        TableId = 1,
        TableStatus = TableStatus.Available,
        Capacity = 5
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync(table);

      _tableRepositoryMock.Setup(x => x.UpdateTableAsync(It.IsAny<Table>())).ReturnsAsync(table);

      _mapperMock.Setup(x => x.Map<TableDto>(It.IsAny<Table>())).Returns(tableDto);

      var result = await _tableService.UpdateTableAsync(1, updateTableDto);

      result.ShouldNotBeNull();
      result.TableId.ShouldBe(1);
      result.Capacity.ShouldBe(5);
      result.TableStatus.ShouldBe(TableStatus.Available);

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _mapperMock.Verify(x => x.Map<TableDto>(It.IsAny<Table>()), Times.Once);

      _tableRepositoryMock.Verify(x => x.UpdateTableAsync(It.Is<Table>(t => t.TableId == 1 && t.Capacity == 5 && t.TableStatus == TableStatus.Available)), Times.Once);
    }

    [Fact]
    public async Task DeleteTableAsync_ShouldReturnFalse_WhenTableDoesntExist()
    {
      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync((Table?) null);

      var result = await _tableService.DeleteTableAsync(1);

      result.ShouldBeFalse();

      _tableRepositoryMock.Verify(x => x.DeleteTableAsync(It.IsAny<Table>()),Times.Never);
    }

    [Fact]
    public async Task DeleteTableAsync_ShouldThrowInvalidOperationException_WhenTableIsOccupied()
    {
      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Occupied
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync(table);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _tableService.DeleteTableAsync(1));

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _tableRepositoryMock.Verify(x => x.DeleteTableAsync(It.IsAny<Table>()),Times.Never);
    }

    [Fact]
    public async Task DeleteTableAsync_ShouldThrowInvalidOperationException_WhenTableHasOrders()
    {

      var order = new Order
      {
        OrderId = 1,
      };

      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Available,
        Orders = new List<Order>
        {
          order
        }
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync(table);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _tableService.DeleteTableAsync(1));

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _tableRepositoryMock.Verify(x => x.DeleteTableAsync(It.IsAny<Table>()),Times.Never);
    }

    [Fact]
    public async Task DeleteTableAsync_ReturnsTrue_WhenDataIsValid()
    {
      var table = new Table
      {
        TableId = 1,
        TableStatus = TableStatus.Available,
      };

      _tableRepositoryMock.Setup(x => x.GetTableByTableIdAsync(1)).ReturnsAsync(table);

      _tableRepositoryMock.Setup(x => x.DeleteTableAsync(It.IsAny<Table>())).ReturnsAsync(true);

      var result = await _tableService.DeleteTableAsync(1);

      result.ShouldBeTrue();

      _tableRepositoryMock.Verify(x => x.GetTableByTableIdAsync(1), Times.Once);

      _tableRepositoryMock.Verify(x => x.DeleteTableAsync(It.IsAny<Table>()),Times.Once);
    }
  } 
}