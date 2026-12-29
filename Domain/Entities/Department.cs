using System.ComponentModel.DataAnnotations;

namespace UniversityManagmentSystem.Domain.Entities;
    public class Department
    {
        [Key]
        public int DepartmentId{get;private set;}
        public string DepartmentName{get;private set;}=string.Empty;
        public string DepartmentDescription{get;private set;}=string.Empty;
        public Department(){}
        public static Department Create(int deptId, string deptName, string description)
    {
        if(string.IsNullOrWhiteSpace(deptName))throw new ArgumentException("Name is missing");
        if(string.IsNullOrWhiteSpace(description))throw new ArgumentException("Description is missing");
        return new Department{
        DepartmentId=deptId,
        DepartmentName=deptName,
        DepartmentDescription=description,
        };
    }
        public static Department CreateDepartment(string deptName, string description)
    {
        if(string.IsNullOrWhiteSpace(deptName))throw new ArgumentException("Name is missing");
        if(string.IsNullOrWhiteSpace(description))throw new ArgumentException("Description is missing");
        return new Department{
        DepartmentName=deptName,
        DepartmentDescription=description,
        };
    }
        public void UpdateDepartment(string deptName, string description)
    {
        if(string.IsNullOrWhiteSpace(deptName))throw new ArgumentException("Name is missing");
        if(string.IsNullOrWhiteSpace(description))throw new ArgumentException("Description is missing");
        DepartmentName=deptName;
        DepartmentDescription=description;
    }
    }