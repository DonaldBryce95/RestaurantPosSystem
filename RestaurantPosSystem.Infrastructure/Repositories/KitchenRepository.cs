using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;

namespace RestaurantPosSystem.Infrastructure.Repositories
{
  public class KitchenRepository : IKitchenRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public KitchenRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<IEnumerable<OrderItem>> GetAllPreparingOrderItemsAsync()
    {
      return await _dbContext.OrderItems.Include(oi => oi.Order).Include(oi => oi.MenuItem).Where(oi => oi.OrderItemStatus == OrderItemStatus.Preparing && oi.MenuItem != null && oi.MenuItem.CategoryId != 10).AsNoTracking().ToListAsync();
    }
  }
}