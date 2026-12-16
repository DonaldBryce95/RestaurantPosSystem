using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace RestaurantPosSystem.Application.Hubs
{
  [Authorize(Roles = "Bartender,Chef,Admin")]
  public class RestaurantHub : Hub
  {
    public async Task JoinBar()
    {
      if (Context.User?.IsInRole("Bartender") == true ||
      Context.User?.IsInRole("Admin") == true)
      {
        await Groups.AddToGroupAsync(Context.ConnectionId, "Bar");
      }
    }
    public async Task JoinKitchen()
    {
      if (Context.User?.IsInRole("Chef") == true ||
      Context.User?.IsInRole("Admin") == true)
      {
        await Groups.AddToGroupAsync(Context.ConnectionId, "Kitchen");
      }
    }
  }
}