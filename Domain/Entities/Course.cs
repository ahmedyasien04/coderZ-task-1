using System.ComponentModel.DataAnnotations;

namespace UniversityManagmentSystem.Domain.Entities;
    public class Course
    {
        [Key]
        public int CourseCode{get;private set;}
        public string CourseName{get;private set;}=string.Empty;
        public int CreditHours{get;private set;}
        public Course(){}
        public static Course Create (int code, string name, int credit)
    {
        if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Name is missing");
        if(credit<=0)throw new ArgumentException("credit must be greater than 0");
        return new Course
        {
            CourseCode=code,
            CourseName=name,
            CreditHours=credit,
        };
     }
        public static Course CreateCourse (string name, int credit)
    {
        if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Name is missing");
        if(credit<=0)throw new ArgumentException("credit must be greater than 0");
        return new Course
        {
            CourseName=name,
            CreditHours=credit,
        };
     }
        public static Course Update (string name, int credit)
    {
        if(string.IsNullOrWhiteSpace(name))throw new ArgumentException("Name is missing");
        if(credit<=0)throw new ArgumentException("credit must be greater than 0");
        return new Course
        {
            CourseName=name,
            CreditHours=credit,
        };
     }
   
    }

