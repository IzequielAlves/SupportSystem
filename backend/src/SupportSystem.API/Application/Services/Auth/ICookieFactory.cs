namespace SupportSystem.API.Application.Services.Auth
{
    public interface ICookieFactory
    {
        Task AddCookieAsync(CookiePrivacyOption privacyOption, string Id, string Value, HttpContext context);
        Task RemoveCookieAsync(string key, HttpContext context);
    }
}
