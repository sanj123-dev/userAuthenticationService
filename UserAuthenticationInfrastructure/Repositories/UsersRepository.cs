using Microsoft.EntityFrameworkCore;
using UserAuthenticationApplication.Contracts;
using UserAuthenticationDomain.Entities;
using UserAuthenticationInfrastructure.DBContext;

namespace UserAuthenticationInfrastructure.Repositories;

public class UsersRepository(UserDbContext context) : IUsersRepository
{
   
    public async Task<int> UpdateBy(User request)
    {
        try
        {
            context.user.Add(request);
            return await context.SaveChangesAsync();
            
        }
        catch
        {
            throw new Exception("Failed to stored data into database");
        }

    }

    public async Task<User?> FetchBy(string UserEmail)
    {
        try
        {
            return await context.user.Where(item => item.Email == UserEmail).FirstOrDefaultAsync();
        }
        catch
        {
            throw;
        }
    }
}
