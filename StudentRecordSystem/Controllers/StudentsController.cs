using Microsoft.AspNetCore.Mvc;
using StudentRecordSystem.DTOs;
using StudentRecordSystem.Models;
using StudentRecordSystem.Services.StudentService;

namespace StudentRecordSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _students;

    public StudentsController(IStudentService students)
    {
        _students = students;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Student>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _students.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetById(int id, CancellationToken cancellationToken)
    {
        var student = await _students.GetByIdAsync(id, cancellationToken);
        return student is null ? NotFound() : student;
    }

    [HttpGet("{id:int}/courses")]
    public async Task<ActionResult<IReadOnlyList<Course>>> GetCoursesForStudent(int id, CancellationToken cancellationToken)
    {
        var courses = await _students.GetCoursesForStudentAsync(id, cancellationToken);
        return courses is null ? NotFound() : Ok(courses);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> Create([FromBody] CreateStudentDto dto, CancellationToken cancellationToken)
    {
        var created = await _students.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto, CancellationToken cancellationToken)
    {
        if (!await _students.UpdateAsync(id, dto, cancellationToken))
            return id != dto.Id ? BadRequest() : NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await _students.DeleteAsync(id, cancellationToken))
            return NotFound();

        return NoContent();
    }

    [HttpPost("bulk")]
    public async Task<ActionResult<IReadOnlyList<Student>>> BulkInsert(
        [FromBody] IEnumerable<CreateStudentDto> dtos,
        CancellationToken cancellationToken)
    {
        var created = await _students.BulkCreateAsync(dtos, cancellationToken);
        return CreatedAtAction(nameof(GetAll), null, created);
    }

    [HttpGet("with-courses")]
    public async Task<ActionResult<IReadOnlyList<Student>>> GetWithCourses(CancellationToken cancellationToken)
    {
        return Ok(await _students.GetWithCoursesAsync(cancellationToken));
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetCount(CancellationToken cancellationToken)
    {
        return Ok(await _students.CountAsync(cancellationToken));
    }

    [HttpGet("full-details")]
    public async Task<ActionResult<IReadOnlyList<Student>>> GetFullDetails(CancellationToken cancellationToken)
    {
        return Ok(await _students.GetFullDetailsAsync(cancellationToken));
    }
}
