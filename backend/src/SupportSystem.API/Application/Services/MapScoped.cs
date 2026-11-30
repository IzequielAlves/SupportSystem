using SupportSystem.API.Inftastructure.Persistence.Dapper;
using SupportSystem.API.Inftastructure.Security;

namespace SupportSystem.API.Application.Services
{
    public static class MapScoped
    {
        public static void Map(IServiceCollection services)
        {
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();

            // Password hash (BCrypt)
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        }
    }
}
