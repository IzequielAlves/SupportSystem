using SupportSystem.Application.Interfaces.Persistence;
using SupportSystem.Domain.Exceptions;

namespace SupportSystem.Inftastructure.Persistence
{
    public class CookiePersistence : ICookiePersistence
    {
        private static int _cookieMaxAgeHours = 8;
        
        public async Task AddCookieAsync(CookiePrivacyOption privacyOption, string key, string value, HttpContext context)
        {
            if (String.IsNullOrEmpty(key))
                throw new MissingFieldException(nameof(key));

            if (String.IsNullOrEmpty(value))
                throw new MissingFieldException(nameof(value));

            var cookieOptions = new CookieOptions();

            if (privacyOption == CookiePrivacyOption.PublicCookie)
                cookieOptions = PublicCookie();
            else
                cookieOptions = PrivateCookie();

            context.Response.Cookies.Append(key, value, cookieOptions);
        }

        public async Task RemoveCookieAsync(string key, HttpContext context) 
        {
            context.Response.Cookies.Delete(key);
        }

        public async Task<string> GetCookieAsync(string key, HttpContext context)
        {
            return context.Request.Cookies[key] 
                ?? throw new NotFoundException("requested cookie");
        }

        private CookieOptions PublicCookie()
        {
            return new CookieOptions
            {
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromHours(_cookieMaxAgeHours),
                Path = "/",
            };
        }

        private CookieOptions PrivateCookie() 
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromHours(_cookieMaxAgeHours),
                Path = "/",
            };
        }
    }
    public enum CookiePrivacyOption
    {
        PublicCookie,
        PrivateCookie
    }
}
