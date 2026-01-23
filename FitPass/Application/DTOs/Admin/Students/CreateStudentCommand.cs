using FitPass.Domain.Enums;

namespace FitPass.Application.DTOs.Admin.Students
{
    public record CreateStudentCommand(
        string Name,
        string Email,
        string Document,
        string PhoneNumber,
        DateTime BirthDate,
        Gender Gender
    );
}
