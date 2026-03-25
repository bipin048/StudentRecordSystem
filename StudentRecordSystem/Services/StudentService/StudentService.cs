using StudentRecordSystem.DTOs;
using StudentRecordSystem.Models;
using StudentRecordSystem.Repositories.StudentRepository;

namespace StudentRecordSystem.Services.StudentService;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _students;

    public StudentService(IStudentRepository students)
    {
        _students = students;
    }

    public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _students.GetAllAsync(cancellationToken);
    }

    public Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _students.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<Course>?> GetCoursesForStudentAsync(int studentId, CancellationToken cancellationToken = default)
    {
        if (!await _students.ExistsAsync(studentId, cancellationToken))
            return null;

        return await _students.GetCoursesForStudentAsync(studentId, cancellationToken);
    }

    public Task<Student> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Phone = dto.Phone,
            Email = dto.Email
        };
        return _students.AddAsync(entity, cancellationToken);
    }

    public Task<bool> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        if (id != dto.Id)
            return Task.FromResult(false);

        var entity = new Student
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Phone = dto.Phone,
            Email = dto.Email
        };
        return _students.UpdateAsync(entity, cancellationToken);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return _students.DeleteAsync(id, cancellationToken);
    }

    public Task<IReadOnlyList<Student>> BulkCreateAsync(IEnumerable<CreateStudentDto> dtos, CancellationToken cancellationToken = default)
    {
        var entities = dtos.Select(d => new Student
        {
            FirstName = d.FirstName,
            LastName = d.LastName,
            DateOfBirth = d.DateOfBirth,
            Phone = d.Phone,
            Email = d.Email
        });
        return _students.AddRangeAsync(entities, cancellationToken);
    }

    public Task<IReadOnlyList<Student>> GetWithCoursesAsync(CancellationToken cancellationToken = default)
    {
        return _students.GetWithCoursesAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return _students.CountAsync(cancellationToken);
    }

    public Task<IReadOnlyList<Student>> GetFullDetailsAsync(CancellationToken cancellationToken = default)
    {
        return _students.GetFullDetailsAsync(cancellationToken);
    }
}
