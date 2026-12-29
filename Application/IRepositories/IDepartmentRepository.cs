using UniversityManagmentSystem.Domain.Entities;

namespace UniversityManagmentSystem.Application.IRepositories;
    public interface IDepartmentRepository
    {
        Task<Department?> CreateNewDepartment(Department department, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Department>> GetAll(CancellationToken cancellationToken);
        Task<bool> UpdateDepartment(Department department, CancellationToken cancellationToken);
        Task<bool> Delete(int deptId,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Student>> GetAllStudents(int deptId, CancellationToken cancellationToken);
        Task<Department?> GetDepartmentById(int Id,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<DepartmentsAndStudentCountDTO>>GetDepartmentsAndStudentCount(CancellationToken cancellationToken);
    }