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
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "البريد الإلكتروني مسجل مسبقاً" });
            }

            var newUser = new User
            {
                UserId = Guid.NewGuid().ToString(),
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = request.PasswordHash,
                UserType = request.UserType,
                ResidencyStatus = request.ResidencyStatus,
                NationalId = request.NationalId,
                IqamaNumber = request.IqamaNumber,
                CreatedAt = DateTime.UtcNow
            };

          _context.Users.Add(newUser);

            if (request.UserType == "investigator")
            {
                var investigator = new Investigator
                {
                    InvestigatorId = Guid.NewGuid().ToString(),
                    UserId = newUser.UserId,
                    BadgeNumber = request.BadgeNumber ?? "INV-000",
                    Department = request.Department ?? "الأدلة الرقمية",
                    CasesSolved = 0
                };
                _context.Investigators.Add(investigator);
            }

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