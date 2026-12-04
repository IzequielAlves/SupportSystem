using Microsoft.AspNetCore.Authentication;
using SupportSystem.Application.Interfaces.Persistence;
using SupportSystem.Application.Interfaces.Persistence.Identity;
using SupportSystem.Application.Services.Auth;
using SupportSystem.Inftastructure.Persistence;
using SupportSystem.Inftastructure.Persistence.Dapper.Identity;
using SupportSystem.Inftastructure.Security;

namespace SupportSystem.Application.Services
{
    public static class MapScoped
    {
        public static void Map(IServiceCollection services)
        {
            AddPersistence(services);

            AddUseCases(services);

            // Password hash (BCrypt)
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        }

        private static void AddPersistence(IServiceCollection services)
        {
            // DB Connection and transactions
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
            
            services.AddScoped<UnitOfWork>();
            services.AddScoped<IUnitOfWork>(sp =>
                sp.GetRequiredService<UnitOfWork>());
            services.AddScoped<IDbSession>(sp =>
                sp.GetRequiredService<UnitOfWork>());

            // Client (cookies)
            services.AddScoped<ICookiePersistence, CookiePersistence>();
            
            // Repositorys
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
        }

        private static void AddUseCases(IServiceCollection services) 
        {
            services.AddScoped<Interfaces.Services.Auth.IAuthenticationService, Auth.AuthenticationService>();
        }
    }
}
