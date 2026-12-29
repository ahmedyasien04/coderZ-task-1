
using UniversityManagmentSystem.Application.IRepositories;
using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Domain.Entities;

namespace UniversityManagmentSystem.Application.Services.Service;
    public class CourseService:ICourseService
    {
        private readonly ICourseRepository repo;
        public CourseService(ICourseRepository courseRepo)
    {
        repo=courseRepo;
    }
        public async Task<CourseResponseDTO?> CreateCourse(CourseRequestDTO coursedto, CancellationToken cancellationToken)
    {
        var course=Course.CreateCourse(coursedto.name,coursedto.creditHours);
        var created =await repo.CreateCourse(course,cancellationToken);
        if(created is null) return null;
        return MapToResponseDTO(created);
    }
        public async Task<CourseResponseDTO?> GetCourseById(int courseCode,CancellationToken cancellationToken)
    {
        var course=await repo.GetCourseById(courseCode,cancellationToken);
        return course is null ? null :MapToResponseDTO(course);
    }
        public async Task<IReadOnlyCollection<CourseResponseDTO>> GetAll(CancellationToken cancellationToken)
    {
        var courses=await repo.GetAll(cancellationToken);
        return courses.Select(MapToResponseDTO).ToList();
    }
        public async Task<bool> UpdateCourse(int courseCode,CourseRequestDTO coursedto, CancellationToken cancellationToken)
    {
        var course=await repo.GetCourseById(courseCode,cancellationToken);
        if(course is null) return false;
        Course.Update(coursedto.name,coursedto.creditHours);
        return await repo.UpdateCourse(course,cancellationToken);  
    }
        public async Task<bool> Delete(int courseCode, CancellationToken cancellationToken)
    {
        var course=await repo.GetCourseById(courseCode,cancellationToken);
        if(course is null) return false;

        return await repo.Delete(courseCode,cancellationToken);
    }
        private static CourseResponseDTO MapToResponseDTO(Course course)=>new (course.CourseCode,course.CourseName,course.CreditHours);        
    }