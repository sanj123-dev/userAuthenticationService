using Microsoft.AspNetCore.Mvc;
using UserAuthenticationApplication.Contracts;
using UserAuthenticationApplication.Dtos;

namespace UserAuthenticationAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost("create")]
    public async Task<ActionResult<string>> CreateNewUser([FromBody] UserDto request)
    {
        if (string.IsNullOrEmpty(request.FirstName) &&
            string.IsNullOrEmpty(request.Email) &&
            string.IsNullOrEmpty(request.HashedPassword))
            return Ok("All fields are required!");
        var res = await userService.Create(request);
        return Ok(res);
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return Ok("All fields are required!");
        return Ok(await userService.Login(username, password, HttpContext.Connection.LocalIpAddress.ToString()));
    }
}