using Microsoft.AspNetCore.Mvc;
using TestProject.Services.AuthService;

namespace TestProject.Controller;

[ApiController]
[Route("/api/auth")]
public class AuthController : ControllerBase
{
    public AuthService service { get; set; }
    public AuthController(AuthService service)
    {
        this.service = service;
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest login)
    {
        string res = await service.Login(login.Name);
        if (res == "Incorrect name") return BadRequest(res);
        return Ok(res);
    }
}

public record LoginRequest(string Name);