using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace RestaurantPosSystem.Infrastructure.Identity
{
  public class IdentitySeeder
  {
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager, IConfiguration configuration)
    {
      string[] roles = { "Admin", "Waiter", "Chef", "Bartender" };

      foreach (var role in roles)
      {
        if (!await roleManager.RoleExistsAsync(role))
        {
          await roleManager.CreateAsync(new IdentityRole(role));
        }
      }

      var adminEmail = configuration["SeedAdmin:Email"];
      var adminPassword = configuration["SeedAdmin:Password"];

      if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
      {
        throw new InvalidOperationException("Seed admin credentials are not configured.");
      }

      var admin = await userManager.FindByEmailAsync(adminEmail);

      if (admin == null)
      {
        admin = new ApplicationUser
        {
          UserName = adminEmail,
          Email = adminEmail,
          EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, adminPassword);

        if (!result.Succeeded)
        {
          throw new Exception($"Failed to create admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
      }

      if (!await userManager.IsInRoleAsync(admin, "Admin"))
      {
        var result = await userManager.AddToRoleAsync(admin, "Admin");

        if (!result.Succeeded)
        {
          throw new Exception($"Failed to assign Admin role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
      }
    }
  }
}