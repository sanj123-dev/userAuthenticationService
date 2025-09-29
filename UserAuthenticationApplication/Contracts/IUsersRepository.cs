using UserAuthenticationDomain.Entities;

namespace UserAuthenticationApplication.Contracts
{
    public interface IUsersRepository
    {
        public Task<int> UpdateBy(User request);
        public Task<User?> FetchBy(string userEmail);
    }
}
