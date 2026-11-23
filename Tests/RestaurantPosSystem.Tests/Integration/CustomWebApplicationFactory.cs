using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RestaurantPosSystem.Infrastructure.Data;
using Microsoft.Extensions.Logging;
using MassTransit;
using RestaurantPosSystem.Tests.Helpers;

namespace RestaurantPosSystem.Tests.Integration
{
  public class CustomWebApplicationFactory : WebApplicationFactory<Program>
  {
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
      builder.ConfigureLogging(logging =>
      {
        logging.ClearProviders();
      });
      
      builder.ConfigureServices(services =>
      {
        services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
        services.RemoveAll<ApplicationDbContext>();
        services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

        var dbConnection = new SqliteConnection("Data Source=:memory:");
        dbConnection.Open();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
          options.UseSqlite(dbConnection);
        });

        services.AddMassTransitTestHarness(x =>
        {
          x.SetTestTimeouts(
            testTimeout: TimeSpan.FromSeconds(30),
            testInactivityTimeout: TimeSpan.FromSeconds(10)
          );
        });
      });
    }

    public void InitializeDatabase()
    {
      using var scope = Services.CreateScope();

      var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

      db.Database.EnsureCreated();

      RestaurantDataSeeder.SeedAsync(db).GetAwaiter().GetResult();
    }
  }
}