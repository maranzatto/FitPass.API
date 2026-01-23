using FitPass.Application.DTOs.Users;
using FitPass.Application.Interfaces.Repositories.Users;

namespace FitPass.Application.UseCases.Users
{
    public class GetMyProfileUseCase
    {
        private readonly IUserProfileRepository _userRepository;

        public GetMyProfileUseCase(IUserProfileRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<MyProfileDto> Execute(Guid userId)
        {
            var user = await _userRepository.GetProfileByIdAsync(userId);

            if (user is null)
                throw new Exception("Usuário não encontrado");

            return new MyProfileDto(
                user.Id,
                user.Email,
                user.CreatedAt
            );
        }
    }
}
