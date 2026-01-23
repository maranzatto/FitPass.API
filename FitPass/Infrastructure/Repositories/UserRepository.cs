
using FitPass.Application.Interfaces.Repositories.Admin;
using FitPass.Application.Interfaces.Repositories.Users;
using FitPass.Domain.Entities;
using FitPass.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitPass.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository, IUserProfileRepository
    {
        private readonly FitDbContext _context;

        public UserRepository(FitDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email inválido.");

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);

            if (user is null)
                throw new InvalidOperationException("Usuário não encontrado.");

            return user;
        }
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Users
                .AnyAsync(x => x.Email == email);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        public async Task<User> GetProfileByIdAsync(Guid userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == userId)
                ?? throw new InvalidOperationException("Usuário não encontrado.");
        }
        public async Task UpdatePasswordAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
