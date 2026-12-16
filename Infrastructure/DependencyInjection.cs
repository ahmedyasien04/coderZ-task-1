using UniversityManagmentSystem.Application.IRepositories;
namespace UniversityManagmentSystem.Infrastructure;
    public static class DependencyInjection
    {
      public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<StudentRepository>();

        return services;
    }
    }