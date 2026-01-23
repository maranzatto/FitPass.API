using FitPass.Application.DTOs.Users;
using FitPass.Application.UseCases.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitPass.Api.Controllers.User
{
    [ApiController]
    [Route("api/v1/me")]
    [Authorize(Roles = "User")]
    public class StudentProfileController : ControllerBase
    {
        private readonly GetMyProfileUseCase _getMyProfileUseCase;
        private readonly ChangeMyPasswordUseCase _changeMyPasswordUseCase;

        public StudentProfileController(GetMyProfileUseCase getMyProfileUseCase, ChangeMyPasswordUseCase changeMyPasswordUseCase)
        {
            _getMyProfileUseCase = getMyProfileUseCase ?? throw new ArgumentNullException(nameof(getMyProfileUseCase));
            _changeMyPasswordUseCase = changeMyPasswordUseCase ?? throw new ArgumentNullException(nameof(changeMyPasswordUseCase));
        }

        [HttpGet]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var profile = await _getMyProfileUseCase.Execute(userId);

            return Ok(profile);
        }
        [HttpPatch("password")]
        public async Task<IActionResult> ChangePassword(
    [FromBody] ChangeMyPasswordRequest request)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            await _changeMyPasswordUseCase.ExecuteAsync(userId, request);

            return NoContent();
        }

    }

}
