using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CPH.Api.Models;

namespace CPH.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly CphDbContext _context;

        public AuthController(CphDbContext context)
        {
            _context = context;
        }

        // 1. تسجيل حساب جديد (Register)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User newUser)
        {
            if (await _context.Users.AnyAsync(u => u.Email == newUser.Email))
            {
                return BadRequest(new { message = "البريد الإلكتروني مسجل مسبقاً" });
            }

            if (string.IsNullOrEmpty(newUser.UserId))
            {
                newUser.UserId = Guid.NewGuid().ToString();
            }

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إنشاء الحساب بنجاح", userId = newUser.UserId, userType = newUser.UserType });
        }

        // 2. تسجيل الدخول (Login)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.PasswordHash == request.Password);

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

    public class LoginRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}