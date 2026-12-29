using Microsoft.AspNetCore.Mvc;
using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Application;

namespace UniversityManagmentSystem.API.Controllers;
[ApiController]
[Route("api/[Controller]")]
    public sealed class StudentController(IStudentService service):ControllerBase
    {
    [HttpPost]
    public async Task<ActionResult<StudentResponseDTO>> CreateNewStudent([FromBody]CreateStudentRequestDTO dto,CancellationToken cancellationToken)
    {
       try
    {
        var student = await service.CreateNewStudent(dto, cancellationToken);
        if (student is null) return Problem("Failed to create");

        return CreatedAtAction(nameof(GetStudentById),new{id=student.Id},student);
    }
      catch (ArgumentException ex)
    {
        return BadRequest(new{message=ex.Message});
    }
    }
   [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDTO?>> GetStudentById(int id,CancellationToken cancellationToken)
    {
        if(id<=0)return BadRequest("Student Id Invalid");

        var student=await service.GetStudentById(id,cancellationToken);
        if(student is null) return NotFound();
        else return Ok(student);
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<StudentResponseDTO?>>> GetAllStudents(CancellationToken cancellationToken)
    {
        var students=await service.GetAllStudents(cancellationToken);
        return Ok(students);
        
    }
    [HttpPut("{id:int}")]
    public async Task<ActionResult<bool>> UpdateStudent(int id,[FromBody] UpdateStudentRequestDTO dto,CancellationToken cancellationToken)
    {
        if(id<=0) return BadRequest("Student Id Invalid");
       try
    {
        var updated = await service.UpdateStudent(id, dto, cancellationToken);
        if (updated is false) return NotFound();

        return NoContent();
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
    }
    [HttpDelete("{id:int}")]  
    public async Task<ActionResult<bool>> DeleteStudent( int id,CancellationToken cancellationToken)
    {
        if(id<=0) return BadRequest("Student Id Invalid");
        var deleted=await service.DeleteStudent(id,cancellationToken);
        if(!deleted)return NotFound();
        
        return NoContent();
    }  
    }