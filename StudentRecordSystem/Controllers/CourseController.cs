using Microsoft.AspNetCore.Mvc;
using StudentRecordSystem.DTOs;
using StudentRecordSystem.Services.CourseService;

namespace StudentRecordSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public IActionResult GetCourses()
    {
        var courses = _courseService.GetCourses();
        return Ok(courses);
    }

    [HttpPost]
    public IActionResult AddCourse([FromBody] CourseDto course)
    {
        _courseService.AddCourse(course);
        return Ok("Course added successfully!");
    }
}
