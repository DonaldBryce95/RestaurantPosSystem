using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;

namespace RestaurantPosSystem.Infrastructure.Repositories
{
  public class TableRepository : ITableRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public TableRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<IEnumerable<Table>> GetAllTablesAsync()
    {
      return await _dbContext.Tables.AsNoTracking().ToListAsync();
    }

    public async Task<Table?> GetTableByTableIdAsync(int tableId)
    {
      return await _dbContext.Tables.FirstOrDefaultAsync(t => t.TableId == tableId);
    }

    public async Task SaveChangesAsync()
    {
      await _dbContext.SaveChangesAsync();
    }
  }
}