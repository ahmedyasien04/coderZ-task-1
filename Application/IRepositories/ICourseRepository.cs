using UniversityManagmentSystem.Domain.Entities;

namespace UniversityManagmentSystem.Application.IRepositories;
    public interface ICourseRepository
    {
        Task<Course?> CreateCourse(Course course, CancellationToken cancellationToken);
        Task<Course?> GetCourseById(int CourseCode,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Course>> GetAll(CancellationToken cancellationToken);
        Task<bool> UpdateCourse(Course course, CancellationToken cancellationToken);
        Task<bool> Delete(int courseCode, CancellationToken cancellationToken);
    }