using backend.DTOs;
using backend.Models;
using backend.Services;
using backend.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Xml;
namespace backend.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private IUserRepository _repo;

    public UserController(IUserRepository repo)
    {
        _repo = repo;
    }

    [HttpPost("create")]
    public IActionResult CreateUser(CreateUserRequestDTO createUserDTO)
    {
        string userId = UUID.GenerateUUID();
        User user = new User
        {
            UserId = userId,
            Username = createUserDTO.Username,
            Password = Crypto.Hash(createUserDTO.Password)
        };

        _repo.Create(user);

        return Created(
            $"/users/{user.UserId}",
             new
             {
                 message = "user created",
                 user = new
                 {
                     userId,
                     username = createUserDTO.Username
                 }
             }
        );
    }

    [Authorize]
    [HttpGet()]
    public IActionResult GetMsg()
    {
        return Ok("hi");
    }

}