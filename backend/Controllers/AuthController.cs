using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.DTOs;
using backend.Interfaces;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly IUserRepository _userRepo;
    public AuthController(IConfiguration config, IUserRepository userRepo)
    {
        _config = config;
        _userRepo = userRepo;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequestDTO loginRequestDTO)
    {
        User foundUser = _userRepo.GetUserWithUsername(loginRequestDTO.Username)!;
        if (foundUser == null || !Crypto.Verify(loginRequestDTO.Password, foundUser.Password))
        {
            return Unauthorized("Invalid Credentials!");
        }

        var claims = new[]
        {
            new Claim("username", foundUser.Username),
            new Claim("userId", foundUser.UserId),
            new Claim(ClaimTypes.Role, "User"),
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(60),
            signingCredentials: creds
        );

        return Ok(
            new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            }
        );

    }
}