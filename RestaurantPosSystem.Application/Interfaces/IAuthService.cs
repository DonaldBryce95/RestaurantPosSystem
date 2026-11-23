using RestaurantPosSystem.Application.Dtos;

namespace  RestaurantPosSystem.Application.Interfaces
{
  public interface IAuthService
  {
    Task<string?> LoginAsync(LoginDto loginDto);

    Task<bool> CreateEmployeeAsync(EmployeeCredentialDto employeeCredentialDto);
  }
}
