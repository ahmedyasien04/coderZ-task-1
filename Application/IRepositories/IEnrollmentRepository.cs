using UniversityManagmentSystem.Domain.Entities;

namespace UniversityManagmentSystem.Application.IRepositories;
    public interface IEnrollmentRepository
    {
        Task<StudentCourse?> Enroll(int stdId,string courseCode,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Course>> GetStudentCourses(int stdId, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Student>> GetCourseStudents(string courseCode, CancellationToken cancellationToken);
    }