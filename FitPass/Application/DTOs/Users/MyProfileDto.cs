namespace FitPass.Application.DTOs.Users
{
    public record MyProfileDto(
        Guid Id,
        string Email,
        DateTime CreatedAt
    );
}
