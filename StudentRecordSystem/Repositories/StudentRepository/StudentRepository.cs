using Microsoft.EntityFrameworkCore;
using StudentRecordSystem.Models;
using StudentRecordSystem.Persistence;

namespace StudentRecordSystem.Repositories.StudentRepository;

public class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _db;

    public StudentRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Students.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Course>> GetCoursesForStudentAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _db.Enrollments
            .AsNoTracking()
            .Where(e => e.StudentId == studentId)
            .Select(e => e.Course)
            .ToListAsync(cancellationToken);
    }

    public async Task<Student> AddAsync(Student student, CancellationToken cancellationToken = default)
    {
        student.Id = 0;
        student.Enrollments = [];
        _db.Students.Add(student);
        await _db.SaveChangesAsync(cancellationToken);
        return student;
    }

    public async Task<bool> UpdateAsync(Student student, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Students.FindAsync(new object[] { student.Id }, cancellationToken);
        if (existing is null)
            return false;

        existing.FirstName = student.FirstName;
        existing.LastName = student.LastName;
        existing.DateOfBirth = student.DateOfBirth;
        existing.Phone = student.Phone;
        existing.Email = student.Email;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _db.Students.FindAsync(new object[] { id }, cancellationToken);
        if (student is null)
            return false;

        _db.Students.Remove(student);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Student>> AddRangeAsync(IEnumerable<Student> students, CancellationToken cancellationToken = default)
    {
        var list = students.ToList();
        foreach (var s in list)
        {
            s.Id = 0;
            s.Enrollments = [];
        }

        _db.Students.AddRange(list);
        await _db.SaveChangesAsync(cancellationToken);
        return list;
    }

    public async Task<IReadOnlyList<Student>> GetWithCoursesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Students
            .AsNoTracking()
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return _db.Students.CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Student>> GetFullDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Students
            .AsNoTracking()
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .ThenInclude(c => c!.Modules)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return _db.Students.AnyAsync(s => s.Id == id, cancellationToken);
    }
}
