using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using System.Threading.Tasks;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Логин и пароль обязательны" });
        }

        // Ищем пользователя в базе
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == request.Username);

        // В реальном проекте пароли нужно хэшировать, но для курсового сравним напрямую
        if (user == null || user.Password != request.Password)
        {
            return Unauthorized(new { message = "Неверный логин или пароль" });
        }

        return Ok(new { message = "Успешный вход", userId = user.Id, username = user.Name });
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}