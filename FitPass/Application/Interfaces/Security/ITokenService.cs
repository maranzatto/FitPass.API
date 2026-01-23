using FitPass.Domain.Enums;

namespace FitPass.Application.Interfaces.Security
{
    public interface ITokenService
    {
        string GenerateToken(Guid userId, string email, Roles role);
    }
}

