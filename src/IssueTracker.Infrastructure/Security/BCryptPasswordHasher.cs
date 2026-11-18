using IssueTracker.Application.Services;

namespace IssueTracker.Infrastructure.Security;

/// <summary>
/// Хэширование и проверка паролей с помощью BCrypt.
/// </summary>
public sealed class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(
            password,
            passwordHash);
    }
}