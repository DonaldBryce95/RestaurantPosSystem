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
using RestaurantPosSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace RestaurantPosSystem.Tests.Integration
{
  public class CustomWebApplicationFactory : WebApplicationFactory<Program>
  {
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
      builder.UseEnvironment("Testing");
      
      builder.ConfigureLogging(logging =>
      {
        logging.ClearProviders();
      });

      builder.ConfigureAppConfiguration((context, configuration) =>
      {
        var testSettings = new Dictionary<string, string?>
        {
          ["SeedAdmin:Email"] = "admin@test.com",
          ["SeedAdmin:Password"] = "TestAdmin123!",
          ["Jwt:Key"] = "TestOnlySigningKey12345678901234567890"
        };

        configuration.AddInMemoryCollection(testSettings);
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

      var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
      var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

      IdentitySeeder.SeedAsync(userManager, roleManager, scope.ServiceProvider.GetRequiredService<IConfiguration>()).GetAwaiter().GetResult();

      var waiter = new ApplicationUser
      {
        UserName = "waiter@test.com",
        Email = "waiter@test.com"
      };

      var result = userManager.CreateAsync(waiter, "TestWaiter123!").GetAwaiter().GetResult();

      if (!result.Succeeded)
      {
        throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
      }

      var roleResult = userManager.AddToRoleAsync(waiter, "Waiter").GetAwaiter().GetResult();

      if (!roleResult.Succeeded)
      {
        throw new InvalidOperationException(string.Join(", ", roleResult.Errors.Select(e => e.Description)));
      }

      RestaurantDataSeeder.SeedAsync(db).GetAwaiter().GetResult();
    }
  }
}