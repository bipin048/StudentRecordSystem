using Microsoft.EntityFrameworkCore;
using StudentRecordSystem.Models;
using StudentRecordSystem.Persistence;

namespace StudentRecordSystem.Repositories.CourseRepository;

public class CourseRepository : ICourseRepository
{
    private readonly ApplicationDbContext _db;

    public CourseRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<Course> GetAll()
    {
        return _db.Courses.AsNoTracking().ToList();
    }

    public void Add(Course course)
    {
        _db.Courses.Add(course);
        _db.SaveChanges();
    }
}
