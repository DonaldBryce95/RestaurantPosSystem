using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Services
{
  public class TableService : ITableService
  {
    private readonly ITableRepository _tableRepository;

    private readonly IOrderRepository _orderRepository;

    private readonly IMapper _mapper;

    public TableService(ITableRepository tableRepository, IMapper mapper, IOrderRepository orderRepository)
    {
      _tableRepository = tableRepository;
      _mapper = mapper;
      _orderRepository = orderRepository;
    }

    public async Task<OrderDto?> AssignTableAsync(int tableId)
    {
      var table = await _tableRepository.GetTableByTableIdAsync(tableId);

      if(table == null)
      {
        return null;
      }

      if(table.TableStatus == TableStatus.Occupied)
      {
        throw new InvalidOperationException($"Table {tableId} cannot be assigned because it is occupied.");
      }

      table.TableStatus = TableStatus.Occupied;

      var newOrder = await _orderRepository.CreateOrderAsync(table.TableId);

      await _tableRepository.SaveChangesAsync();

      return _mapper.Map<OrderDto>(newOrder);
    }

    public async Task<TableDto> CreateTableAsync(CreateTableDto createTableDto)
    {
      if(createTableDto == null)
      {
        throw new ArgumentNullException(nameof(createTableDto));
      }

      var table = new Table
      {
        TableStatus = TableStatus.Available,
        Capacity = createTableDto.Capacity
      };

      var createdTable = await _tableRepository.CreateTableAsync(table);

      return _mapper.Map<TableDto>(createdTable);
    }

    public async Task<bool> DeleteTableAsync(int tableId)
    {
      var table = await _tableRepository.GetTableByTableIdAsync(tableId);

      if(table == null)
      {
        return false;
      }

      if(table.TableStatus == TableStatus.Occupied || table.Orders.Any())
      {
        throw new InvalidOperationException("Unable to delete table because it's occupied or has existing orders.");
      }

      var result = await _tableRepository.DeleteTableAsync(table);

      return result;
    }

    public async Task<IEnumerable<TableDto>> GetAllTablesAsync()
    {
      var tables = await _tableRepository.GetAllTablesAsync();

      return _mapper.Map<IEnumerable<TableDto>>(tables);
    }

    public async Task<TableDto?> GetTableByTableIdAsync(int tableId)
    {
      var table = await _tableRepository.GetTableByTableIdAsync(tableId);

      if(table == null)
      {
        return null;
      }

      return _mapper.Map<TableDto>(table);
    }

    public async Task<TableDto?> UpdateTableAsync(int tableId, UpdateTableDto updateTableDto)
    {
      if(updateTableDto == null)
      {
        throw new ArgumentNullException(nameof(updateTableDto));
      }
      
      var existingTable = await _tableRepository.GetTableByTableIdAsync(tableId);

      if (existingTable == null)
      {
        return null;
      }

      existingTable.Capacity = updateTableDto.Capacity;

      var updatedTable = await _tableRepository.UpdateTableAsync(existingTable);

      return _mapper.Map<TableDto>(updatedTable);
    }
  }
}