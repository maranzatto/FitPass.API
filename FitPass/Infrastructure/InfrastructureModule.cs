using FitPass.Application.Interfaces.Repositories.Admin;
using FitPass.Application.Interfaces.Repositories.Users;
using FitPass.Application.Interfaces.Security;
using FitPass.Infrastructure.Data;
using FitPass.Infrastructure.Repositories;
using FitPass.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace FitPass.Infrastructure
{
    public static class InfrastructureModule
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found");

            services.AddDbContext<FitDbContext>(options =>
                options.UseNpgsql(connectionString)
                       .UseSnakeCaseNamingConvention()
            );

            // Admin
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            // Users
            services.AddScoped<IUserProfileRepository, UserRepository>();

            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();

            return services;
        }
    }
}
