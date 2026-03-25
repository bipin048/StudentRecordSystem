using StudentRecordSystem.DTOs;
using StudentRecordSystem.Models;
using StudentRecordSystem.Repositories.CourseRepository;

namespace StudentRecordSystem.Services.CourseService;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public List<Course> GetCourses()
    {
        return _courseRepository.GetAll();
    }

    public void AddCourse(CourseDto course)
    {
        var entity = new Course
        {
            Name = course.Name,
            DurationYears = course.DurationYears
        };
        _courseRepository.Add(entity);
    }
}
