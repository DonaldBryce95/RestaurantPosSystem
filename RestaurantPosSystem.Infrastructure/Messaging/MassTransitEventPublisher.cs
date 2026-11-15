using MassTransit;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Infrastructure.Messaging
{
  public class MassTransitEventPublisher : IEventPublisher
  {
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
    {
      _publishEndpoint = publishEndpoint;
    }
    public async Task PublishAsync<T>(T message) where T : class
    {
      await _publishEndpoint.Publish(message);
    }
  }
}