using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface ITableService
  {
    Task<IEnumerable<TableDto>> GetAllTablesAsync();

    Task<TableDto?> GetTableByTableIdAsync(int tableId);

    Task<OrderDto?> AssignTableAsync(int tableId);

    Task<TableDto> CreateTableAsync(CreateTableDto createTableDto);

    Task<TableDto?> UpdateTableAsync(int tableId, UpdateTableDto updateTableDto);

    Task<bool> DeleteTableAsync(int tableId);
  }
}