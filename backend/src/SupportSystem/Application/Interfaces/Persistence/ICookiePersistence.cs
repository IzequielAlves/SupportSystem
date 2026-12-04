using SupportSystem.Inftastructure.Persistence;

namespace SupportSystem.Application.Interfaces.Persistence
{
    public interface ICookiePersistence
    {
        Task AddCookieAsync(CookiePrivacyOption privacyOption, string Id, string Value, HttpContext context);
        Task RemoveCookieAsync(string key, HttpContext context);
        Task<string> GetCookieAsync(string key, HttpContext context);
    }
}
