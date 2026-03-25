using StudentRecordSystem.Models;

namespace StudentRecordSystem.Repositories.CourseRepository;

public interface ICourseRepository
{
    List<Course> GetAll();
    void Add(Course course);
}
