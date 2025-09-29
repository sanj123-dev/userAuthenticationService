using Microsoft.EntityFrameworkCore;
using UserAuthenticationDomain.Entities;

namespace UserAuthenticationInfrastructure.DBContext;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<User> user { get; set; }
    public DbSet<Session> session { get; set; }
}
