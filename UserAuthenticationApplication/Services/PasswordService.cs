using Microsoft.AspNetCore.Identity;
using UserAuthenticationApplication.Contracts;

namespace UserAuthenticationApplication.Services;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<string> _passwordHasher = new();

    public string HashedPassword(string password)
    {
        return _passwordHasher.HashPassword(null, password);
    }

    public bool VerifyPassword(string providedPassword, string hashedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(null, hashedPassword, providedPassword);
        return result == PasswordVerificationResult.Success;

    }
}
