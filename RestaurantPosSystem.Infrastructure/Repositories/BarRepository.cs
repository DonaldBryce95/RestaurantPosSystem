using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;

namespace RestaurantPosSystem.Infrastructure.Repositories
{
  public class BarRepository : IBarRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public BarRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<IEnumerable<OrderItem>> GetPreparingDrinksAsync()
    {
      return await _dbContext.OrderItems.Include(oi => oi.Order).Include(oi => oi.MenuItem).Where(oi => oi.MenuItem != null && oi.MenuItem.CategoryId == 10 && oi.OrderItemStatus == OrderItemStatus.Preparing).AsNoTracking().ToListAsync();
    }
  }
}