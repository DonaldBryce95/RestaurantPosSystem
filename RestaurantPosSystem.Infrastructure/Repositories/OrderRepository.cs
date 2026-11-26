using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Application.Exceptions;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;

namespace RestaurantPosSystem.Infrastructure.Repositories
{
  public class OrderRepository : IOrderRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public OrderRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Order> CreateOrderAsync(int tableId)
    {
      var order = new Order
      {
        TableId = tableId
      };

      await _dbContext.AddAsync(order);

      return order;
    }

    public async Task<IEnumerable<Order>> GetAllOpenOrdersAsync()
    {
      return await _dbContext.Orders.Include(o => o.OrderItems).AsNoTracking().Where(o => o.OrderStatus == OrderStatus.Open).ToListAsync();
    }

    public async Task<Order?> GetOrderByOrderIdAsync(int orderId)
    {
      return await _dbContext.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem).Include(o => o.Table).FirstOrDefaultAsync( o => o.OrderId == orderId);
    }

    public async Task<Order?> GetOrderByTableIdAsync(int tableId)
    {
      return await _dbContext.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem).FirstOrDefaultAsync(o => o.TableId == tableId && o.OrderStatus == OrderStatus.Open);
    }

    public async Task<OrderItem?> GetOrderItemByIdAsync(int orderItemId)
    {
      return await _dbContext.OrderItems.Include(oi => oi.MenuItem).ThenInclude(mi => mi!.InventoryItem).FirstOrDefaultAsync(oi => oi.OrderItemId == orderItemId);
    }

    public async Task SaveChangesAsync()
    {
      try
      {
        await _dbContext.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException ex)
      {
        throw new ConcurrencyException("The record has been modified by another request. Please refresh and try again.", ex);
      }
    }
  }
}