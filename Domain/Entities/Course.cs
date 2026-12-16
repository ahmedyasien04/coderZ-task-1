namespace UniversityManagmentSystem.Domain.Entities;
    public class Course
    {
        public string CourseCode{get;private set;}=string.Empty;
        public string CourseName{get;private set;}=string.Empty;
        public int CreditHours{get;private set;}

        public Course( string code, string name, int credit)
    {
        if(string.IsNullOrWhiteSpace(code))throw new ArgumentException("Code is missing");
        if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Name is missing");
        if(credit<=0)throw new ArgumentException("credit must be greater than 0");
     }
    }
