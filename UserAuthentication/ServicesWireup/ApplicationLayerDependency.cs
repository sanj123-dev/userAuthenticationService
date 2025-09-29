using UserAuthenticationApplication.Contracts;
using UserAuthenticationApplication.Mapper;
using UserAuthenticationApplication.Services;

namespace UserAuthenticationAPI.ServicesWireup;

public static class ApplicationLayerDependency
{
    public static IServiceCollection RegisterApplicationDependency(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MapperProfile));
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
