namespace UniversityManagmentSystem.Domain.Entities;
    public class StudentCourse
    {
        public Student? student{get;}
        public Course? course{get;}
        public int StudentId{get;private set;}
        public string CourseCode{get;private set;}=string.Empty;
        public string StudentName{get;private set;}=string.Empty;
         public string CourName{get;private set;}=string.Empty;

         public StudentCourse(int stdId,string code, string stdName, string courseName)
    {
        if(stdId<=0) throw new Exception("id must be greater than 0");
        if(string.IsNullOrWhiteSpace(code))throw new Exception("code is missing");
        if(string.IsNullOrWhiteSpace(stdName))throw new Exception("student name is missing");
        if(string.IsNullOrWhiteSpace(courseName))throw new Exception("course name is missing");
    }
        
    }