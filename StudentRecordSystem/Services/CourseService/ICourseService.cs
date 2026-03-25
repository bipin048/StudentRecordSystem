using StudentRecordSystem.DTOs;
using StudentRecordSystem.Models;

namespace StudentRecordSystem.Services.CourseService;

public interface ICourseService
{
    List<Course> GetCourses();
    void AddCourse(CourseDto course);
}
