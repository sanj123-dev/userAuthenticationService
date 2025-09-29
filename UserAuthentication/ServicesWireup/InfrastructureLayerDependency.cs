using UserAuthenticationApplication.Contracts;
using UserAuthenticationInfrastructure.Repositories;

namespace UserAuthenticationAPI.ServicesWireup
{
    public static class InfrastructureLayerDependency
    {
        public static IServiceCollection RegisterInfraDependency(this IServiceCollection services)
        {
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IUserSessionRepository, UserSessionRepository>();
            return services;
        }
    }
}
