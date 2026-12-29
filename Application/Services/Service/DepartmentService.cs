using UniversityManagmentSystem.Application.IRepositories;
using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Domain.Entities;
namespace UniversityManagmentSystem.Application.Services.Service;
    public class DepartmentService:IDepartmentService
{
    private readonly IDepartmentRepository repo;
    public DepartmentService(IDepartmentRepository deptRepo)
    {
        repo=deptRepo;
    }
    
    public async Task<DepartmentResponseDTO?> CreateNewDepartment(DepartmentRequestDTO deptdto, CancellationToken cancellationToken)
    {
        var department=Department.CreateDepartment(deptdto.name,deptdto.description);
        var created=await repo.CreateNewDepartment(department,cancellationToken);
        if(created is null) return null;
        return MapToDepartmentResponseDTO(created);

        
    }
    public async Task<IReadOnlyCollection<DepartmentResponseDTO>> GetAll(CancellationToken cancellationToken)
    {
        var departments=await repo.GetAll(cancellationToken);
        return departments.Select(MapToDepartmentResponseDTO).ToList();
    }
    public async Task<bool> UpdateDepartment(int id,DepartmentRequestDTO departmentdto, CancellationToken cancellationToken)
    {
        var department=await repo.GetDepartmentById(id,cancellationToken);
        if(department is null) return false;

        department.UpdateDepartment(departmentdto.name,departmentdto.description);
        return await repo.UpdateDepartment(department,cancellationToken);
    }
    public async Task<bool> Delete(int deptId,CancellationToken cancellationToken)
    {
        var department=await repo.GetDepartmentById(deptId,cancellationToken);
        if(department is null) return false;

        return await repo.Delete(deptId,cancellationToken);
    }
    public async Task<IReadOnlyCollection<StudentResponseDTO>> GetAllStudents(int deptId, CancellationToken cancellationToken)
    {
      var students=await repo.GetAllStudents(deptId,cancellationToken);
      return students.Select(MapToStudentResponseDTO).ToList();
    }
    public async Task<DepartmentResponseDTO?> GetDepartmentById(int id, CancellationToken cancellationToken)
    {
        var dept=await repo.GetDepartmentById(id,cancellationToken);
        return dept is null? null :MapToDepartmentResponseDTO(dept);
    }
    public async Task<IReadOnlyCollection<DepartmentsAndStudentCountDTO>>GetDepartmentsAndStudentCount(CancellationToken cancellationToken)
    {
        return await repo.GetDepartmentsAndStudentCount(cancellationToken);
    }
   private static DepartmentResponseDTO MapToDepartmentResponseDTO(Department department)=>new (department.DepartmentId,department.DepartmentName
    ,department.DepartmentDescription);
    private static StudentResponseDTO MapToStudentResponseDTO(Student student)=>new (student.StudentId,student.StudentName
    ,student.StudentEmail,student.StudentDateOfBirth,student.StudentCreatedAt,student.DepartmentId);
}
