using FitPass.Domain.Enums;

namespace FitPass.Application.DTOs
{
    public record RegisterUserRequest(
        string Email,
        string Password,
        Roles Role
    );
}
