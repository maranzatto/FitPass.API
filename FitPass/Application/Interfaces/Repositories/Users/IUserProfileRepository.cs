using FitPass.Domain.Entities;

namespace FitPass.Application.Interfaces.Repositories.Users
{
    public interface IUserProfileRepository
    {
        Task<User> GetProfileByIdAsync(Guid userId);
        Task UpdatePasswordAsync(User user);
    }
}
