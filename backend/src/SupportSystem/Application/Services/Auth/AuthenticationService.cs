using Microsoft.IdentityModel.Tokens;
using SupportSystem.Application.DTOs.Identity;
using SupportSystem.Application.Interfaces.Persistence;
using SupportSystem.Application.Interfaces.Persistence.Identity;
using SupportSystem.Domain.Exceptions;
using SupportSystem.Inftastructure.Security;
using System.Security.Claims;

namespace SupportSystem.Application.Services.Auth
{
    public class AuthenticationService : Interfaces.Services.Auth.IAuthenticationService
    {
        private readonly IUsersRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        public AuthenticationService(IUsersRepository repository, IUnitOfWork unitOfWork, 
            IPasswordHasher passwordHasher, IRefreshTokenRepository refreshTokenRepository) 
        { 
            _userRepository = repository; 
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<SessionReturnDTO> Login(LoginRequestDTO loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.Password)
                    || string.IsNullOrEmpty(loginRequest.Username))
                throw new ArgumentException("username and password can't be null");

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // user and password verification
                var user = await _userRepository.GetUserByUsernameAsync(loginRequest.Username);
                var isPasswordCorrect = _passwordHasher.Verify(loginRequest.Password, user.Password);
                if (!isPasswordCorrect)
                    throw new IncorrectPasswordException();

                // JWT token creation
                var token = TokenService.GenerateToken(user);

                // refresh token creation and persistence
                var refreshToken = TokenService.GenerateRefreshToken();

                await _refreshTokenRepository.RemoveRefreshTokenAsync(user.Id);
                await _refreshTokenRepository.InsertRefreshTokenAsync(user.Id, refreshToken);

                await _unitOfWork.CommitTransactionAsync();

                return new SessionReturnDTO
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    UserPfpColor = user.PfpColor,
                    DisplayName = user.DisplayName,
                };
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<SessionReturnDTO> RefreshSession(string jwtToken, string refreshToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // principal extraction
                var principal = TokenService.GetPrincipalFromToken(jwtToken);
                var userIdString = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new SecurityTokenException("Invalid access token");

                var userId = Guid.Parse(userIdString);

                // refresh token validation
                var validRefreshToken = await _refreshTokenRepository.GetRefreshTokenAsync(userId);
                if (validRefreshToken != refreshToken)
                    throw new SecurityTokenException("invalid refresh token");

                var user = await _userRepository.GetUserByIdAsync(userId);

                // new tokens
                var newToken = TokenService.GenerateToken(user);
                var newRefreshToken = TokenService.GenerateRefreshToken();

                // token rotation
                await _refreshTokenRepository.RotateRefreshTokenAsync(user.Id, newRefreshToken);

                await _unitOfWork.CommitTransactionAsync();

                return new SessionReturnDTO
                {
                    Token = newToken,
                    RefreshToken = newRefreshToken,
                    UserPfpColor = user.PfpColor,
                    DisplayName = user.DisplayName,
                };
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
