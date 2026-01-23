using FitPass.Domain.Enums;

namespace FitPass.Application.DTOs.Admin.User
{
    public record RegisterUserRequest(
        string Email,
        string Password,
        Roles Role
    );
}
