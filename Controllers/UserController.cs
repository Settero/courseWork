using CourseWork.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using CourseWork.Dtos;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CourseWork.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _jwtSettings;

    public UserController(UserManager<User> userManager, IConfiguration config)
    {
        _userManager = userManager;
        _jwtSettings = config.GetSection("Jwt");
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new User { UserName = dto.Email, Email = dto.Email, DisplayName = dto.DisplayName };
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));
        return Ok(new { message = "User registered successfully" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        var passwordValid = await _userManager.CheckPasswordAsync(user!, dto.Password);

        if ((!passwordValid) || (user is null))
        { return Unauthorized("Invalid email or password"); }
        var jwtHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtSettings["Key"]!);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.DisplayName)
            }),

            Expires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_jwtSettings["Lifetime"])),

            Issuer = _jwtSettings["Issuer"],
            Audience = _jwtSettings["Audience"],

            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            )
        };

        var token = jwtHandler.CreateToken(tokenDescriptor);
        var jwt = jwtHandler.WriteToken(token);

        return Ok(new { token = jwt });
    }
}