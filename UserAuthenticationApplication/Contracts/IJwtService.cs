using UserAuthenticationDomain.Entities;

namespace UserAuthenticationApplication.Contracts;

public interface IJwtService
{
    public string GenerateToke(string userId, string userName, string role);
    public Session GenerateRefreshToken(int userId, string deviceInfo);
}
