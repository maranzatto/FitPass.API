namespace FitPass.Application.DTOs.Users
{
    public class ChangeMyPasswordRequest
    {
        public string CurrentPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
}
