namespace UniversityManagmentSystem.Application;

    public record DepartmentRequestDTO(string name, string description);
    public record StudentRequestDTO(int Id,string name,string email, DateOnly birthdate,
                                   DateTime cretaedAt, int deptId);
    public record CourseRequestDTO(string name, int creditHours);
    public record StudentCourseRequestDTO(int studentId, string courseCode,
                                         string studentName,string courseName);
    public record DepartmentResponseDTO(int id,string name, string description);
   public record StudentResponseDTO(int Id,string name,string email, DateOnly birthdate,
                                   DateTime cretaedAt, int deptId);
   public record CourseResponseDTO(string code, string name, int creditHours);
   public record StudentCourseResponseDTO(int Id,string name,string email, DateOnly birthdate,
                                         DateTime cretaedAt, int deptId); 

    public record CreateStudentRequestDTO(string name,string email,DateOnly birthdate,int deptId); 
    public record UpdateStudentRequestDTO(string name, string email, DateOnly birthdate,
                                         DateTime createdAt, int deptId);  
    public record DepartmentsAndStudentCountDTO(int id,string name,string description, int count);
