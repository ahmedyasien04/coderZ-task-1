using Microsoft.AspNetCore.Mvc;
using UniversityManagmentSystem.Application.Services.Interfaces;
using UniversityManagmentSystem.Application;
using UniversityManagmentSystem.Domain.Entities;
namespace UniversityManagmentSystem.API.Controllers;
   [ApiController]
   [Route("api/[Controller]")]
    public sealed class DepartmentController(IDepartmentService service):ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<DepartmentResponseDTO>> CreateNewDepartment([FromBody] DepartmentRequestDTO dto,CancellationToken cancellationToken)
    {
        var dept=await service.CreateNewDepartment(dto,cancellationToken);
        if(dept is null) return Problem("Failed to create");
        return CreatedAtAction(nameof(GetDepartmentById),new{id=dept.id},dept);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentResponseDTO?>> GetDepartmentById(int id, CancellationToken cancellationToken)
    {
        if(id<=0) return BadRequest("Department Id Invalid");
        var dept=await service.GetDepartmentById(id,cancellationToken);
        if(dept is null) return NotFound();
        else return Ok(dept);
        
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<Department>>>GetAllDepartments(CancellationToken cancellationToken)
    {
        var departments=await service.GetAll(cancellationToken);
        return Ok(departments);   
    }
    [HttpPut("{id:int}")]
    public async Task<ActionResult<bool>> UpdateDepartment(int id,[FromBody] DepartmentRequestDTO dto,CancellationToken cancellationToken)
    {
        if(id<=0) return BadRequest("Department Id Invalid");
        var updated=await service.UpdateDepartment(id,dto,cancellationToken);
        if(!updated) return NotFound();
        return NoContent();
    }
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<bool>> DeleteDepartment(int id,CancellationToken cancellationToken)
    {
        if(id<=0) return BadRequest("Id Invalid");
        try{
        var deleted=await service.Delete(id,cancellationToken);
        if(!deleted) return NotFound();

        return NoContent();
        }
        catch (InvalidOperationException ex)
    {
        return Conflict(new { message=ex.Message });
    }
    }
    [HttpGet("{id:int}/students")]
    public async Task<ActionResult<IReadOnlyCollection<StudentResponseDTO>>> GetDepartmentStudents(int id, CancellationToken cancellationToken)
    {
        var students=await service.GetAllStudents(id,cancellationToken);
        return Ok(students);
    }
    [HttpGet("student-count")]
    public async Task<ActionResult<IReadOnlyCollection<DepartmentsAndStudentCountDTO>>> GetDepartmentAndStudentCount(CancellationToken cancellationToken)
    {
        var result=await service.GetDepartmentsAndStudentCount(cancellationToken);
        return Ok(result);
    }
}
