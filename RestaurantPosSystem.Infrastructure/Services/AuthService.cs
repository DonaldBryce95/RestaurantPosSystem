using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace RestaurantPosSystem.Infrastructure.Services
{
  public class AuthService : IAuthService
  {
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly IConfiguration _configuration;

    public AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager)
    {
      _userManager = userManager;
      _configuration = configuration;
      _roleManager = roleManager;
    }

    public async Task<bool> CreateEmployeeAsync(EmployeeCredentialDto employeeCredentialDto)
    {
      var roleExists = await _roleManager.RoleExistsAsync(employeeCredentialDto.Role);

      if (!roleExists)
      {
        return false;
      }

      var user = new ApplicationUser
      {
        Email = employeeCredentialDto.Email,
        UserName = employeeCredentialDto.Email
      };

      var newUser = await _userManager.CreateAsync(user, employeeCredentialDto.Password);

      if(!newUser.Succeeded)
      {
        return false;
      }

      var role = await _userManager.AddToRoleAsync(user, employeeCredentialDto.Role);

      if (!role.Succeeded)
      {
        await _userManager.DeleteAsync(user);

        return false;
      }
      
      return true;
    }

    public async Task<string?> LoginAsync(LoginDto loginDto)
    {
      var user = await _userManager.FindByEmailAsync(loginDto.Email);

      if(user == null)
      {
        return null;
      }

      var result = await _userManager.CheckPasswordAsync(user, loginDto.Password);

      if(!result)
      {
        return null;
      }

      var roles = await _userManager.GetRolesAsync(user);

      var claims = new List<Claim>
      {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email!)
      };

      foreach(var role in roles)
      {
        claims.Add(new Claim(ClaimTypes.Role, role));
      }

      var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

      var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

      var token = new JwtSecurityToken(
        issuer: _configuration["Jwt:Issuer"],
        audience: _configuration["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddHours(2),
        signingCredentials: credentials
      );

      var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

      return tokenString;
    }
  }
}