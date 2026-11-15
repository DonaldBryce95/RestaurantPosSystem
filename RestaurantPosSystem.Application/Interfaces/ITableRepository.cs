using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Interfaces
{
  public interface ITableRepository
  {

    Task<IEnumerable<Table>> GetAllTablesAsync();

    Task<Table?> GetTableByTableIdAsync(int tableId);

    Task SaveChangesAsync();
  }
}