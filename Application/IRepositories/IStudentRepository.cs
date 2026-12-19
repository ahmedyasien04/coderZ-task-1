using UniversityManagmentSystem.Domain.Entities;
namespace UniversityManagmentSystem.Application.IRepositories;

    public interface IStudentRepository
    {
        Task<Student?> CreateStudent(Student student, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Student>> GetAll(CancellationToken cancellationToken);
        Task<Student?> GetStudent(int Id, CancellationToken cancellationToken);
        Task<bool> UpdateStudent(Student student, CancellationToken cancellationToken);
        Task<bool> DeleteStudent(int id, CancellationToken cancellationToken); 
    }