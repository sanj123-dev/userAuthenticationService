using AutoMapper;
using UserAuthenticationApplication.Contracts;
using UserAuthenticationApplication.Dtos;
using UserAuthenticationApplication.Wrapper;
using UserAuthenticationDomain.Entities;

namespace UserAuthenticationApplication.Services;

public class UserService(IUsersRepository userRepo, IPasswordService passwordService, IJwtService jwtService, IMapper mapper, IUserSessionRepository sessionRepo) : IUserService
{
    public async Task<ServiceResponseWrapper<string>> Create(UserDto userRequest)
    {
        var response = ServiceResponseWrapper<string>.GetInstance();
        try
        {
            var userData = await userRepo.FetchBy(userRequest.Email);
            if (userData != null)
            {
                response.SetMessage($"UserName: {userRequest.Email} already exist!");
                response.SetMessageType(MessageType.Warning);
                return response;
            }
            userRequest.HashedPassword = passwordService.HashedPassword(userRequest.HashedPassword);
            var res = await userRepo.UpdateBy(mapper.Map<User>(userRequest));
            if (res > 0)
            {
                response.SetMessage("User updated successfully!");
                response.SetMessageType(MessageType.Success);
            }
            else
                throw new Exception("Failed to update user!");
            return response;
        }
        catch(Exception msg)
        {
            response.SetMessage(msg.Message);
            response.SetMessageType(MessageType.Error);
            return response;
        }
    }

    public async Task<ServiceResponseWrapper<string>> Login(string username, string password, string ipAddress)
    {
        var response = ServiceResponseWrapper<string>.GetInstance();
        try
        {
            var userData = await userRepo.FetchBy(username);
            if (userData == null)
            {
                response.SetMessage("Credential is incorrect!");
                response.SetMessageType(MessageType.Error);
                return response;
            }
            // now check the password
            bool isVerify = passwordService.VerifyPassword(password, userData.HashedPassword);
            if (isVerify)
            {
                var jwt = jwtService.GenerateToke(userData.Id.ToString(), userData.Email, "admin");
                var sessionData = jwtService.GenerateRefreshToken(userData.Id, ipAddress);
                await sessionRepo.UpdateSession(sessionData);
                response.SetData($"jwt: {jwt} || refreshToken: {sessionData.Token}");
                response.SetMessage($"User: {userData.Email} has been logged in!");
                response.SetMessageType(MessageType.Success);
            }
            else
            {
                response.SetMessage("Invalid credentials!");
                response.SetMessageType(MessageType.Error);
            }
            return response;
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}