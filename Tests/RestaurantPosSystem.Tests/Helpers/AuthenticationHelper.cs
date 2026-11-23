using System.Net.Http.Headers;
using System.Net.Http.Json;
using RestaurantPosSystem.Application.Dtos;

namespace RestaurantPosSystem.Tests.Helpers
{
  public class AuthenticationHelper
  {
    public static async Task AuthenticateAsAdminAsync(HttpClient client)
    {
      var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
      {
        Email = "admin@test.com",
        Password = "TestAdmin123!"
      });

      loginResponse.EnsureSuccessStatusCode();

      var token = await loginResponse.Content.ReadAsStringAsync();

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public static async Task AuthenticateAsWaiterAsync(HttpClient client)
    {
      var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
      {
        Email = "waiter@test.com",
        Password = "TestWaiter123!"
      });

      loginResponse.EnsureSuccessStatusCode();

      var token = await loginResponse.Content.ReadAsStringAsync();

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
  }
}