using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Application.Services
{
  public class BarService : IBarService
  {
    private readonly IBarRepository _barRepository;

    private readonly IOrderService _orderService;

    private readonly IMapper _mapper;

    public BarService(IBarRepository barRepository, IOrderService orderService, IMapper mapper)
    {
      _barRepository = barRepository;
      _orderService = orderService;
      _mapper = mapper;
    }

    public async Task<IEnumerable<KitchenOrderDto>> GetAllPreparingDrinksAsync()
    {
      var drinks = await _barRepository.GetPreparingDrinksAsync();

      return drinks.GroupBy(d => d.OrderId).Select(group => new KitchenOrderDto
      {
        OrderId = group.Key,
        TableId = group.First().Order!.TableId,
        OrderItems = _mapper.Map<List<OrderItemDto>>(group)
      });
    }

    public async Task<bool> PublishOrderItemReadyAsync(int orderItemId)
    {
      return await _orderService.PublishOrderItemReadyAsync(orderItemId);
    }
  }
}