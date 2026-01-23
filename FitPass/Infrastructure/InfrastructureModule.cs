using FitPass.Application.Interfaces.Repositories;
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

            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();

            return services;
        }
    }
}
