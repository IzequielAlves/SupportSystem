namespace SupportSystem.API.Application.Services.Auth
{
    public class CookieFactory : ICookieFactory
    {
        private readonly IWebHostEnvironment _environment;
        public CookieFactory(IWebHostEnvironment environment) => _environment = environment;
        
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

        private CookieOptions PublicCookie()
        {
            return new CookieOptions
            {
                HttpOnly = false,
                Secure = !_environment.IsDevelopment(),
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromHours(8),
                Path = "/",
            };
        }

        private CookieOptions PrivateCookie() 
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment(),
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromHours(8),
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
