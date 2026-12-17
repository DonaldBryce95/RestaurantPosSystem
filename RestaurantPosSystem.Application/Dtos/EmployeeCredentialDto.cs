using System.ComponentModel.DataAnnotations;

namespace RestaurantPosSystem.Application.Dtos
{
  public class EmployeeCredentialDto
  {
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Role { get; set; } = string.Empty;
  }
}