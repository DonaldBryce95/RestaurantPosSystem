using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Application.Exceptions;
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

    public async Task<Table> CreateTableAsync(Table table)
    {
      await _dbContext.Tables.AddAsync(table);

      await _dbContext.SaveChangesAsync();

      return table;
    }

    public async Task<bool> DeleteTableAsync(Table table)
    {
      _dbContext.Tables.Remove(table);

      await _dbContext.SaveChangesAsync();

      return true;
    }

    public async Task<IEnumerable<Table>> GetAllTablesAsync()
    {
      return await _dbContext.Tables.AsNoTracking().ToListAsync();
    }

    public async Task<Table?> GetTableByTableIdAsync(int tableId)
    {
      return await _dbContext.Tables.Include(t => t.Orders).FirstOrDefaultAsync(t => t.TableId == tableId);
    }

    public async Task SaveChangesAsync()
    {
      try
      {
        await _dbContext.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException ex)
      {
        throw new ConcurrencyException("The table has been modified by another request. Please refresh and try again.", ex);
      }
    }

    public async Task<Table> UpdateTableAsync(Table table)
    {
      _dbContext.Tables.Update(table);

      await _dbContext.SaveChangesAsync();

      return table;
    }
  }
}