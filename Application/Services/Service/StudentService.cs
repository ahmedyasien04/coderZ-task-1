using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Domain.Entities;
using UniversityManagmentSystem.Application.IRepositories;
namespace UniversityManagmentSystem.Application.Services.Service;
    public class StudentService:IStudentService
    {
        private readonly IStudentRepository repo;
        public StudentService(IStudentRepository studentRepository)
    {
        repo=studentRepository;
    }
    public async Task<StudentResponseDTO?> CreateNewStudent(CreateStudentRequestDTO studentdto,CancellationToken cancellationToken)
    {
        var student=Student.CreateStudent(studentdto.name,studentdto.email,
                                  studentdto.birthdate,studentdto.createdAt,studentdto.deptId);
        var created=await repo.CreateStudent(student,cancellationToken);
       if(created is null)return null;
        return MapToResponseDTO(created);                          
    }   
    public async Task<IReadOnlyCollection<StudentResponseDTO>> GetAllStudents(CancellationToken cancellationToken)
    {
       
       var students=await repo.GetAll(cancellationToken);
      return students.Select(MapToResponseDTO).ToList();
    }
    public async Task<StudentResponseDTO?> GetStudentById(int id, CancellationToken cancellationToken)
    {
        var student=await repo.GetStudent(id,cancellationToken);
        return student is null ? null :MapToResponseDTO(student);
    }
    public async Task<bool> UpdateStudent(int id,UpdateStudentRequestDTO studentdto, CancellationToken cancellationToken)
    {
        var student=await repo.GetStudent(id,cancellationToken);
        if(student is null) return false;
        
        student.UpdateStudent(studentdto.name,studentdto.email,studentdto.birthdate,
            studentdto.createdAt,studentdto.deptId);
            return await repo.UpdateStudent(student,cancellationToken);
           
    }
   public async Task<bool> DeleteStudent(int id, CancellationToken cancellationToken)
    {
        var student =repo.GetStudent(id,cancellationToken);
        if(student is not null){
       await repo.DeleteStudent(id,cancellationToken);
        return true;}
        else return false;
    }
    private static StudentResponseDTO MapToResponseDTO(Student student)=>new (student.StudentId,student.StudentName
    ,student.StudentEmail,student.StudentDateOfBirth,student.StudentCreatedAt,student.DepartmentId);
    }