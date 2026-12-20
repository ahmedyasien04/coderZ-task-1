using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Domain.Entities;
using UniversityManagmentSystem.Infrastructure;
namespace UniversityManagmentSystem.Application.Services.Service;
    public class StudentService:IStudentService
    {
        private readonly StudentRepository repo;
        public StudentService(StudentRepository studentRepository)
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
    public async Task<bool> UpdateStudent(StudentRequestDTO studentdto, CancellationToken cancellationToken)
    {
        int id=studentdto.Id;
        var student=await repo.GetStudent(id,cancellationToken);
        if(student is null) return false;
        student.UpdateStudent(studentdto.name,studentdto.email,studentdto.birthdate,
            studentdto.cretaedAt,studentdto.deptId);
            var updated=await repo.UpdateStudent(student,cancellationToken);
            if(!updated) return false;
            else return true;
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