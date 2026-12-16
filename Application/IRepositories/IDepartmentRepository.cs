using UniversityManagmentSystem.Domain.Entities;

namespace UniversityManagmentSystem.Application.IRepositories;
    public interface IDepartmentRepository
    {
        Task<Department?> CreateDepartment(Department department, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Department>> GetAll(CancellationToken cancellationToken);
        Task<bool> UpdateDepartment(Department department, CancellationToken cancellationToken);
        void Delete(int deptId,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Student>> GetAllStudents(int deptId, CancellationToken cancellationToken);
    }