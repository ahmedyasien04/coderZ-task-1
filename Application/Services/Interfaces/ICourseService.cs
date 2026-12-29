using UniversityManagmentSystem.Domain.Entities;
namespace UniversityManagmentSystem.Application.Services.Interfaces;
    public interface ICourseService
    {
        Task<CourseResponseDTO?> CreateCourse(CourseRequestDTO coursedto, CancellationToken cancellationToken);
        Task<CourseResponseDTO?> GetCourseById(int courseCode,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<CourseResponseDTO>> GetAll(CancellationToken cancellationToken);
        Task<bool> UpdateCourse(int courseCode,CourseRequestDTO coursedto, CancellationToken cancellationToken);
        Task<bool> Delete(int courseCode, CancellationToken cancellationToken);
        
    }