using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ZKCleanAuth.Application.Interfaces;
using ZKCleanAuth.Domain.Entities;
using ZKCleanAuth.Domain.ValueObjects;
using ZKCleanAuth.Presentation.Models;
using LoginRequest = ZKCleanAuth.Presentation.Models.LoginRequest;
using RegisterRequest = ZKCleanAuth.Presentation.Models.RegisterRequest;

namespace ZKCleanAuth.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;

        public AuthController(IUserRepository userRepository, IAuthService authService)
        {
            _userRepository = userRepository;
            _authService = authService;
        }

        [Authorize]
        [HttpGet("test")]
        public IActionResult Test() => Ok("Auth OK");

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null || !_authService.VerifyPassword(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            var token = _authService.GenerateToken(user);
            return Ok(new AuthResponse
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(1)
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return Conflict(new { message = "Email already in use." });
            }

            var hashedPassword = _authService.HashPassword(request.Password);
            var user = new User(
                username: request.Username,
                email: Email.Create(request.Email),
                passwordHash: hashedPassword
            );

            await _userRepository.AddAsync(user);

            return Ok(new { message = "User registered successfully." });
        }
    }
}
