using FitPass.Application.DTOs.Users;
using FitPass.Application.Interfaces.Repositories.Users;
using FitPass.Application.Interfaces.Security;

namespace FitPass.Application.UseCases.Users
{
    public class ChangeMyPasswordUseCase
    {
        private readonly IUserProfileRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public ChangeMyPasswordUseCase(
            IUserProfileRepository userRepository,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task ExecuteAsync(Guid userId, ChangeMyPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                throw new ArgumentException("Senha atual é obrigatória.");

            if (string.IsNullOrWhiteSpace(request.NewPassword))
                throw new ArgumentException("Nova senha é obrigatória.");

            var user = await _userRepository.GetProfileByIdAsync(userId);

            var currentPasswordValid = _passwordHasher.Verify(
                request.CurrentPassword,
                user.PasswordHash
            );

            if (!currentPasswordValid)
                throw new InvalidOperationException("Senha atual inválida.");

            var sameAsCurrent = _passwordHasher.Verify(
                request.NewPassword,
                user.PasswordHash
            );

            if (sameAsCurrent)
                throw new InvalidOperationException("A nova senha não pode ser igual à atual.");

            var newHash = _passwordHasher.Hash(request.NewPassword);

            user.ChangePassword(newHash);

            await _userRepository.UpdatePasswordAsync(user);
        }
    }
}
