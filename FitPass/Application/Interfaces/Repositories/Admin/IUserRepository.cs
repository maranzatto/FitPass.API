using FitPass.Domain.Entities;

namespace FitPass.Application.Interfaces.Repositories.Admin
{
    public interface IUserRepository
    {
        Task<User> GetByEmailAsync(string email);
        Task<bool> ExistsByEmailAsync(string email);
        Task AddAsync(User user);
    }
}