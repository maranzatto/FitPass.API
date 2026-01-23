using FitPass.Application.UseCases;

namespace FitPass.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateStudentUseCase>();
        services.AddScoped<UpdateStudentUseCase>();
        services.AddScoped<GetByIdUseCase>();
        services.AddScoped<GetAllStudentsUseCase>();
        services.AddScoped<DesactivateStudentUseCase>();
        services.AddScoped<ReactiveStudentUseCase>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<RegisterUserUseCase>();
        return services;
    }
}
