namespace UniversityManagmentSystem.Domain.Entities;
    public class Department
    {
        public int DepartmentId{get;private set;}
        public string DepartmentName{get;private set;}=string.Empty;
        public string DepartmentDescription{get;private set;}=string.Empty;

        public Department(int deptId, string deptName, string description)
    {
        if(deptId<=0) throw new ArgumentException("Id must be greater than zero");
        if(string.IsNullOrWhiteSpace(deptName))throw new ArgumentException("Name is missing");

        DepartmentId=deptId;
        DepartmentName=deptName;
        DepartmentDescription=description;
    }
    }