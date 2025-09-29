using UserAuthenticationApplication.Dtos;
using UserAuthenticationApplication.Wrapper;

namespace UserAuthenticationApplication.Contracts;

public interface IUserService
{
    public  Task<ServiceResponseWrapper<string>> Create(UserDto userRequest);
    public Task<ServiceResponseWrapper<string>> Login(string username, string password, string ipAddress);
}