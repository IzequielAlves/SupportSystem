using Microsoft.AspNetCore.Mvc;
using SupportSystem.Application.DTOs.Identity;
using SupportSystem.Application.Interfaces.Persistence;
using SupportSystem.Application.Interfaces.Services.Auth;
using SupportSystem.Domain.Exceptions;
using SupportSystem.Inftastructure.Persistence;
using System.Diagnostics;

namespace SupportSystem.Controllers.Identity
{
    [Route("api/v1")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IAuthenticationService _auth;
        private readonly ICookiePersistence _cookie;
        public AuthController(IAuthenticationService auth, ICookiePersistence cookieFactory)
        {
            _auth = auth;
            _cookie = cookieFactory;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.Password)
                    || string.IsNullOrEmpty(loginRequest.Username))
                return BadRequest(new { message = "username or password can't be null"});

            try
            {
                var loginData = await _auth.Login(loginRequest);

                // appending cookies
                await _cookie.AddCookieAsync(CookiePrivacyOption.PrivateCookie, "jwt_token", loginData.Token, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PrivateCookie, "refresh_token", loginData.RefreshToken, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PublicCookie, "username", loginData.DisplayName, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PublicCookie, "pfp_color", loginData.UserPfpColor, HttpContext);

                return Ok(new { message = "Login completed successfully." });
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
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost]
        [Route("refresh")]
        public async Task<IActionResult> Refresh()
        {
            try
            {
                var jwtToken = await _cookie.GetCookieAsync("jwt_token", HttpContext);
                var refreshToken = await _cookie.GetCookieAsync("refresh_token", HttpContext);

                var loginData = await _auth.RefreshSession(jwtToken, refreshToken);

                // appending cookies
                await _cookie.AddCookieAsync(CookiePrivacyOption.PrivateCookie, "jwt_token", loginData.Token, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PrivateCookie, "refresh_token", loginData.RefreshToken, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PublicCookie, "username", loginData.DisplayName, HttpContext);
                await _cookie.AddCookieAsync(CookiePrivacyOption.PublicCookie, "pfp_color", loginData.UserPfpColor, HttpContext);

                return Ok(new { message = "Refresh completed successfully." });
            }
            catch
            {
                return Unauthorized();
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

                return Ok(new { message = "Logout successful." });
            }
            catch 
            {
                return StatusCode(500, new { message = "Internal server error." });
            }
        }
    }
}
