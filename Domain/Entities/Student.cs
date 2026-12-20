using System.ComponentModel.DataAnnotations;

namespace UniversityManagmentSystem.Domain.Entities;
    public class Student
    {
        [Key]
        public int StudentId{get;private set;}
        public string StudentName{get;private set;}=string.Empty;
        public string StudentEmail{get;private set;}=string.Empty;
        public DateOnly StudentDateOfBirth{get;private set;}
        public DateTime StudentCreatedAt{get;private set;}
        public Department? department{get;}
        public int DepartmentId{get;private set;}

        public Student(){}

        public static Student Create(int id,string name, string email, DateOnly birthdate,
                      DateTime createdAt, int deptId)
    {
        if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is missing");
        if(createdAt>DateTime.UtcNow) throw new ArgumentException("Enrollment date and time cannot be newer than current date and time");
         
         return new Student{
            StudentId=id,
            StudentName=name,
            StudentEmail=email,
            StudentDateOfBirth=birthdate,
            StudentCreatedAt=createdAt,
            DepartmentId=deptId,
         };
    }
     public static Student CreateStudent(string name, string email, DateOnly birthdate,
                      DateTime createdAt, int deptId)
    {
        if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is missing");
        if(createdAt>DateTime.UtcNow) throw new ArgumentException("Enrollment date and time cannot be newer than current date and time");
         
         return new Student{
            StudentName=name,
            StudentEmail=email,
            StudentDateOfBirth=birthdate,
            StudentCreatedAt=createdAt,
            DepartmentId=deptId,
         };
    }
        public void UpdateStudent(string name, string email, DateOnly birthdate,
                      DateTime createdAt, int deptId)
    {
        if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is missing");
        if(createdAt>DateTime.UtcNow) throw new ArgumentException("Enrollment date and time cannot be newer than current date and time");
        StudentName=name;
        StudentEmail=email;
        StudentDateOfBirth=birthdate;
        StudentCreatedAt=createdAt;
        DepartmentId=deptId;
        
    }
    }
