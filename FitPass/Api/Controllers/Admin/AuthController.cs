using FitPass.Application.DTOs.Admin.User;
using FitPass.Application.UseCases.Admin;
using Microsoft.AspNetCore.Mvc;

namespace FitPass.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly LoginUseCase _loginUseCase;
        private readonly RegisterUserUseCase _registerUserUseCase;

        public AuthController(LoginUseCase loginUseCase, RegisterUserUseCase registerUserUseCase)
        {
            _loginUseCase = loginUseCase ?? throw new ArgumentNullException(nameof(loginUseCase));
            _registerUserUseCase = registerUserUseCase ?? throw new ArgumentNullException(nameof(registerUserUseCase));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var token = await _loginUseCase.ExecuteAsync(
                request.Email,
                request.Password
            );

            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            await _registerUserUseCase.ExecuteAsync(request);
            return Created(string.Empty, null);
        }
    }

    public record LoginRequest(string Email, string Password);
}
