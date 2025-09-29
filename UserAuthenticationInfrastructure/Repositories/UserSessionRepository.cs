using UserAuthenticationApplication.Contracts;
using UserAuthenticationDomain.Entities;
using UserAuthenticationInfrastructure.DBContext;

namespace UserAuthenticationInfrastructure.Repositories;

public class UserSessionRepository(UserDbContext dbContext) : IUserSessionRepository
{
    public async Task<int> UpdateSession(Session session)
    {
        try
        {
            dbContext.Add(session);
            return await dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}