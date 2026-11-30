using SupportSystem.API.Application.Services.Auth;
using SupportSystem.API.Inftastructure.Persistence.Dapper;
using SupportSystem.API.Inftastructure.Persistence.Dapper.Identity;
using SupportSystem.API.Inftastructure.Security;

namespace SupportSystem.API.Application.Services
{
    public static class MapScoped
    {
        public static void Map(IServiceCollection services)
        {
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
            services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();

            // Password hash (BCrypt)
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
            services.AddScoped<ICookieFactory, CookieFactory>();
        }
    }
}
