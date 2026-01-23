using FitPass.Application.DTOs.Admin.User;
using FitPass.Application.Interfaces.Repositories.Admin;
using FitPass.Application.Interfaces.Security;
using FitPass.Domain.Entities;

namespace FitPass.Application.UseCases.Admin
{
    public class RegisterUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        }

        public async Task ExecuteAsync(RegisterUserRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email é obrigatório.");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Senha é obrigatória.");

            var exists = await _userRepository.ExistsByEmailAsync(request.Email);

            if (exists)
                throw new InvalidOperationException("Email já cadastrado.");

            var passwordHash = _passwordHasher.Hash(request.Password);

            var user = new User(
                Guid.NewGuid(),
                request.Email,
                passwordHash,
                request.Role
            );

            await _userRepository.AddAsync(user);
        }
    }
}
