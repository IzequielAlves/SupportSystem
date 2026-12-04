using SupportSystem.Application.DTOs.Identity;
using SupportSystem.Application.Interfaces.Persistence;
using SupportSystem.Application.Interfaces.Persistence.Identity;
using SupportSystem.Domain.Exceptions;
using SupportSystem.Inftastructure.Security;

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

        public async Task<LoginReturnDTO> Login(LoginRequestDTO loginRequest)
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

                return new LoginReturnDTO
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
    }
}
