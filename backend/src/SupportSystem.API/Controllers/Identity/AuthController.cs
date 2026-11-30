using SupportSystem.API.Inftastructure.Persistence.Dapper.Identity;
using SupportSystem.API.Application.DTOs.Identity;
using SupportSystem.API.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using SupportSystem.API.Application.Services.Auth;
using Microsoft.AspNetCore.Http.HttpResults;

namespace SupportSystem.API.Controllers.Identity
{
    [Route("api/v1")]
    public class AuthController : Controller
    {
        private readonly IAuthenticationRepository _authRepo;
        private readonly ICookieFactory _cookie;
        public AuthController(IAuthenticationRepository authRepo, ICookieFactory cookieFactory)
        {
            _authRepo = authRepo;
            _cookie = cookieFactory;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequest)
        {
            try
            {
                var userData = await _authRepo.Auth(loginRequest);

                // Cookies
                await _cookie.AddCookieAsync(CookiePrivacyOption.PrivateCookie, "token", userData.Token, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PrivateCookie, "refresh_token", userData.RefreshToken, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PublicCookie, "username", userData.DisplayName, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PublicCookie, "pfp_color", userData.UserPfpColor, HttpContext);

                return Ok(new { message = "Login realizado com sucesso." });
            }
            catch (NotFoundException)
            {
                return Unauthorized();
            }
            catch (IncorrectPasswordException)
            {
                return Unauthorized();
            }
            catch
            {
                return StatusCode(500, new { message = "Internal server error." });
            }
        }

        [HttpPost]
        [Route("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshSessionDTO refreshRequest)
        {
            try
            {
                return Ok();
            }
            catch
            {
                return StatusCode(500, new { message = "Internal server error." });
            }
        }

        [HttpPost]
        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _cookie.RemoveCookieAsync("token", HttpContext);
                await _cookie.RemoveCookieAsync("refresh_token", HttpContext);
                await _cookie.RemoveCookieAsync("username", HttpContext);
                await _cookie.RemoveCookieAsync("pfp_url", HttpContext);

                return Ok(new { message = "Logout realizado com sucesso." });
            }
            catch 
            {
                return StatusCode(500, new { message = "Internal server error." });
            }
        }
    }
}
