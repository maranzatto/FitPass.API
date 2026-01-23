using FitPass.Application.UseCases.Admin;
using FitPass.Application.UseCases.Users;

namespace FitPass.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Admin Use Cases
        services.AddScoped<CreateStudentUseCase>();
        services.AddScoped<GetByIdUseCase>();
        services.AddScoped<GetAllStudentsUseCase>();
        services.AddScoped<DesactivateStudentUseCase>();
        services.AddScoped<ReactiveStudentUseCase>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<RegisterUserUseCase>();

        // User Use Cases
        services.AddScoped<GetMyProfileUseCase>();
        services.AddScoped<ChangeMyPasswordUseCase>();
        return services;
    }
}
