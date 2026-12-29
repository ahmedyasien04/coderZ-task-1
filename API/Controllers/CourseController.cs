using Microsoft.AspNetCore.Mvc;
using UniversityManagmentSystem.Application.Services;
using UniversityManagmentSystem.Application;
using UniversityManagmentSystem.Application.Services.Interfaces;
using Azure.Core.Pipeline;
namespace UniversityManagmentSystem.API.Controllers;
[ApiController]
[Route("api/[controller]")]
    public sealed class CourseController(ICourseService service):ControllerBase
    {
      [HttpPost]
      public async Task<ActionResult<CourseResponseDTO>> CreateNewCourse([FromBody] CourseRequestDTO dto, CancellationToken cancellationToken)
    {
        var course=await service.CreateCourse(dto,cancellationToken);
        if(course is null) return Problem("Failed to create");

        return CreatedAtAction(nameof(GetCourseById),new{code=course.code},course);
    }  
      [HttpGet("{code:int}")]
      public async Task<ActionResult<CourseResponseDTO?>> GetCourseById(int code,CancellationToken cancelationToken)
    {
        if(code<=0) return BadRequest("Invalid Code");

        var course=await service.GetCourseById(code,cancelationToken);
        if(course is null) return NotFound();
        else return Ok(course);
    }
      [HttpGet]
      public async Task<ActionResult<IReadOnlyCollection<CourseResponseDTO?>>> GetAllCourses(CancellationToken cancellationToken)
    {
        var courses=await service.GetAll(cancellationToken);
        return Ok(courses); 
    }
      [HttpPut("{code:int}")]
      public async Task<ActionResult<bool>>UpdateCourse(int code,[FromBody] CourseRequestDTO dto, CancellationToken cancellationToken)
    {
         if(code<=0) return BadRequest("Couse code is Invalid");
       
        var updated=await service.UpdateCourse(code, dto, cancellationToken);
        if (updated is false) return NotFound();

        return NoContent();        
    }
      [HttpDelete("{code:int}")]
      public async Task<ActionResult<bool>> DeleteCourse(int code, CancellationToken cancellationToken)
    {
        if(code<=0) return BadRequest("Course code Ivalid");
        var deleted=await service.Delete(code,cancellationToken);
        if(!deleted)return NotFound();

        return NoContent();
    }
    }
