using System.Net;
using System.Net.Http.Json;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Tests.Helpers;
using Shouldly;

namespace RestaurantPosSystem.Tests.Integration
{
  public class AuthApiIntegrationTests
  {
    [Fact]
    public async Task Login_ReturnsOkAndToken_WhenCredentialsAreValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
      {
        Email = "admin@test.com",
        Password = "TestAdmin123!"
      });

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var token = await response.Content.ReadAsStringAsync();

      token.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenCredentialsAreInvalid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
      {
        Email = "testemail@example.com",
        Password = "TestEmailPassword123!"
      });

      response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AdminEndpoint_ReturnsForbidden_WhenUserIsNotAdmin()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsWaiterAsync(client);

      var response = await client.GetAsync("/api/admin/inventoryItems");

      response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
  }
}