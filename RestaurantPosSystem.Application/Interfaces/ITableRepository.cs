using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface ITableRepository
  {

    Task<IEnumerable<Table>> GetAllTablesAsync();

    Task<Table?> GetTableByTableIdAsync(int tableId);

    Task<Table> CreateTableAsync(Table table);

    Task<Table> UpdateTableAsync(Table table);

    Task<bool> DeleteTableAsync(Table table);

    Task SaveChangesAsync();
  }
}