
using FitPass.Application.Interfaces.Repositories.Admin;
using FitPass.Application.Interfaces.Repositories.Users;
using FitPass.Application.Interfaces.Security;

namespace FitPass.Application.UseCases.Admin
{
    public class LoginUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public LoginUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
        }

        public async Task<string> ExecuteAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            var token = _tokenService.GenerateToken(
                user.Id,
                user.Email,
                user.Role
            );


            if (!_passwordHasher.Verify(password, user.PasswordHash))
                throw new UnauthorizedAccessException("Credenciais inválidas.");

            if (!user.IsActive)
                throw new InvalidOperationException("Usuário inativo.");

            return _tokenService.GenerateToken(user.Id, user.Email, user.Role);
        }
    }
}

