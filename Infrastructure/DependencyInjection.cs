using UniversityManagmentSystem.Application.IRepositories;
namespace UniversityManagmentSystem.Infrastructure;
    public static class DependencyInjection
    {
      public static IServiceCollection AddInfrastructure(this IServiceCollection services,
                                         IConfiguration configuration)
    {
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ICourseRepository,CourseRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();

        return services;
    }
    }