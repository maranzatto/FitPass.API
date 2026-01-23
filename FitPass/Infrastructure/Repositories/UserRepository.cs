using FitPass.Application.Interfaces.Repositories;
using FitPass.Domain.Entities;
using FitPass.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitPass.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly FitDbContext _context;

        public UserRepository(FitDbContext context)
        {
            _context = context;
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
    }
}
