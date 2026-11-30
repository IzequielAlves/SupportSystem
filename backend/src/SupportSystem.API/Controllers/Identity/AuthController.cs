using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SupportSystem.API.Domain.Entities.Exceptions;
using SupportSystem.API.Inftastructure.Persistence.Dapper.Identity;

namespace SupportSystem.API.Controllers.Identity
{
    [Route("api/v1")]
    public class AuthController : Controller
    {
        private readonly IAuthenticationRepository _authRepo;
        public AuthController(IAuthenticationRepository authRepo) => _authRepo = authRepo;

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login()
        {
            try
            {
                return Ok();
            }
            catch (NotFoundException)
            {
                return Unauthorized();
            }
            catch (IncorrectPasswordException)
            {
                return Unauthorized();
            }
            catch (Exception ex) 
            {
                return StatusCode(500, new { message = "Erro interno." });
            }
        }
    }
}
