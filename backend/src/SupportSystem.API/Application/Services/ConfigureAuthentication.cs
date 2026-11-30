using Microsoft.AspNetCore.Authentication.JwtBearer;
using SupportSystem.API.Domain.Entities.Exceptions;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace SupportSystem.API.Application.Services
{
    public static class ConfigureAuthentication
    {
        public static void Configure(IServiceCollection serivces)
        {
            var key = Encoding.ASCII.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET")
                ?? throw new NotFoundException("JWT Secret key"));

            serivces.AddAuthentication( x => {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });
        }
    }
}
