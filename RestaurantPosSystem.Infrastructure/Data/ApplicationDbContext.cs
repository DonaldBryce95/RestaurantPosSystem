using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Infrastructure.Data
{
  public class ApplicationDbContext : DbContext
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

      modelBuilder.Entity<Inventory>().HasMany(i => i.InventoryItems).WithOne(ii => ii.Inventory).HasForeignKey(ii => ii.InventoryId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<InventoryItem>().HasOne(ii => ii.MenuItem).WithOne(mi => mi.InventoryItem).HasForeignKey<InventoryItem>(ii => ii.MenuItemId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Category>().HasMany(c => c.MenuItems).WithOne(mi => mi.Category).HasForeignKey(mi => mi.CategoryId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<MenuItem>().HasMany(mi => mi.OrderItems).WithOne(oi => oi.MenuItem).HasForeignKey(oi => oi.MenuItemId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Order>().HasMany(o => o.OrderItems).WithOne(oi => oi.Order).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Table>().HasMany(t => t.Orders).WithOne(o => o.Table).HasForeignKey(o => o.TableId).OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Table>().HasData(
        new Table { TableId = 1, Capacity = 4, TableStatus = TableStatus.Available},
        new Table { TableId = 2, Capacity = 4, TableStatus = TableStatus.Available},
        new Table { TableId = 3, Capacity = 4, TableStatus = TableStatus.Available},
        new Table { TableId = 4, Capacity = 4, TableStatus = TableStatus.Occupied},
        new Table { TableId = 5, Capacity = 4, TableStatus = TableStatus.Occupied},
        new Table { TableId = 6, Capacity = 4, TableStatus = TableStatus.Available},
        new Table { TableId = 7, Capacity = 4, TableStatus = TableStatus.Occupied},
        new Table { TableId = 8, Capacity = 4, TableStatus = TableStatus.Available}
      );

      modelBuilder.Entity<Category>().HasData(
        new Category { CategoryId = 1, CategoryName = "Starters"},
        new Category { CategoryId = 2, CategoryName = "Mains"},
        new Category { CategoryId = 3, CategoryName = "Desserts"},
        new Category { CategoryId = 4, CategoryName = "Drinks"},
        new Category { CategoryId = 5, CategoryName = 
        "Sides"}
      );

      modelBuilder.Entity<MenuItem>().Property(mi => mi.UnitPrice).HasPrecision(18, 2);

      modelBuilder.Entity<MenuItem>().HasData(
        new MenuItem { MenuItemId = 1, CategoryId = 1, MenuItemName = "Soup Of The Day", Description = "Please Enquire For Today's Fresh Soup", UnitPrice = 11.99m},
        new MenuItem { MenuItemId = 2, CategoryId = 1, MenuItemName = "Crispy Chicken Tenders", Description = "Delicious Fresh Chicken Tenders", UnitPrice = 9.99m},
        new MenuItem { MenuItemId = 3, CategoryId = 1, MenuItemName = "Mac & Cheese Square", Description = "Delicious fresh Mac & Cheese Square", UnitPrice = 9.99m},
        new MenuItem { MenuItemId = 4, CategoryId = 1, MenuItemName = "Hummus", Description = "Delicious Hummus Served With Fresh Bread", UnitPrice = 8.99m},
        new MenuItem { MenuItemId = 5, CategoryId = 1, MenuItemName = "Mixed Cheese Board", Description = "Fresh Cheese Selection", UnitPrice = 12.99m},

        new MenuItem { MenuItemId = 6, CategoryId = 2, MenuItemName = "Traditional Burger & Fries", Description = "Delicious Burger Served With Fries", UnitPrice = 22.99m},
        new MenuItem { MenuItemId = 7, CategoryId = 2, MenuItemName = "T-Bone Steak", Description = "T-Bone Steak, Served With Fries & Salad", UnitPrice = 32.99m},
        new MenuItem { MenuItemId = 8, CategoryId = 2, MenuItemName = "RibEye Steak", Description = "RibEye Steak, Served With Fries & Salad", UnitPrice = 30.99m},
        new MenuItem { MenuItemId = 9, CategoryId = 2, MenuItemName = "Spaghetti Bolognese", Description = "Fresh Spaghetti Bolognese", UnitPrice = 18.99m},
        new MenuItem { MenuItemId = 10, CategoryId = 2, MenuItemName = "Lasagne", Description = "Fresh Lasagne, Served With Garlic Bread", UnitPrice = 19.99m},

        new MenuItem { MenuItemId = 11, CategoryId = 3, MenuItemName = "Three Scoop Ice Cream", Description = "Choose Your Flavours: Strawberry, Chocolate, Vanilla and Mint Choc-Chip", UnitPrice = 3.99m},
        new MenuItem { MenuItemId = 12, CategoryId = 3, MenuItemName = "Petit Gateau", Description = "Petit Gateau, Served With Vanilla Ice Cream", UnitPrice = 6.99m},
        new MenuItem { MenuItemId = 13, CategoryId = 3, MenuItemName = "Caramel Cheesecake", Description = "Fresh Caramel Cheesecake, Served With Ice Cream Or Fresh Cream", UnitPrice = 7.99m},
        new MenuItem { MenuItemId = 14, CategoryId = 3, MenuItemName = "Ice Cream Sundae", Description = "Choose Your Flavours: Strawberry, Chocolate, Vanilla and Mint Choc-Chip", UnitPrice = 11.99m},
        new MenuItem { MenuItemId = 15, CategoryId = 3, MenuItemName = "Pudin", Description = "Fresh Pudin, Served With Ice Cream Or Fresh Cream", UnitPrice = 5.99m},

        new MenuItem { MenuItemId = 16, CategoryId = 4, MenuItemName = "Spring Water", Description = "Bottled Spring Water", UnitPrice = 1.99m},
        new MenuItem { MenuItemId = 17, CategoryId = 4, MenuItemName = "Sparkling Water", Description = "Bottled Sparkling Water", UnitPrice = 1.99m},
        new MenuItem { MenuItemId = 18, CategoryId = 4, MenuItemName = "Brahma Lager", Description = "Brahma Lager, 500ml", UnitPrice = 2.99m},
        new MenuItem { MenuItemId = 19, CategoryId = 4, MenuItemName = "Original Lager", Description = "Original Lager, 500ml", UnitPrice = 2.99m},
        new MenuItem { MenuItemId = 20, CategoryId = 4, MenuItemName = "Soda", Description = "Choice Of: Coca-Cola, Coca-Cola Zero, Guarana, Guarana Zero Sprite, Sprite Zero Fanta, Fanta Zero ", UnitPrice = 1.09m},

        new MenuItem { MenuItemId = 21, CategoryId = 5, MenuItemName = "Halloumi Fries", Description = "Delicious Fresh Halloumi Fries", UnitPrice = 11.99m},
        new MenuItem { MenuItemId = 22, CategoryId = 5, MenuItemName = "Garlic Bread", Description = "Delicious Fresh Garlic Bread", UnitPrice = 9.99m},
        new MenuItem { MenuItemId = 23, CategoryId = 5, MenuItemName = "French Fries", Description = "Delicious French Fries", UnitPrice = 4.99m},
        new MenuItem { MenuItemId = 24, CategoryId = 5, MenuItemName = "Corn On The Cob", Description = "Delicious Fresh Corn On The Cob, Served With Butter", UnitPrice = 3.99m},
        new MenuItem { MenuItemId = 25, CategoryId = 5, MenuItemName = "Coleslaw", Description = "Delicious Fresh Coleslaw", UnitPrice = 2.99m}
      );

      modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);

      modelBuilder.Entity<InventoryItem>().HasData(
        new InventoryItem { InventoryItemId = 1, InventoryId = 1, MenuItemId = 1, StockQuantity = 35},
        new InventoryItem { InventoryItemId = 2, InventoryId = 1, MenuItemId = 2, StockQuantity = 36},
        new InventoryItem { InventoryItemId = 3, InventoryId = 1, MenuItemId = 3, StockQuantity = 45},
        new InventoryItem { InventoryItemId = 4, InventoryId = 1, MenuItemId = 4, StockQuantity = 50},
        new InventoryItem { InventoryItemId = 5, InventoryId = 1, MenuItemId = 5, StockQuantity = 58},
        new InventoryItem { InventoryItemId = 6, InventoryId = 1, MenuItemId = 6, StockQuantity = 62},
        new InventoryItem { InventoryItemId = 7, InventoryId = 1, MenuItemId = 7, StockQuantity = 47},
        new InventoryItem { InventoryItemId = 8, InventoryId = 1, MenuItemId = 8, StockQuantity = 60},
        new InventoryItem { InventoryItemId = 9, InventoryId = 1, MenuItemId = 9, StockQuantity = 92},
        new InventoryItem { InventoryItemId = 10, InventoryId = 1, MenuItemId = 10, StockQuantity = 40},
        new InventoryItem { InventoryItemId = 11, InventoryId = 1, MenuItemId = 11, StockQuantity = 78},
        new InventoryItem { InventoryItemId = 12, InventoryId = 1, MenuItemId = 12, StockQuantity = 55},
        new InventoryItem { InventoryItemId = 13, InventoryId = 1, MenuItemId = 13, StockQuantity = 72},
        new InventoryItem { InventoryItemId = 14, InventoryId = 1, MenuItemId = 14, StockQuantity = 41},
        new InventoryItem { InventoryItemId = 15, InventoryId = 1, MenuItemId = 15, StockQuantity = 43},
        new InventoryItem { InventoryItemId = 16, InventoryId = 1, MenuItemId = 16, StockQuantity = 29},
        new InventoryItem { InventoryItemId = 17, InventoryId = 1, MenuItemId = 17, StockQuantity = 65},
        new InventoryItem { InventoryItemId = 18, InventoryId = 1, MenuItemId = 18, StockQuantity = 34},
        new InventoryItem { InventoryItemId = 19, InventoryId = 1, MenuItemId = 19, StockQuantity = 42},
        new InventoryItem { InventoryItemId = 20, InventoryId = 1, MenuItemId = 20, StockQuantity = 86},
        new InventoryItem { InventoryItemId = 21, InventoryId = 1, MenuItemId = 21, StockQuantity = 82},
        new InventoryItem { InventoryItemId = 22, InventoryId = 1, MenuItemId = 22, StockQuantity = 91},
        new InventoryItem { InventoryItemId = 23, InventoryId = 1, MenuItemId = 23, StockQuantity = 23},
        new InventoryItem { InventoryItemId = 24, InventoryId = 1, MenuItemId = 24, StockQuantity = 67},
        new InventoryItem { InventoryItemId = 25, InventoryId = 1, MenuItemId = 25, StockQuantity = 76}
      );

      modelBuilder.Entity<Inventory>().HasData(
        new Inventory { InventoryId = 1 }
      );
    }
  }
}