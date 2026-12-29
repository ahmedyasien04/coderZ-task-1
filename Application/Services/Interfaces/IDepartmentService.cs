using UniversityManagmentSystem.Domain.Entities;
namespace UniversityManagmentSystem.Application.Services.Interfaces;
    public interface IDepartmentService
    {
        Task<DepartmentResponseDTO?> CreateNewDepartment(DepartmentRequestDTO department, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<DepartmentResponseDTO>> GetAll(CancellationToken cancellationToken);
        Task<bool> UpdateDepartment(int id,DepartmentRequestDTO department, CancellationToken cancellationToken);
        Task<bool> Delete(int deptId,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<StudentResponseDTO>> GetAllStudents(int deptId, CancellationToken cancellationToken);
        Task<DepartmentResponseDTO?> GetDepartmentById(int Id, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<DepartmentsAndStudentCountDTO>>GetDepartmentsAndStudentCount(CancellationToken cancellationToken);

    }
