using UserAuthenticationDomain.Entities;

namespace UserAuthenticationApplication.Contracts;

public interface IUserSessionRepository
{
    public Task<int> UpdateSession(Session session);
}