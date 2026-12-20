namespace UniversityManagmentSystem.Application.Services.Interfaces;
    public interface IStudentService
    {
        Task<StudentResponseDTO?> CreateNewStudent(CreateStudentRequestDTO studentdto,CancellationToken cancellationToken);
        Task<IReadOnlyCollection<StudentResponseDTO>> GetAllStudents(CancellationToken cancellationToken);
        Task<StudentResponseDTO?> GetStudentById(int id, CancellationToken cancellationToken);
        Task<bool> UpdateStudent(int id,UpdateStudentRequestDTO studentdto, CancellationToken cancellationToken);
        Task<bool> DeleteStudent(int id, CancellationToken cancellationToken); 
    }
