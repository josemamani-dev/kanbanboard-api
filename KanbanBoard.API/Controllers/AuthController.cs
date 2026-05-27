using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.UseCases;
using KanbanBoard.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthUseCases _authUseCases;
        private readonly JwtHelper _jwtHelper;

        public AuthController(AuthUseCases authUseCases, JwtHelper jwtHelper)
        {
            _authUseCases = authUseCases;
            _jwtHelper = jwtHelper;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = await _authUseCases.RegisterAsync(dto);
            if (user == null)
                return BadRequest(new { message = "El email ya está registrado." });

            return Ok(new AuthResponseDto
            {
                Token = _jwtHelper.GenerateToken(user),
                Name = user.Name,
                Email = user.Email
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _authUseCases.LoginAsync(dto);
            if (user == null)
                return Unauthorized(new { message = "Email o contraseña incorrectos." });

            return Ok(new AuthResponseDto
            {
                Token = _jwtHelper.GenerateToken(user),
                Name = user.Name,
                Email = user.Email
            });
        }
    }
}