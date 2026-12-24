using CPH.Domain.Entities;
using CPH.Domain.Interfaces;

namespace CPH.Services;

public class AuthService : IAuthService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<Investigator> _investigatorRepository;

    public AuthService(
        IGenericRepository<User> userRepository,
        IGenericRepository<Investigator> investigatorRepository)
    {
        _userRepository = userRepository;
        _investigatorRepository = investigatorRepository;
    }

    public async Task<(bool Success, string Message, User? User)> RegisterAsync(
        string fullName, string email, string passwordHash, string userType,
        string? residencyStatus, string? nationalId, string? iqamaNumber,
        string? badgeNumber, string? department)
    {
        var existing = await _userRepository.FindAsync(u => u.Email == email);
        if (existing.Any())
        {
            return (false, "البريد الإلكتروني مسجل مسبقاً", null);
        }

        var newUser = new User
        {
            UserId = Guid.NewGuid().ToString(),
            FullName = fullName,
            Email = email,
            PasswordHash = passwordHash,
            UserType = userType,
            ResidencyStatus = residencyStatus,
            NationalId = nationalId,
            IqamaNumber = iqamaNumber,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(newUser);

        if (userType == "investigator")
        {
            var investigator = new Investigator
            {
                InvestigatorId = Guid.NewGuid().ToString(),
                UserId = newUser.UserId,
                BadgeNumber = badgeNumber ?? "INV-000",
                Department = department ?? "الجرائم الإلكترونية",
                CasesSolved = 0
            };
            await _investigatorRepository.AddAsync(investigator);
        }

        await _userRepository.SaveChangesAsync();
        return (true, "تم إنشاء الحساب بنجاح", newUser);
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        var users = await _userRepository.FindAsync(u => u.Email == email && u.PasswordHash == password);
        return users.FirstOrDefault();
    }
}
