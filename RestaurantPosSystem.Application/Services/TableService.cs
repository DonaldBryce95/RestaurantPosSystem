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
  }
}