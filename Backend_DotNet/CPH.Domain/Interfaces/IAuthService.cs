using CPH.Domain.Entities;

namespace CPH.Domain.Interfaces;

public interface IAuthService
{
    Task<(bool Success, string Message, User? User)> RegisterAsync(
        string fullName, string email, string passwordHash, string userType,
        string? residencyStatus, string? nationalId, string? iqamaNumber,
        string? badgeNumber, string? department);

    Task<User?> LoginAsync(string email, string password);
}
