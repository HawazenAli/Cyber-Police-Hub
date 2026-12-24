using Microsoft.AspNetCore.Mvc;
using CPH.Domain.Interfaces;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var (success, message, user) = await _authService.RegisterAsync(
                request.FullName,
                request.Email,
                request.PasswordHash,
                request.UserType,
                request.ResidencyStatus,
                request.NationalId,
                request.IqamaNumber,
                request.BadgeNumber,
                request.Department);

            if (!success)
            {
                return BadRequest(new { message });
            }

            return Ok(new { message, userId = user!.UserId, userType = user.UserType });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _authService.LoginAsync(request.Email, request.Password);
            if (user == null)
            {
                return Unauthorized(new { message = "البريد الإلكتروني أو كلمة المرور غير صحيحة" });
            }

            return Ok(new
            {
                message = "تم تسجيل الدخول بنجاح",
                userId = user.UserId,
                fullName = user.FullName,
                userType = user.UserType
            });
        }
    }

    public class RegisterDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string UserType { get; set; } = "victim";
        public string? ResidencyStatus { get; set; }
        public string? NationalId { get; set; }
        public string? IqamaNumber { get; set; }
        public string? BadgeNumber { get; set; }
        public string? Department { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
