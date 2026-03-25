using StudentRecordSystem.DTOs;
using StudentRecordSystem.Models;

namespace StudentRecordSystem.Services.StudentService;

public interface IStudentService
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Course>?> GetCoursesForStudentAsync(int studentId, CancellationToken cancellationToken = default);
    Task<Student> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Student>> BulkCreateAsync(IEnumerable<CreateStudentDto> dtos, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Student>> GetWithCoursesAsync(CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Student>> GetFullDetailsAsync(CancellationToken cancellationToken = default);
}
