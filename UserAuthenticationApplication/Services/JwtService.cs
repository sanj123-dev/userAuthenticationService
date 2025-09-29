using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using UserAuthenticationApplication.Contracts;
using UserAuthenticationApplication.Dtos;
using UserAuthenticationDomain.Entities;

namespace UserAuthenticationApplication.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToke(string userId, string userName, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.UniqueName, userName),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(
            _config["Jwt:Issuer"],
            _config["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:ExpiresInMinutes"])
            ));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public Session GenerateRefreshToken(int userId, string deviceInfo)
    {
        var randomNumberBytes = RandomNumberGenerator.GetBytes(64);
        var token = Convert.ToBase64String(randomNumberBytes);
        return new Session
        {
            UserId = userId,
            Token = token,
            CreatedDate = DateTime.UtcNow,
            ExpirationDate = DateTime.UtcNow.AddDays(7),
            IsActive = true,
            DeviceInfo = deviceInfo
        };
    }
}