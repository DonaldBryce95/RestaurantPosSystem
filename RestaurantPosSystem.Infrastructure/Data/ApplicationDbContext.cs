using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Identity;

namespace RestaurantPosSystem.Infrastructure.Data
{
  public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
      
    }

    public DbSet<Table> Tables { get; set; } = null!;

    public DbSet<Order> Orders { get; set; } = null!;

    public DbSet<OrderItem> OrderItems { get; set; } = null!;

    public DbSet<Category> Categories { get; set; } = null!;

    public DbSet<MenuItem> MenuItems { get; set; } = null!;

    public DbSet<Inventory> Inventories { get; set; } = null!;

    public DbSet<InventoryItem> InventoryItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      if (Database.IsSqlServer())
      {
        modelBuilder.Entity<Table>().Property(t => t.RowVersion).IsRowVersion();
      }
      else
      {
        modelBuilder.Entity<Table>().Property(t => t.RowVersion).IsConcurrencyToken().ValueGeneratedNever();
      }

      if (Database.IsSqlServer())
      {
        modelBuilder.Entity<InventoryItem>().Property(t => t.RowVersion).IsRowVersion();
      }
      else
      {
        modelBuilder.Entity<InventoryItem>().Property(t => t.RowVersion).IsConcurrencyToken().ValueGeneratedNever();
      }

      modelBuilder.Entity<Inventory>().HasMany(i => i.InventoryItems).WithOne(ii => ii.Inventory).HasForeignKey(ii => ii.InventoryId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<InventoryItem>().HasOne(ii => ii.MenuItem).WithOne(mi => mi.InventoryItem).HasForeignKey<InventoryItem>(ii => ii.MenuItemId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Category>().HasMany(c => c.MenuItems).WithOne(mi => mi.Category).HasForeignKey(mi => mi.CategoryId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<MenuItem>().HasMany(mi => mi.OrderItems).WithOne(oi => oi.MenuItem).HasForeignKey(oi => oi.MenuItemId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Order>().HasMany(o => o.OrderItems).WithOne(oi => oi.Order).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Table>().HasMany(t => t.Orders).WithOne(o => o.Table).HasForeignKey(o => o.TableId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<MenuItem>().Property(mi => mi.UnitPrice).HasPrecision(18, 2);

      modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
    }
  }
}