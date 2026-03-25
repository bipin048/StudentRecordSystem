using System.Diagnostics;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using StudentRecordSystem.Models;
using StudentRecordSystem.Persistence;
using StudentRecordSystem.Repositories.CourseRepository;
using StudentRecordSystem.Repositories.StudentRepository;
using StudentRecordSystem.Services.CourseService;
using StudentRecordSystem.Services.StudentService;

var builder = WebApplication.CreateBuilder(args);

// Always bind the same port (not only in Development). Without this, running the .exe
// or a host without launchSettings uses 5000/5001 while the browser may still target 5070.
const string PublicBaseUrl = "http://127.0.0.1:5070";
builder.WebHost.UseUrls(PublicBaseUrl);

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "StudentRecords.db");
var connectionString = $"Data Source={dbPath}";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ICourseService, CourseService>();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await SeedDemoDataIfEmptyAsync(db);
}

app.MapControllers();

if (app.Environment.IsDevelopment() && OperatingSystem.IsWindows())
{
    var browserUrl = $"{PublicBaseUrl.TrimEnd('/')}/api/students";
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        _ = Task.Run(async () =>
        {
            await Task.Delay(750);
            try
            {
                Process.Start(new ProcessStartInfo(browserUrl) { UseShellExecute = true });
            }
            catch
            {
                // Browser launch is optional (e.g. headless CI)
            }
        });
    });
}

Console.WriteLine();
Console.WriteLine($"API is running. Open: {PublicBaseUrl}/api/students");
Console.WriteLine();

app.Run();

static async Task SeedDemoDataIfEmptyAsync(ApplicationDbContext db)
{
    if (await db.Students.AnyAsync())
        return;

    var course = new Course { Name = "BSc Computer Science", DurationYears = 3 };
    db.Courses.Add(course);
    await db.SaveChangesAsync();

    var databaseModule = new Module { Title = "Database Systems", Credits = 15, CourseId = course.Id };
    var programmingModule = new Module { Title = "Programming Fundamentals", Credits = 20, CourseId = course.Id };
    db.Modules.AddRange(databaseModule, programmingModule);

    var instructor = new Instructor
    {
        FirstName = "Jane",
        LastName = "Smith",
        Email = "jane.smith@university.edu",
        HireDate = new DateTime(2018, 9, 1)
    };
    db.Instructors.Add(instructor);

    var student = new Student
    {
        FirstName = "John",
        LastName = "Doe",
        DateOfBirth = new DateTime(2002, 5, 14),
        Phone = "+1-555-0100",
        Email = "john.doe@student.edu"
    };
    db.Students.Add(student);
    await db.SaveChangesAsync();

    db.Enrollments.Add(new Enrollment
    {
        StudentId = student.Id,
        CourseId = course.Id,
        EnrolledDate = DateTime.UtcNow.Date
    });

    db.ModuleInstructors.Add(new ModuleInstructor
    {
        ModuleId = databaseModule.Id,
        InstructorId = instructor.Id
    });

    await db.SaveChangesAsync();
}
